using Clean_arch.Domain.Products;
using Clean_arch.Query.Products.DTOs;

namespace Clean_arch.Query.Products;

public class ProductMapper
{
    public static ProductDto? MapProductToDto(Product? product)
    {
        if (product == null)
            return null;

        return new ProductDto
        {
            Description = product.Description,
            Price = product.Price,
            Images = product.Images.ToList(),
            Name = product.Name,
            Id = product.AggregateId
        };
    }
}