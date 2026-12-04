using Clean_arch.Domain.Shared;

namespace Clean_arch.Application.Products.DTOs
{
    public class UpdateProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Money Price { get; set; }
    }
}