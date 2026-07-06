using Microsoft.EntityFrameworkCore;
using ProteinBlog.Backend.Data;
using ProteinBlog.Backend.DTOs;
using ProteinBlog.Backend.Models;

namespace ProteinBlog.Backend.Services;

public class CartService
{
    private readonly AppDbContext _context;

    public CartService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CartItemResponse>> GetAsync(int userId)
    {
        return await _context.CartItems
            .Where(i => i.UserId == userId)
            .OrderBy(i => i.CreatedAt)
            .Select(i => new CartItemResponse
            {
                ProductSlug = i.ProductSlug,
                Quantity = i.Quantity
            })
            .ToListAsync();
    }

    public async Task<List<CartItemResponse>> UpsertAsync(int userId, UpsertCartItemRequest request)
    {
        var item = await _context.CartItems
            .FirstOrDefaultAsync(i => i.UserId == userId && i.ProductSlug == request.ProductSlug);

        if (item == null)
        {
            _context.CartItems.Add(new CartItem
            {
                UserId = userId,
                ProductSlug = request.ProductSlug,
                Quantity = request.Quantity
            });
        }
        else
        {
            item.Quantity = request.Quantity;
            item.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return await GetAsync(userId);
    }

    public async Task<List<CartItemResponse>> RemoveAsync(int userId, string productSlug)
    {
        var item = await _context.CartItems
            .FirstOrDefaultAsync(i => i.UserId == userId && i.ProductSlug == productSlug);

        if (item != null)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        return await GetAsync(userId);
    }

    public async Task<List<CartItemResponse>> SyncAsync(int userId, SyncCartRequest request)
    {
        var incoming = request.Items
            .GroupBy(i => i.ProductSlug)
            .ToDictionary(g => g.Key, g => Math.Clamp(g.Sum(i => i.Quantity), 1, 999));

        var existingItems = await _context.CartItems
            .Where(i => i.UserId == userId)
            .ToListAsync();

        foreach (var item in existingItems)
        {
            if (!incoming.TryGetValue(item.ProductSlug, out var quantity))
            {
                _context.CartItems.Remove(item);
                continue;
            }

            item.Quantity = quantity;
            item.UpdatedAt = DateTime.UtcNow;
            incoming.Remove(item.ProductSlug);
        }

        foreach (var item in incoming)
        {
            _context.CartItems.Add(new CartItem
            {
                UserId = userId,
                ProductSlug = item.Key,
                Quantity = item.Value
            });
        }

        await _context.SaveChangesAsync();
        return await GetAsync(userId);
    }
}
