using Clean_arch.Domain.Products;
using Clean_arch.Query.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Query.Products
{
    public class ProductMapper
    {
        public static ProductDto MapProductToDto(Product product)
        {
            if (product == null)
                return null;
            return new ProductDto()
            {
                Description = product.Description,
                Price = product.Price,
                Images = product.Images.ToList(),
                Name = product.Name,
                Id = product.Id,
            };
        }
    }
}
