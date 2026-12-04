using Clean_arch.Application.Products.DTOs;

namespace Clean_arch.Application.Products
{
    public interface IProductServices
    {
        void AddProduct(AddProductDto command);
        void UpdateProduct(UpdateProductDto command);
        ProductDto GetProductById(Guid id);
        List<ProductDto> GetProducts();
    }
}