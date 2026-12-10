using Clean_arch.Domain.ProductAggregate;
using Clean_arch.Domain.Shared.Exceptions;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.Test.Unit.ProductAggregate
{
    public class ProductImageTests
    {
        [Fact]
        public void CreateProductImage_WhenDataIsValid_ShouldCreateProductImage()
        {
            //arrange
            var productImage = new ProductImage(new Guid(), "test.png");

            //assert
            productImage.ImageName.Should().Be("test.png");
        }

        [Fact]
        public void CreateProductImage_WhenImageNameIsNull_ShouldReturnNullOrEmptyDomainDataException()
        {
            //arrange
            var result = ()=> new ProductImage(new Guid(), "");


            //assert
            result.Should().ThrowExactly<NullOrEmptyDomainDataException>().WithMessage("imageName is null or empty");
        }
    }
}
