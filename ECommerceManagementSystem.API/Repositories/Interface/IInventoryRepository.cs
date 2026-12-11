
using ECommerceManagementSystem.API.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerceManagementSystem.API.Repositories.Interface;

public interface IInventoryRepository
{
    Task<List<Inventory>> GetAllAsync();
    Task<Inventory?> GetByProductIdAsync(int productId);
    Task<IDbContextTransaction> BeginTransactionAsync();
    Task SaveChangesAsync();
}
