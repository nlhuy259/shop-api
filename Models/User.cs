using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.CompilerServices;

namespace Admin_Api.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public string Email { get; set; } = null!;
        [Required]
        public string Password { get; set; } = null!;
        public string Role { get; set; } = "manager";
        public bool IsDeleted { get; set; } = false;
        public bool IsVerified { get; set; } = false;
        public bool? CodeId { get; set; }
        public string? CodeExpried { get; set; }
       
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    }
}
