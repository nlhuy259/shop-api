namespace Admin_Api.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        public List<InvoiceItem> Items { get; set; } = new();

        public decimal TotalAmount { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int StoreId { get; set; }
        public Store Store { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
    }
}
