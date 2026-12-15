
using Clean_arch.Domain.Orders;

namespace Clean_arch.Domain.Orders.Repository;

public interface IOrderRepository
{
    Task AddAsync(Order order);

    Task UpdateAsync(Order order);

    Task DeleteAsync(Order order);

    Task SaveChangesAsync();
}
