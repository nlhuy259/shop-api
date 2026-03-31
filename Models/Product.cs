using System.ComponentModel.DataAnnotations;
namespace Admin_Api.Models;
public class Product
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    public decimal Price { get; set; }
    public decimal Cost { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null;

    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}