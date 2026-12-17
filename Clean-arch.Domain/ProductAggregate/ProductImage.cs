using Clean_arch.Domain.Shared;

public class ProductImage : BaseEntity
{
    private ProductImage() : base(DateTime.UtcNow) { }

    public Guid ProductId { get; private set; }

    public string ImageName { get; private set; }

    public ProductImage(Guid productId, string imageName)
        : base(DateTime.UtcNow)
    {
        ProductId = productId;
        ImageName = imageName;
    }
}