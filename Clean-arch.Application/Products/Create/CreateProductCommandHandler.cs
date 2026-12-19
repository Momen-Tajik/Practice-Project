
using Clean_arch.Domain.Products;
using Clean_arch.Domain.Products.Repository;
using MediatR;

namespace Clean_arch.Application.Products.Create;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand,Guid>
{
    private readonly IProductRepository _repository;
    private readonly IPublisher _publisher;

    public CreateProductCommandHandler(
        IProductRepository repository,
        IPublisher publisher)
    {
        _repository = repository;
        _publisher = publisher;
    }

    public async Task<Guid> Handle( CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product(
            request.Name,
            request.Description,
            request.Price);

        await _repository.AddAsync(product);

        await _repository.SaveChangesAsync();

        foreach (var domainEvent in product.DomainEvents)
        {
            await _publisher.Publish(domainEvent, cancellationToken);
        }


        product.ClearDomainEvents();

        return  product.AggregateId;
    }
}
