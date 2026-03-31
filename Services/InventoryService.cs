using Admin_Api.Dtos;
using Admin_Api.Models;
using Microsoft.EntityFrameworkCore;
namespace Admin_Api.Services;

public class InventoryService
{
    private readonly AppDbContext _context;
    private readonly ILogger<InventoryService> _logger;

    public InventoryService(AppDbContext context, ILogger<InventoryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET ALL
    public async Task<PagedResult<Inventory>> GetAllAsync(PaginationDto dto)
    {
        var query = _context.Inventories
            .Include(x => x.Product)
            .Include(x => x.Store)
            .AsQueryable();
        if (dto.FromDate.HasValue)
        {
            var from = dto.FromDate.Value.Date;
            query = query.Where(x => x.UpdatedAt >= from);
        }

        if (dto.ToDate.HasValue)
        {
            var to = dto.ToDate.Value.Date.AddDays(1);
            query = query.Where(x => x.UpdatedAt < to);
        }
        if (dto.Type.HasValue)
        {
            query = query.Where(x => x.Type == dto.Type.Value);
        }

        var total = await query.CountAsync();

        var data = await query
            .OrderByDescending(x => x.Id)
            .Skip((dto.Page - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ToListAsync();

        return new PagedResult<Inventory>
        {
            Items = data,
            Total = total,
            Page = dto.Page,
            PageSize = dto.PageSize
        };
    }

    // GET BY ID
    public async Task<Inventory?> GetByIdAsync(int id)
    {
        return await _context.Inventories
            .Include(x => x.Product)
            .Include(x => x.Store)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    // CREATE
    public async Task<Inventory> CreateAsync(CreateInventoryDto dto)
    {
        var inventory = new Inventory
        {
            ProductId = dto.ProductId,
            StoreId = dto.StoreId,
            Quantity = dto.Quantity,
            Type = dto.Type,
            CreatedAt = DateTime.UtcNow
        };

        _context.Inventories.Add(inventory);
        await _context.SaveChangesAsync();
        return inventory;
    }

    // UPDATE
    public async Task<Inventory?> UpdateAsync(int id, CreateInventoryDto dto)
    {
        var inv = await _context.Inventories.FindAsync(id);
        if (inv == null) return null;

        inv.ProductId = dto.ProductId;
        inv.StoreId = dto.StoreId;
        inv.Quantity = dto.Quantity;
        inv.Type = dto.Type;

        await _context.SaveChangesAsync();
        return inv;
    }

    // DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var inv = await _context.Inventories.FindAsync(id);
        if (inv == null) return false;

        inv.IsDeleted = true;
        inv.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }
}