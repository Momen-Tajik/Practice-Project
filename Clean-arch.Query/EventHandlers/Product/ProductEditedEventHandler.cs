using Clean_arch.Domain.ProductAggregate.Events;
using Clean_arch.Domain.Products.Repository;
using Clean_arch.Query.Models.Products;
using MediatR;

namespace Clean_arch.Query.EventHandlers.Product
{
    public class ProductEditedEventHandler : INotificationHandler<ProductEdited>
    {
        private readonly IProductQueryRepository _readProductRepository;
        private readonly IProductRepository _writeProductRepository;

        public ProductEditedEventHandler(
            IProductQueryRepository readProductRepository,
            IProductRepository writeProductRepository)
        {
            _readProductRepository = readProductRepository;
            _writeProductRepository = writeProductRepository;
        }

        public async Task Handle(
            ProductEdited notification,
            CancellationToken cancellationToken)
        {
            var product = await _writeProductRepository
                .GetByIdAsync(notification.ProductId);

            if (product == null)
                return;

            var queryModel = new ProductQueryModel
            {
                Id = product.AggregateId,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Images = product.Images.ToList(),
                CreationDate = product.CreatedDate
            };

            await _readProductRepository.UpdateAsync(
                product.AggregateId,
                queryModel);
        }
    }
}
