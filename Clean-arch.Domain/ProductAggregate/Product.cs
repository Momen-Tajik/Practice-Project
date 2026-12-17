using Clean_arch.Domain.ProductAggregate;
using Clean_arch.Domain.ProductAggregate.Events;
using Clean_arch.Domain.Shared;
using Clean_arch.Domain.Shared.Exceptions;

namespace Clean_arch.Domain.Products;

public class Product : AggregateRoot
{
    private readonly List<ProductImage> _images = new();

    public string Name { get; private set; }
    public string Description { get; private set; }
    public Money Price { get; private set; }

    public IReadOnlyCollection<ProductImage> Images => _images;

    private Product() : base(DateTime.UtcNow)
    {
    }

    public Product(string name, string description, Money price)
        : base(DateTime.UtcNow)
    {
        Validate(name, description, price);

        Name = name;
        Description = description;
        Price = price;

        AddDomainEvent(new ProductCreated(AggregateId, Name));
    }

    public void Edit(string name, string description, Money price)
    {
        Validate(name, description, price);

        Name = name;
        Description = description;
        Price = price;

        AddDomainEvent(new ProductEdited(AggregateId, Name));
    }

    public void AddImage(string imageName)
    {
        NullOrEmptyDomainDataException.CheckString(
            imageName, nameof(imageName));

        _images.Add(new ProductImage(AggregateId, imageName));
    }

    public void RemoveImage(long imageId)
    {
        var image = _images.FirstOrDefault(i => i.Id == imageId);

        if (image is null)
            throw new InvalidOperationException("Product image not found.");

        _images.Remove(image);
    }

    private static void Validate(
        string name,
        string description,
        Money price)
    {
        NullOrEmptyDomainDataException.CheckString(
            name, nameof(name));

        NullOrEmptyDomainDataException.CheckString(
            description, nameof(description));

        ArgumentNullException.ThrowIfNull(price);
    }
}