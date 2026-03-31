using Admin_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Admin_Api.Services;

public class StoreDataPlugin
{
    private readonly AppDbContext _db;

    public StoreDataPlugin(AppDbContext db)
    {
        _db = db;
    }

    // =====================================================
    // Lấy danh sách tất cả danh mục
    // =====================================================
    public async Task<object> GetCategoriesAsync()
    {
        var categories = await _db.Categories
            .Where(c => !c.IsDeleted)
            .Select(c => new { c.Id, c.Name, c.Description })
            .ToListAsync();

        return new { categories };
    }

    // =====================================================
    // Lấy danh sách tất cả cửa hàng
    // =====================================================
    public async Task<object> GetStoresAsync()
    {
        var stores = await _db.Stores
            .Where(s => !s.IsDeleted)
            .Select(s => new { s.Id, s.Name, s.Address })
            .ToListAsync();

        return new { stores };
    }

    // =====================================================
    // Lấy danh sách sản phẩm
    // Các tham số đều optional, Gemini tự truyền vào
    // =====================================================
    public async Task<object> GetProductsAsync(
        int? categoryId = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        string? sortBy = null,
        int? limit = null)
    {
        var query = _db.Products
            .Where(p => !p.IsDeleted)
            .Include(p => p.Category)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        query = sortBy switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "name" => query.OrderBy(p => p.Name),
            _ => query.OrderBy(p => p.Id)
        };

        if (limit.HasValue)
            query = query.Take(limit.Value);

        var products = await query
            .Select(p => new { p.Id, p.Name, p.Price, p.Cost, Category = p.Category.Name })
            .ToListAsync();

        return new { total = products.Count, products };
    }

    // =====================================================
    // Top N sản phẩm giá cao nhất của từng danh mục
    // =====================================================
    public async Task<object> GetTopProductsPerCategoryAsync(int topN = 3)
    {
        var categories = await _db.Categories
            .Where(c => !c.IsDeleted)
            .ToListAsync();

        var result = new List<object>();

        foreach (var cat in categories)
        {
            var topProducts = await _db.Products
                .Where(p => !p.IsDeleted && p.CategoryId == cat.Id)
                .OrderByDescending(p => p.Price)
                .Take(topN)
                .Select(p => new { p.Id, p.Name, p.Price })
                .ToListAsync();

            result.Add(new { category = cat.Name, top_products = topProducts });
        }

        return new { data = result };
    }

    // =====================================================
    // Doanh thu theo khoảng ngày và cửa hàng
    // =====================================================
    public async Task<object> GetRevenueAsync(
        string? fromDate = null,
        string? toDate = null,
        int? storeId = null)
    {
        var query = _db.Invoices
            .Where(i => !i.IsDeleted)
            .Include(i => i.Store)
            .AsQueryable();

        if (fromDate != null && DateTime.TryParse(fromDate, out var from))
            query = query.Where(i => i.CreatedAt >= from);

        if (toDate != null && DateTime.TryParse(toDate, out var to))
            query = query.Where(i => i.CreatedAt <= to.AddDays(1));

        if (storeId.HasValue)
            query = query.Where(i => i.StoreId == storeId.Value);

        var invoices = await query.ToListAsync();

        var byStore = invoices
            .GroupBy(i => i.Store.Name)
            .Select(g => new
            {
                store = g.Key,
                revenue = g.Sum(i => i.TotalAmount),
                invoices = g.Count()
            })
            .OrderByDescending(x => x.revenue)
            .ToList();

        return new
        {
            total_revenue = invoices.Sum(i => i.TotalAmount),
            total_invoices = invoices.Count,
            by_store = byStore
        };
    }

    // =====================================================
    // Sản phẩm bán chạy nhất
    // =====================================================
    public async Task<object> GetBestSellingProductsAsync(
        int limit = 10,
        string? fromDate = null,
        string? toDate = null)
    {
        var query = _db.InvoiceItems
            .Where(ii => !ii.IsDeleted && !ii.Invoice.IsDeleted)
            .Include(ii => ii.Product)
            .Include(ii => ii.Invoice)
            .AsQueryable();

        if (fromDate != null && DateTime.TryParse(fromDate, out var from))
            query = query.Where(ii => ii.Invoice.CreatedAt >= from);

        if (toDate != null && DateTime.TryParse(toDate, out var to))
            query = query.Where(ii => ii.Invoice.CreatedAt <= to.AddDays(1));

        var result = await query
            .GroupBy(ii => new { ii.ProductId, ii.Product.Name })
            .Select(g => new
            {
                product = g.Key.Name,
                total_sold = g.Sum(ii => ii.Quantity),
                total_revenue = g.Sum(ii => ii.Quantity * ii.Price)
            })
            .OrderByDescending(x => x.total_sold)
            .Take(limit)
            .ToListAsync();

        return new { best_selling = result };
    }

    // =====================================================
    // Tồn kho hiện tại (Import - Export)
    // =====================================================
    public async Task<object> GetInventoryAsync(
        int? storeId = null,
        int? productId = null)
    {
        var query = _db.Inventories
            .Where(i => !i.IsDeleted)
            .Include(i => i.Product)
            .Include(i => i.Store)
            .AsQueryable();

        if (storeId.HasValue)
            query = query.Where(i => i.StoreId == storeId.Value);

        if (productId.HasValue)
            query = query.Where(i => i.ProductId == productId.Value);

        var raw = await query.ToListAsync();

        var stock = raw
            .GroupBy(i => new { i.ProductId, ProductName = i.Product.Name, StoreName = i.Store.Name })
            .Select(g => new
            {
                product = g.Key.ProductName,
                store = g.Key.StoreName,
                // Nhập vào cộng (+), xuất ra trừ (-)
                stock = g.Sum(i => i.Type == InventoryType.Import ? i.Quantity : -i.Quantity)
            })
            .OrderBy(x => x.product)
            .ToList();

        return new { inventory = stock };
    }
}