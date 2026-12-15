using Clean_arch.Domain.Shared;
using Clean_arch.Domain.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.ProductAggregate
{
    public class ProductImage : BaseEntity
    {
        private ProductImage() : base(DateTime.UtcNow)
        {
            
        }

        public ProductImage(Guid productId, string imageName) : base(DateTime.UtcNow)
        {
            NullOrEmptyDomainDataException.CheckString(imageName, "imageName");

            this.productId = productId;
            ImageName = imageName;
        }

        public Guid productId { get; set; }
        public long Id { get; set; }
        public string ImageName { get; set; }
    }
}
