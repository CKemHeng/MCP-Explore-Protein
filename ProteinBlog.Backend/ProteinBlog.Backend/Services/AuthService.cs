using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProteinBlog.Backend.Data;
using ProteinBlog.Backend.DTOs;
using ProteinBlog.Backend.Models;

namespace ProteinBlog.Backend.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public AuthService(AppDbContext context, IConfiguration configuration, IWebHostEnvironment environment)
    {
        _context = context;
        _configuration = configuration;
        _environment = environment;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Username already taken."
            };
        }

        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Email already registered."
            };
        }

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = GenerateJwtToken(user);
        var refreshToken = await CreateRefreshTokenAsync(user);

        return new AuthResponse
        {
            Success = true,
            Message = "Registration successful.",
            Token = token.Token,
            AccessToken = token.Token,
            AccessTokenExpiresAt = token.ExpiresAt,
            RefreshToken = refreshToken,
            Username = user.Username
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(
            u => u.Username == request.UsernameOrEmail || u.Email == request.UsernameOrEmail);

        if (user == null)
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Invalid credentials."
            };
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Invalid credentials."
            };
        }

        var token = GenerateJwtToken(user);
        var refreshToken = await CreateRefreshTokenAsync(user);

        return new AuthResponse
        {
            Success = true,
            Message = "Login successful.",
            Token = token.Token,
            AccessToken = token.Token,
            AccessTokenExpiresAt = token.ExpiresAt,
            RefreshToken = refreshToken,
            Username = user.Username
        };
    }

    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request)
    {
        var tokenHash = HashToken(request.RefreshToken);
        var savedToken = await _context.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

        if (savedToken == null || !savedToken.IsActive)
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Invalid refresh token."
            };
        }

        savedToken.RevokedAt = DateTime.UtcNow;
        var token = GenerateJwtToken(savedToken.User);
        var refreshToken = await CreateRefreshTokenAsync(savedToken.User);

        return new AuthResponse
        {
            Success = true,
            Message = "Token refreshed.",
            Token = token.Token,
            AccessToken = token.Token,
            AccessTokenExpiresAt = token.ExpiresAt,
            RefreshToken = refreshToken,
            Username = savedToken.User.Username
        };
    }

    public async Task<RequestOtpResponse> RequestOtpAsync(RequestOtpRequest request)
    {
        var user = await FindUserAsync(request.UsernameOrEmail);
        if (user == null)
        {
            return new RequestOtpResponse
            {
                Success = false,
                Message = "Account not found."
            };
        }

        var code = RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        _context.LoginOtps.Add(new LoginOtp
        {
            UserId = user.Id,
            CodeHash = BCrypt.Net.BCrypt.HashPassword(code),
            ExpiresAt = DateTime.UtcNow.AddMinutes(10)
        });
        await _context.SaveChangesAsync();

        return new RequestOtpResponse
        {
            Success = true,
            Message = _environment.IsDevelopment()
                ? "OTP generated. Use the development code returned in this response."
                : "OTP generated. Configure an email/SMS sender to deliver it.",
            DevOtpCode = _environment.IsDevelopment() ? code : null
        };
    }

    public async Task<AuthResponse> VerifyOtpAsync(VerifyOtpRequest request)
    {
        var user = await FindUserAsync(request.UsernameOrEmail);
        if (user == null)
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Invalid or expired OTP."
            };
        }

        var candidates = await _context.LoginOtps
            .Where(o => o.UserId == user.Id && o.UsedAt == null && o.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(o => o.CreatedAt)
            .Take(5)
            .ToListAsync();

        var otp = candidates.FirstOrDefault(o => BCrypt.Net.BCrypt.Verify(request.Code, o.CodeHash));
        if (otp == null)
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Invalid or expired OTP."
            };
        }

        otp.UsedAt = DateTime.UtcNow;
        var token = GenerateJwtToken(user);
        var refreshToken = await CreateRefreshTokenAsync(user);

        return new AuthResponse
        {
            Success = true,
            Message = "OTP login successful.",
            Token = token.Token,
            AccessToken = token.Token,
            AccessTokenExpiresAt = token.ExpiresAt,
            RefreshToken = refreshToken,
            Username = user.Username
        };
    }

    private Task<User?> FindUserAsync(string usernameOrEmail)
    {
        return _context.Users.FirstOrDefaultAsync(
            u => u.Username == usernameOrEmail || u.Email == usernameOrEmail);
    }

    private async Task<string> CreateRefreshTokenAsync(User user)
    {
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        _context.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = HashToken(refreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(30)
        });
        await _context.SaveChangesAsync();
        return refreshToken;
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes);
    }

    private JwtTokenResult GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var expiresAt = DateTime.UtcNow.AddMinutes(30);
        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new JwtTokenResult(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }

    private sealed record JwtTokenResult(string Token, DateTime ExpiresAt);
}
