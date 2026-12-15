
using Clean_arch.Domain.OrderAggregate;
using Clean_arch.Domain.OrderAggregate.Events;
using Clean_arch.Domain.OrderAggregate.Exceptions;
using Clean_arch.Domain.OrderAggregate.Services;
using Clean_arch.Domain.Shared;

namespace Clean_arch.Domain.Orders;

public class Order : AggregateRoot
{
    private Order() : base(DateTime.UtcNow)
    {
        
    }

    private readonly List<OrderItem> _items = new();

    public long UserId { get; private set; }

    public int TotalItems => _items.Sum(i => i.Count);

    public Money TotalPrice => Money.FromRial(
        _items.Sum(i => checked(i.Price.RialValue * i.Count)));

    public bool IsFinally { get; private set; }

    public DateTime? FinallyDate { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items;

    public Order(long userId)
        : base(DateTime.UtcNow)
    {
        if (userId <= 0)
            throw new ArgumentOutOfRangeException(nameof(userId));

        UserId = userId;
    }

    public void AddItem(
        Guid productId,
        int count,
        Money price,
        IOrderDomainService orderService)
    {
        if (IsFinally)
            throw new InvalidOperationException("Order is finalized.");

        if (productId == Guid.Empty)
            throw new ArgumentException("Invalid product id.");

        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        ArgumentNullException.ThrowIfNull(price);
        ArgumentNullException.ThrowIfNull(orderService);

        if (orderService.IsProductNotExist(productId))
            throw new ProductNotFoundException();

        var existingItem = _items.FirstOrDefault(
            i => i.ProductId == productId);

        if (existingItem != null)
            throw new InvalidOperationException(
                "Product already exists in order.");

        var item = new OrderItem(
            Id,
            count,
            productId,
            price);

        _items.Add(item);
    }

    public void Remove(Guid productId)
    {
        if (IsFinally)
            throw new InvalidOperationException("Order is finalized.");

        var item = _items.FirstOrDefault(
            i => i.ProductId == productId);

        if (item is null)
            throw new InvalidOperationException(
                "Product not found in order.");

        _items.Remove(item);
    }

    public void Finally()
    {
        if (IsFinally)
            throw new InvalidOperationException(
                "Order is already finalized.");

        if (!_items.Any())
            throw new InvalidOperationException(
                "Cannot finalize an empty order.");

        IsFinally = true;
        FinallyDate = DateTime.UtcNow;

        AddDomainEvent(new OrderFinalized(Id, UserId));
    }
}
