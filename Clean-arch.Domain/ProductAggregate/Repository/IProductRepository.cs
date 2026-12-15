using Clean_arch.Domain.Products;

namespace Clean_arch.Domain.Products.Repository;

public interface IProductRepository
{
    Task AddAsync(Product product);

    Task UpdateAsync(Product product);

    Task DeleteAsync(Product product);

    Task<Product?> GetByIdAsync(Guid productId);

    Task SaveChangesAsync();
}