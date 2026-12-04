using Clean_arch.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Application.Orders.DTOs
{
    public class OrderDto
    {
        public long Id { get; set; }
        public Guid ProductId { get; set; }
        public int Count { get; set; }
        public Money Price { get; set; }
    }
}
