
using Clean_arch.Domain.OrderAggregate;
using Clean_arch.Domain.OrderAggregate.Events;
using Clean_arch.Domain.OrderAggregate.Exceptions;
using Clean_arch.Domain.OrderAggregate.Services;
using Clean_arch.Domain.Shared;

namespace Clean_arch.Domain.Orders
{
    public class Order : AggregateRoot
    {
        public long UserId { get; private set; }

        public int TotalItems { get; private set; }

        public long TotalPrice { get; private set; }

        public bool IsFinally { get; private set; }

        public DateTime? FinallyDate { get; private set; }

        public ICollection<OrderItem> Items { get; private set; }

        public Order(long userId)
            : base(DateTime.UtcNow)
        {
            UserId = userId;
            Items = new List<OrderItem>();
        }

        public void Finally()
        {
            if (IsFinally)
                throw new InvalidOperationException("Order is already finalized.");

            IsFinally = true;
            FinallyDate = DateTime.UtcNow;

            AddDomainEvent(new OrderFinalized(Id, UserId));
        }

        public void AddItem(
    Guid productId,
    int count,
    Money price,
    IOrderDomainService orderService)
        {
            if (IsFinally)
                throw new InvalidOperationException("Order is finalized.");

            if (count <= 0)
                throw new ArgumentException("Count must be greater than zero.");

            ArgumentNullException.ThrowIfNull(price);

            if (orderService != null &&
                orderService.IsProductNotExist(productId))
            {
                throw new ProductNotFoundException();
            }

            var existingItem = Items.FirstOrDefault(
                p => p.ProductId == productId);

            if (existingItem != null)
                return;

            var item = new OrderItem(
                Id,
                count,
                productId,
                price);

            Items.Add(item);

            TotalItems += count;

            TotalPrice += item.Price.RialValue * count;
        }

        public void Remove(Guid productId)
        {
            if (IsFinally)
                throw new InvalidOperationException("Order is finalized.");

            var item = Items.FirstOrDefault(
                p => p.ProductId == productId);

            if (item == null)
                throw new Exception("Product not found in order.");

            TotalItems -= item.Count;

            TotalPrice -= item.Price.RialValue * item.Count;

            Items.Remove(item);
        }
    }
}
