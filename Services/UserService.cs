using Admin_Api.Dtos;
using Admin_Api.Models;
using Microsoft.EntityFrameworkCore;
namespace Admin_Api.Services;

public class UserService
{
    private readonly AppDbContext _context;
    private readonly ILogger<UserService> _logger;

    public UserService(AppDbContext context, ILogger<UserService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET ALL
    public async Task<PagedResult<User>> GetAllAsync(PaginationDto dto)
    {
        var query = _context.Users.Where(x => !x.IsDeleted);
        var total = await query.CountAsync();

        var data = await query
            .OrderByDescending(x => x.Id)
            .Skip((dto.Page - 1) * dto.PageSize)
            .Take(dto.PageSize)
            .ToListAsync();

        return new PagedResult<User>
        {
            Items = data,
            Total = total,
            Page = dto.Page,
            PageSize = dto.PageSize
        };
    }

    // GET BY ID
    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    // CREATE
    public async Task<User> CreateAsync(CreateStoreDto dto)
    {
        var user = new User
        {
            Name = dto.Name,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    // UPDATE
    public async Task<User?> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null || user.IsDeleted) return null;

        user.Name = dto.Name;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return user;
    }

    // DELETE (soft)
    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null || user.IsDeleted) return false;

        user.IsDeleted = true;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }
}