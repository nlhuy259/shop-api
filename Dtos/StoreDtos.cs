using System.ComponentModel.DataAnnotations;

namespace Admin_Api.Dtos
{
    public class CreateStoreDto
    {
        [Required(ErrorMessage = "Store name is required")]
        [StringLength(150, MinimumLength = 2)]
        public string Name { get; set; } = null!;
    }

    public class UpdateStoreDto
    {
        [Required(ErrorMessage = "Store name is required")]
        [StringLength(150, MinimumLength = 2)]
        public string Name { get; set; } = null!;
    }
}