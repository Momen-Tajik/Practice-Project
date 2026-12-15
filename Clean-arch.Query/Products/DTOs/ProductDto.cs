using Clean_arch.Domain.ProductAggregate;
using Clean_arch.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Query.Products.DTOs
{
    public class ProductDto
    {

        public Guid Id { get;  set; }

        public string Name { get;  set; }

        public string Description { get;  set; }

        public Money Price { get;  set; }
        public  List<ProductImage> Images { get; set; }

    }
}
