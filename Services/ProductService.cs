using Microsoft.EntityFrameworkCore;
using Admin_Api.Models;
using Admin_Api.Dtos;
namespace Admin_Api.Services;

public class ProductService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProductService> _logger;

    public ProductService(AppDbContext context, ILogger<ProductService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET ALL
    public async Task<PagedResult<Product>> GetAllAsync(PaginationDto dto)
    {
        try
        {
            var query = _context.Products.Where(x => !x.IsDeleted).AsQueryable();
            if (!string.IsNullOrEmpty(dto.Keyword))
            {
                query = query.Where(x => x.Name.Contains(dto.Keyword));
            }

            if (dto.CategoryId.HasValue)
            {
                query = query.Where(x => x.CategoryId == dto.CategoryId.Value);
            }

            if (dto.MinPrice.HasValue)
            {
                query = query.Where(x => x.Price >= dto.MinPrice.Value);
            }

            if (dto.MaxPrice.HasValue)
            {
                query = query.Where(x => x.Price <= dto.MaxPrice.Value);
            }
            if (!string.IsNullOrEmpty(dto.SortBy))
            {
                if (dto.SortBy == "price")
                    query = dto.SortOrder == "asc"
                        ? query.OrderBy(x => x.Price)
                        : query.OrderByDescending(x => x.Price);
            }
            else
            {
                query = query.OrderByDescending(x => x.Id);
            }

            var total = await query.CountAsync();

            var data = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Include(x => x.Category)
                .ToListAsync();

            return new PagedResult<Product>
            {
                Items = data,
                Total = total,
                Page = dto.Page,
                PageSize = dto.PageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all products");
            throw;
        }
    }

    // GET BY ID
    public async Task<Product?> GetByIdAsync(int id)
    {
        try
        {
            return await _context.Products
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving product with ID {Id}", id);
            throw;
        }
    }

    // CREATE
    public async Task<Product> CreateAsync(CreateProductDto dto)
    {
        try
        {
            // Validate category exists
            var categoryExists = await _context.Categories.AnyAsync(x => x.Id == dto.CategoryId && !x.IsDeleted);
            if (!categoryExists)
                throw new KeyNotFoundException($"Category with ID {dto.CategoryId} not found");

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Cost = dto.Cost,
                CategoryId = dto.CategoryId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while creating product");
            throw new Exception("Error saving product to database", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product");
            throw;
        }
    }

    // UPDATE
    public async Task<Product?> UpdateAsync(int id, UpdateProductDto dto)
    {
        try
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing == null || existing.IsDeleted)
                return null;

            // Validate category exists
            var categoryExists = await _context.Categories.AnyAsync(x => x.Id == dto.CategoryId && !x.IsDeleted);
            if (!categoryExists)
                throw new KeyNotFoundException($"Category with ID {dto.CategoryId} not found");

            existing.Name = dto.Name;
            existing.Price = dto.Price;
            existing.Cost = dto.Cost;
            existing.CategoryId = dto.CategoryId;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while updating product with ID {Id}", id);
            throw new Exception("Error updating product in database", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product with ID {Id}", id);
            throw;
        }
    }

    // DELETE (soft delete)
    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null || product.IsDeleted)
                return false;

            product.IsDeleted = true;
            product.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while deleting product with ID {Id}", id);
            throw new Exception("Error deleting product from database", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product with ID {Id}", id);
            throw;
        }
    }
}