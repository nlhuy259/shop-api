using System.ComponentModel.DataAnnotations;

namespace Admin_Api.Dtos
{
    public class CreateInvoiceDto
    {
        [Range(1, int.MaxValue)]
        public int StoreId { get; set; }

        [Range(1, int.MaxValue)]
        public int UserId { get; set; }

        public List<CreateInvoiceItemDto> Items { get; set; } = new();
    }

    public class CreateInvoiceItemDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}