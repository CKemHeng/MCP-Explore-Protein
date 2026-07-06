using System.ComponentModel.DataAnnotations;

namespace ProteinBlog.Backend.DTOs;

public class CartItemResponse
{
    public string ProductSlug { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public class UpsertCartItemRequest
{
    [Required]
    [MaxLength(120)]
    public string ProductSlug { get; set; } = string.Empty;

    [Range(1, 999)]
    public int Quantity { get; set; }
}

public class SyncCartRequest
{
    public List<UpsertCartItemRequest> Items { get; set; } = new();
}
