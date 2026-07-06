using System.ComponentModel.DataAnnotations;

namespace ProteinBlog.Backend.Models;

public class CartItem
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required]
    [MaxLength(120)]
    public string ProductSlug { get; set; } = string.Empty;

    [Range(1, 999)]
    public int Quantity { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
