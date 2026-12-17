using Clean_arch.Domain.ProductAggregate.Events;
using Clean_arch.Domain.Products.Repository;
using Clean_arch.Query.Models.Products;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Query.EventHandlers.Product
{
    public class ProductCreatedEventHandler : INotificationHandler<ProductCreated>
    {
        private readonly IProductQueryRepository _readProductRepository;
        private readonly IProductRepository _writeProductRepository;

        public ProductCreatedEventHandler(IProductQueryRepository readProductRepository, IProductRepository writeProductRepository)
        {
            _readProductRepository = readProductRepository;
            _writeProductRepository = writeProductRepository;
        }

        public async Task Handle(ProductCreated notification, CancellationToken cancellationToken)
        {
            var product = await _writeProductRepository.GetByIdAsync(notification.Id);
            await _readProductRepository.InsertAsync(new ProductQueryModel()
            {
                Id = notification.Id,
                Description = product.Description,
                Name = product.Name,
                Price = product.Price,
            });
        }
    }
}
