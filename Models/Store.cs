using System.ComponentModel.DataAnnotations;

namespace Admin_Api.Models
{
    public class Store
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        public string? Address { get; set; }
        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
