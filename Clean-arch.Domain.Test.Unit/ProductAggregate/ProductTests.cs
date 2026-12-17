//using Clean_arch.Domain.Products;
//using Clean_arch.Domain.Shared;
//using Clean_arch.Domain.Shared.Exceptions;
//using Clean_arch.Domain.Test.Unit.Builders;
//using FluentAssertions;

//namespace Clean_arch.Domain.Test.Unit.ProductAggregate
//{
//    public class ProductTests
//    {
//        private readonly ProductBuilder _builder;

//        public ProductTests()
//        {
//            _builder = new ProductBuilder();
//        }

//        [Fact]
//        public void CreateProduct_WhenDataIsValid_ShouldCreateProduct()
//        {
//            // Arrange
//            var product = _builder.Build();

//            // Assert
            
//            product.Name.Should().Be("Test Product");
//            product.Description.Should().Be("Test Description");
//            product.Price.RialValue.Should().Be(1000000);
//            product.Images.Should().BeEmpty();
//        }

//        [Fact]
//        public void CreateProduct_WhenNameIsNull_ShouldThrowException()
//        {
//            // Arrange
//            var act = () => _builder
//                .SetName(null!)
//                .Build();

//            // Assert
//            act.Should()
//                .Throw<NullOrEmptyDomainDataException>();
//        }

//        [Fact]
//        public void CreateProduct_WhenDescriptionIsEmpty_ShouldThrowException()
//        {
//            // Arrange
//            var act = () => _builder
//                .SetDescription("")
//                .Build();

//            // Assert
//            act.Should()
//                .Throw<NullOrEmptyDomainDataException>();
//        }

//        //[Fact]
//        //public void EditProduct_WhenDataIsValid_ShouldUpdateProduct()
//        //{
//        //    // Arrange
//        //    var product = _builder.Build();

//        //    // Act
//        //    product.Edit(
//        //        "New Laptop",
//        //        new Money(2000000),
//        //        "Updated Description");

//        //    // Assert
//        //    product.Name.Should().Be("New Laptop");
//        //    product.Description.Should().Be("Updated Description");
//        //    product.Price.RialValue.Should().Be(2000000);
//        //}

//        //[Fact]
//        //public void EditProduct_WhenNameIsEmpty_ShouldThrowException()
//        //{
//        //    // Arrange
//        //    var product = _builder.Build();

//        //    var act = () => product.Edit(
//        //        "",
//        //        new Money(2000000),
//        //        "Updated Description");

//        //    // Assert
//        //    act.Should()
//        //        .Throw<NullOrEmptyDomainDataException>();
//        //}

//        [Fact]
//        public void AddImage_ShouldAddImageToProduct()
//        {
//            // Arrange
//            var product = _builder.Build();

//            // Act
//            product.AddImage("laptop.jpg");

//            // Assert
//            product.Images.Should().ContainSingle();
//        }

//        [Fact]
//        public void RemoveImage_WhenImageExists_ShouldRemoveImage()
//        {
//            // Arrange
//            var product = _builder.Build();
//            product.AddImage("laptop.jpg");

//            var imageId = product.Images.First().Id;

//            // Act
//            product.RemoveImage(imageId);

//            // Assert
//            product.Images.Should().BeEmpty();
//        }

//        [Fact]
//        public void RemoveImage_WhenImageDoesNotExist_ShouldThrowException()
//        {
//            // Arrange
//            var product = _builder.Build();

//            // Act
//            var act = () => product.RemoveImage(999);

//            // Assert
//            act.Should()
//                .Throw<Exception>()
//                .WithMessage("Product image not found.");
//        }
//    }
//}
