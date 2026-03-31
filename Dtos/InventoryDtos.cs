using System.ComponentModel.DataAnnotations;
using Admin_Api.Models;

namespace Admin_Api.Dtos
{
    public class CreateInventoryDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int StoreId { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        public InventoryType Type { get; set; }
    }
}