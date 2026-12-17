using Clean_arch.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.ProductAggregate.Events
{
    public class ProductEdited:BaseDomainEvent
    {
        public ProductEdited(Guid productId, string name)
        {
            ProductId = productId;
            Name = name;
        }

        public Guid ProductId { get; set; }
        public string Name { get; set; }
    }
}
