using Clean_arch.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.ProductAggregate
{
    public class ProductImages : BaseEntity
    {
        public ProductImages(Guid productId, string imageName) : base(DateTime.UtcNow)
        {
            if (string.IsNullOrWhiteSpace(imageName))
                throw new Exception("Image is empty");
            this.productId = productId;
            ImageName = imageName;
        }

        public Guid productId { get; set; }
        public long Id { get; set; }
        public string ImageName { get; set; }
    }
}
