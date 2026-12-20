using Clean_arch.Domain.Shared;

namespace Clean_arch.Api.ViewModels.Products
{
    public class ProductViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public Money Price { get; set; }

        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public List<LinkViewModel> Links { get; set; } = new List<LinkViewModel>();
    }
}
