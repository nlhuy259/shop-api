using Admin_Api.Dtos;
using Admin_Api.Models;
using Microsoft.EntityFrameworkCore;
namespace Admin_Api.Services;

public class InvoiceService
{
    private readonly AppDbContext _context;
    private readonly ILogger<InvoiceService> _logger;

    public InvoiceService(AppDbContext context, ILogger<InvoiceService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET ALL
    public async Task<PagedResult<Invoice>> GetAllAsync(PaginationDto dto)
    {
        var query = _context.Invoices
            .Include(x => x.Items)
            .AsQueryable();

        var total = await query.CountAsync();

        var data = await query
            .OrderByDescending(x => x.Id)
            .Skip((dto.Page - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ToListAsync();

        return new PagedResult<Invoice>
        {
            Items = data,
            Total = total,
            Page = dto.Page,
            PageSize = dto.PageSize
        };
    }

    // GET BY ID
    public async Task<Invoice?> GetByIdAsync(int id)
    {
        return await _context.Invoices
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    // CREATE
    public async Task<Invoice> CreateAsync(CreateInvoiceDto dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        var invoice = new Invoice
        {
            StoreId = dto.StoreId,
            UserId = dto.UserId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        decimal total = 0;

        foreach (var item in dto.Items)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product == null)
                throw new Exception("Product not found");

            total += item.Quantity * product.Price;

            _context.InvoiceItems.Add(new InvoiceItem
            {
                InvoiceId = invoice.Id,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = product.Price
            });
        }

        invoice.TotalAmount = total;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return invoice;
    }

    // DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null) return false;

        invoice.IsDeleted = true;
        await _context.SaveChangesAsync();
        return true;
    }
}