using Admin_Api.Dtos;
using Admin_Api.Models;
using Microsoft.EntityFrameworkCore;
namespace Admin_Api.Services;
public class StoreService
{
    private readonly AppDbContext _context;
    private readonly ILogger<StoreService> _logger;

    public StoreService(AppDbContext context, ILogger<StoreService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET ALL
    public async Task<PagedResult<Store>> GetAllAsync(PaginationDto dto)
    {
        var query = _context.Stores.Where(x => !x.IsDeleted);
        var total = await query.CountAsync();

        var data = await query
            .OrderByDescending(x => x.Id)
            .Skip((dto.Page - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ToListAsync();

        return new PagedResult<Store>
        {
            Items = data,
            Total = total,
            Page = dto.Page,
            PageSize = dto.PageSize
        };
    }

    // GET BY ID
    public async Task<Store?> GetByIdAsync(int id)
    {
        return await _context.Stores
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    // CREATE
    public async Task<Store> CreateAsync(CreateStoreDto dto)
    {
        var store = new Store
        {
            Name = dto.Name,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Stores.Add(store);
        await _context.SaveChangesAsync();
        return store;
    }

    // UPDATE
    public async Task<Store?> UpdateAsync(int id, UpdateStoreDto dto)
    {
        var store = await _context.Stores.FindAsync(id);
        if (store == null || store.IsDeleted) return null;

        store.Name = dto.Name;
        store.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return store;
    }

    // DELETE (soft)
    public async Task<bool> DeleteAsync(int id)
    {
        var store = await _context.Stores.FindAsync(id);
        if (store == null || store.IsDeleted) return false;

        store.IsDeleted = true;
        store.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }
}