using Clean_arch.Domain.ProductAggregate;
using Clean_arch.Domain.Shared;
using Clean_arch.Domain.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Clean_arch.Domain.Products
{
    public class Product : AggregateRoot
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public Money Price { get; private set; }
        public ICollection<ProductImages> Images { get; private set; }

        public Product(string name, string description, Money price) : base(DateTime.UtcNow)
        {
            Gaurd(name,description);
            Name = name;
            Description = description;
            Price = price;
            Id = Guid.NewGuid();
        }

        public void AddImage(string imageName)
        {
            Images.Add(new ProductImages(Id, imageName));
        }

        public void RemoveImage(long id)
        {
            var image = Images.FirstOrDefault(i => i.Id == id);
            if (image == null)
                throw new Exception("asasa");
            Images.Remove(image);
        }
        public void Edit(string name, Money price, string description)
        {
            Gaurd(name,description);

            Name = name;
            Description = description;
            Price = price;
        }

        private void Gaurd(string name, string description) 
        {
            NullOrEmptyDomainDataException.CheckString(name,nameof(name));
            NullOrEmptyDomainDataException.CheckString(description, nameof(description));

        }
    }

    
}
    