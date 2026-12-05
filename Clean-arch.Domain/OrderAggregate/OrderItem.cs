using Clean_arch.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.OrderAggregate
{

    public class OrderItem : BaseEntity
    {
        public long OrderId { get; private set; }
        public int Count { get; private set; }
        public Guid ProductId { get; private set; }
        public Money Price { get; private set; }

        public OrderItem(
            long orderId,
            int count,
            Guid productId,
            Money price)
            : base(DateTime.UtcNow)
        {
            OrderId = orderId;
            Count = count;
            ProductId = productId;
            Price = price;
        }
    }

}
