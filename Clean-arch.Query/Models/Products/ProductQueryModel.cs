using Clean_arch.Domain.ProductAggregate;
using Clean_arch.Domain.Shared;
using Clean_arch.Query.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Query.Models.Products
{
    public class ProductQueryModel : BaseQueryModel
    {

        public string Name { get; set; }

        public string Description { get; set; }

        public Money Price { get; set; }

        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    }
}
