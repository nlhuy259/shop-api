using System.Text.Json.Serialization;
namespace Admin_Api.Models
{
    public class InvoiceItem
    {
        public int Id { get; set; }

        // FK Invoice
        public int InvoiceId { get; set; }
        [JsonIgnore]
        public Invoice Invoice { get; set; } = null!;

        // FK Product
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        public decimal Price { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
