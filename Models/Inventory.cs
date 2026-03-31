namespace Admin_Api.Models
{
    public class Inventory
    {
        public int Id { get; set; }

        // FK Product
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        // FK Store
        public int StoreId { get; set; }
        public Store Store { get; set; } = null!;

        public int? InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }
        public InventoryType Type { get; set; } 

        public int Quantity { get; set; }
        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum InventoryType
    {
        Import,
        Export
    }
}