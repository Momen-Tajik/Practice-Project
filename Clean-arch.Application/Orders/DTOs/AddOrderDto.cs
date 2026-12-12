using Clean_arch.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Application.Orders.DTOs
{
    public class AddOrderDto
    {
        public AddOrderDto(Guid productId, long userId, int count, Money price)
        {
            ProductId = productId;
            UserId = userId;
            Count = count;
            Price = price;
        }

        public Guid ProductId { get;  set; }
        public long UserId { get; set; }
        public int Count { get;  set; }
        public Money Price { get;  set; }
    }
}
