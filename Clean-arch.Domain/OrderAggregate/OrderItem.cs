using Clean_arch.Domain.Shared;

namespace Clean_arch.Domain.Orders;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; private set; }

    public int Count { get; private set; }

    public Guid ProductId { get; private set; }

    public Money Price { get; private set; }

    private OrderItem() : base(DateTime.UtcNow)
    {
    }

    public OrderItem(
        Guid orderId,
        int count,
        Guid productId,
        Money price)
        : base(DateTime.UtcNow)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException("Invalid order id.", nameof(orderId));

        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        if (productId == Guid.Empty)
            throw new ArgumentException("Invalid product id.", nameof(productId));

        ArgumentNullException.ThrowIfNull(price);

        OrderId = orderId;
        Count = count;
        ProductId = productId;
        Price = price;
    }
}