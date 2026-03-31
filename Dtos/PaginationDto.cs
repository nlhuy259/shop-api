using Admin_Api.Models;

namespace Admin_Api.Dtos
{
    public class PaginationDto
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 5;

        // FILTER
        public string? Keyword { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? SortBy { get; set; }
        public string? SortOrder { get; set; }

        // Inventory
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public InventoryType? Type { get; set;  }

    }
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
