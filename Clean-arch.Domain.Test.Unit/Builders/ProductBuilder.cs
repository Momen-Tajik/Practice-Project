
using Clean_arch.Domain.Products;
using Clean_arch.Domain.Shared;

namespace Clean_arch.Domain.Test.Unit.Builders
{
    internal class ProductBuilder
    {
        private string _name = "Test Product";
        private string _description = "Test Description";
        private Money _price = new Money(1000000);

        public ProductBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public ProductBuilder SetDescription(string description)
        {
            _description = description;
            return this;
        }

        public ProductBuilder SetPrice(long rialPrice)
        {
            _price = new Money(rialPrice);
            return this;
        }

        public Product Build()
        {
            return new Product(_name, _description, _price);
        }
    }
}
