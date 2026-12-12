using Clean_arch.Application.Products.DTOs;
using Clean_arch.Domain.Products;
using Clean_arch.Domain.Products.Repository;
using Clean_arch.Domain.Shared;

namespace Clean_arch.Application.Products
{
    public class ProductServices : IProductServices
    {
        private readonly IProductRepository _productRepository;

        public ProductServices(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public void AddProduct(AddProductDto command)
        {
            var product = new Product(
                command.Name,
                command.Description,
                Money.FromToman(command.Price.RialValue)
            );

            _productRepository.Add(product);
            _productRepository.SaveChanges();
        }

        public void UpdateProduct(UpdateProductDto command)
        {
            var product = _productRepository.GetById(command.Id);

            product.Edit(
                command.Name,
                Money.FromToman(command.Price.RialValue),
                command.Description
            );

            _productRepository.Update(product);
            _productRepository.SaveChanges();
        }

        public ProductDto GetProductById(Guid id)
        {
            var product = _productRepository.GetById(id);

            return new ProductDto()
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price
            };
        }

        public List<ProductDto> GetProducts()
        {
            return _productRepository.GetAll()
                .Select(product => new ProductDto()
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price
                }).ToList();
        }
    }
}