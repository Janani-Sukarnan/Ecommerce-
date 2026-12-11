
using ECommerceManagementSystem.API.Data;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace ECommerceManagementSystem.API.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Inventory)
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task AddAsync(Product product)
    {
        product.Inventory = new Entities.Inventory
        {
            AvailableStock = product.StockQuantity,
            ReorderLevel = 10,
            LastUpdated = DateTime.UtcNow
        };

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        if (product.Inventory is null)
        {
            product.Inventory = new Entities.Inventory
            {
                ProductId = product.ProductId,
                AvailableStock = product.StockQuantity,
                ReorderLevel = 10,
                LastUpdated = DateTime.UtcNow
            };
        }
        else
        {
            product.Inventory.AvailableStock = product.StockQuantity;
            product.Inventory.LastUpdated = DateTime.UtcNow;
        }

        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> SkuExistsAsync(
        string sku,
        int? excludeProductId = null)
    {
        return await _context.Products.AnyAsync(p =>
            p.SKU == sku &&
            (!excludeProductId.HasValue ||
             p.ProductId != excludeProductId.Value));
    }

    public async Task<(IReadOnlyList<Product> Products, int TotalCount)>
        SearchAsync(
            string? searchTerm,
            int? categoryId,
            decimal? minPrice,
            decimal? maxPrice,
            string sortBy,
            bool sortAscending,
            int pageNumber,
            int pageSize)
    {
        IQueryable<Product> query = _context.Products
            .AsNoTracking()
            .Include(p => p.Category);

        // Keyword search across product name, description and SKU.
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var keyword = searchTerm.Trim();

            query = query.Where(p =>
                p.ProductName.Contains(keyword) ||
                (p.Description != null &&
                 p.Description.Contains(keyword)) ||
                p.SKU.Contains(keyword));
        }

        // Category filter.
        if (categoryId.HasValue)
        {
            query = query.Where(p =>
                p.CategoryId == categoryId.Value);
        }

        // Minimum price filter.
        if (minPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price >= minPrice.Value);
        }

        // Maximum price filter.
        if (maxPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price <= maxPrice.Value);
        }

        // Count matching records before pagination.
        var totalCount = await query.CountAsync();

        // Allow only supported sorting fields.
        query = sortBy.ToLowerInvariant() switch
        {
            "price" => sortAscending
                ? query.OrderBy(p => p.Price)
                       .ThenBy(p => p.ProductId)
                : query.OrderByDescending(p => p.Price)
                       .ThenBy(p => p.ProductId),

            _ => sortAscending
                ? query.OrderBy(p => p.ProductName)
                       .ThenBy(p => p.ProductId)
                : query.OrderByDescending(p => p.ProductName)
                       .ThenBy(p => p.ProductId)
        };

        var products = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (products, totalCount);
    }
}
