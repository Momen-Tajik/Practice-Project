
using Clean_arch.Domain.Products.Repository;
using MediatR;

namespace Clean_arch.Application.Products.Edit;

public class EditProductCommandHandler
    : IRequestHandler<EditProductCommand>
{
    private readonly IProductRepository _repository;
    private readonly IPublisher _publisher;

    public EditProductCommandHandler(
        IProductRepository repository,
        IPublisher publisher)
    {
        _repository = repository;
        _publisher = publisher;
    }

    public async Task Handle(
        EditProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id);

        if (product == null)
            throw new Exception("Product not found.");

        product.Edit(
            request.Name,
            request.Description,
            request.Price);

        await _repository.SaveChangesAsync();

        foreach (var domainEvent in product.DomainEvents)
        {
            await _publisher.Publish(domainEvent, cancellationToken);
        }

        product.ClearDomainEvents();
    }
}
