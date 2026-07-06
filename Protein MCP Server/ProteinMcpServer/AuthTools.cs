using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Text.Json;

[McpServerToolType]
public static class AuthTools
{
    [McpServerTool, Description("Registers a new ProteinBlog user account via the backend API. Requires the ProteinBlog backend to be running. Ask the user to confirm username, email and password before calling this.")]
    public static async Task<string> RegisterAccount(
        IHttpClientFactory factory,
        [Description("Username, 3-100 characters, must not already be taken")] string username,
        [Description("A valid email address, must not already be registered")] string email,
        [Description("Password, minimum 6 characters")] string password)
    {
        var http = factory.CreateClient("backend");

        HttpResponseMessage response;
        try
        {
            response = await http.PostAsJsonAsync("/api/v1/auth/register",
                new { Username = username, Email = email, Password = password });
        }
        catch (HttpRequestException ex)
        {
            return $"Could not reach the ProteinBlog backend at {http.BaseAddress}. " +
                   $"Make sure it is running (dotnet run in ProteinBlog.Backend). Error: {ex.Message}";
        }

        var body = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            return $"Registration failed ({(int)response.StatusCode}): {body}";
        }

        // The backend returns JWT + refresh tokens on register; deliberately
        // keep them out of the model's context — only confirm the outcome.
        using var doc = JsonDocument.Parse(body);
        var message = doc.RootElement.TryGetProperty("message", out var m) ? m.GetString() : "OK";
        var createdUser = doc.RootElement.TryGetProperty("username", out var u) ? u.GetString() : username;
        return $"Account '{createdUser}' created successfully. Backend says: {message}";
    }
}
