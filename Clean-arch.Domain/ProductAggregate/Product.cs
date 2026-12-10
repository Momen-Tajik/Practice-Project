
using Clean_arch.Domain.ProductAggregate;
using Clean_arch.Domain.Shared;
using Clean_arch.Domain.Shared.Exceptions;

namespace Clean_arch.Domain.Products
{
    public class Product : AggregateRoot
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public Money Price { get; private set; }
        public ICollection<ProductImages> Images { get; private set; }

        public Product(string name, string description, Money price)
            : base(DateTime.UtcNow)
        {
            Guard(name, description, price);

            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            Price = price;

            Images = new List<ProductImages>();
        }

        public void AddImage(string imageName)
        {
            Images.Add(new ProductImages(Id, imageName));
        }

        public void RemoveImage(long id)
        {
            var image = Images.FirstOrDefault(i => i.Id == id);

            if (image == null)
                throw new Exception("Product image not found.");

            Images.Remove(image);
        }

        public void Edit(string name, Money price, string description)
        {
            Guard(name, description, price);

            Name = name;
            Description = description;
            Price = price;
        }

        private void Guard(string name, string description, Money price)
        {
            NullOrEmptyDomainDataException.CheckString(
                name, nameof(name));

            NullOrEmptyDomainDataException.CheckString(
                description, nameof(description));

            ArgumentNullException.ThrowIfNull(price);
        }
    }
}
