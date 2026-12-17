
//using Clean_arch.Domain.OrderAggregate.Events;
//using Clean_arch.Domain.OrderAggregate.Exceptions;
//using Clean_arch.Domain.OrderAggregate.Services;
//using Clean_arch.Domain.Orders;
//using Clean_arch.Domain.Shared;
//using FluentAssertions;
//using NSubstitute;

//namespace Clean_arch.Domain.Test.Unit.OrderAggregate
//{
//    public class OrderTests
//    {
//        #region Constructor Tests

//        [Fact]
//        public void Constructor_WhenUserIdIsProvided_ShouldInitializeOrder()
//        {
//            // Arrange
//            var userId = 1;

//            // Act
//            var order = new Order(userId);

//            // Assert
//            order.UserId.Should().Be(userId);
//            order.IsFinally.Should().BeFalse();
//            order.TotalItems.Should().Be(0);
//            order.TotalPrice.Should().Be(0);
//            order.FinallyDate.Should().BeNull();
//            order.Items.Should().NotBeNull().And.BeEmpty();
//        }

//        #endregion


//        #region Finally Tests

//        [Fact]
//        public void Finally_WhenOrderIsNotFinalized_ShouldFinalizeOrderAndAddDomainEvent()
//        {
//            // Arrange
//            var order = new Order(1);

//            var before = DateTime.UtcNow;

//            // Act
//            order.Finally();

//            var after = DateTime.UtcNow;

//            // Assert
//            order.IsFinally.Should().BeTrue();

//            order.FinallyDate.Should().NotBeNull();
//            order.FinallyDate.Should().BeOnOrAfter(before);
//            order.FinallyDate.Should().BeOnOrBefore(after);

//            order.DomainEvents.Should()
//                .ContainEquivalentOf(
//                    new OrderFinalized(order.Id, order.UserId));
//        }

//        [Fact]
//        public void Finally_WhenOrderIsAlreadyFinalized_ShouldThrowInvalidOperationException()
//        {
//            // Arrange
//            var order = new Order(1);

//            order.Finally();

//            // Act
//            var act = () => order.Finally();

//            // Assert
//            act.Should()
//                .ThrowExactly<InvalidOperationException>()
//                .WithMessage("Order is already finalized.");
//        }

//        #endregion


//        #region AddItem Tests

//        [Fact]
//        public void AddItem_WhenProductExists_ShouldAddItemAndUpdateOrderTotals()
//        {
//            // Arrange
//            var order = new Order(1);

//            var productId = Guid.NewGuid();
//            var count = 2;
//            var price = new Money(100_000);

//            var orderService = Substitute.For<IOrderDomainService>();

//            orderService
//                .IsProductNotExist(productId)
//                .Returns(false);

//            // Act
//            order.AddItem(
//                productId,
//                count,
//                price,
//                orderService);

//            // Assert
//            order.Items.Should().ContainSingle();

//            var item = order.Items.Single();

//            item.ProductId.Should().Be(productId);
//            item.OrderId.Should().Be(order.Id);
//            item.Count.Should().Be(count);
//            item.Price.RialValue.Should().Be(price.RialValue);

//            order.TotalItems.Should().Be(count);
//            order.TotalPrice.Should().Be(price.RialValue * count);
//        }

//        [Fact]
//        public void AddItem_WhenProductDoesNotExist_ShouldThrowProductNotFoundException()
//        {
//            // Arrange
//            var order = new Order(1);
//            var productId = Guid.NewGuid();

//            var orderService = Substitute.For<IOrderDomainService>();

//            orderService
//                .IsProductNotExist(productId)
//                .Returns(true);

//            // Act
//            var act = () => order.AddItem(
//                productId,
//                2,
//                new Money(100_000),
//                orderService);

//            // Assert
//            act.Should()
//                .ThrowExactly<ProductNotFoundException>();

//            order.Items.Should().BeEmpty();
//            order.TotalItems.Should().Be(0);
//            order.TotalPrice.Should().Be(0);
//        }

//        [Theory]
//        [InlineData(0)]
//        [InlineData(-1)]
//        [InlineData(-5)]
//        public void AddItem_WhenCountIsZeroOrNegative_ShouldThrowArgumentException(int count)
//        {
//            // Arrange
//            var order = new Order(1);
//            var orderService = Substitute.For<IOrderDomainService>();

//            // Act
//            var act = () => order.AddItem(
//                Guid.NewGuid(),
//                count,
//                new Money(100_000),
//                orderService);

//            // Assert
//            act.Should()
//                .ThrowExactly<ArgumentException>()
//                .WithMessage("Count must be greater than zero.");

//            orderService.DidNotReceive()
//                .IsProductNotExist(Arg.Any<Guid>());

//            order.Items.Should().BeEmpty();
//        }

//        [Fact]
//        public void AddItem_WhenOrderIsFinalized_ShouldThrowInvalidOperationException()
//        {
//            // Arrange
//            var order = new Order(1);
//            order.Finally();

//            var orderService = Substitute.For<IOrderDomainService>();

//            // Act
//            var act = () => order.AddItem(
//                Guid.NewGuid(),
//                2,
//                new Money(100_000),
//                orderService);

//            // Assert
//            act.Should()
//                .ThrowExactly<InvalidOperationException>()
//                .WithMessage("Order is finalized.");

//            order.Items.Should().BeEmpty();

//            orderService.DidNotReceive()
//                .IsProductNotExist(Arg.Any<Guid>());
//        }

//        [Fact]
//        public void AddItem_WhenProductAlreadyExists_ShouldNotAddDuplicateItem()
//        {
//            // Arrange
//            var order = new Order(1);
//            var productId = Guid.NewGuid();

//            var price = new Money(100_000);

//            var orderService = Substitute.For<IOrderDomainService>();

//            orderService
//                .IsProductNotExist(productId)
//                .Returns(false);

//            // Act
//            order.AddItem(productId, 2, price, orderService);

//            order.AddItem(productId, 3, price, orderService);

//            // Assert
//            order.Items.Should().ContainSingle();

//            order.TotalItems.Should().Be(2);
//            order.TotalPrice.Should().Be(price.RialValue * 2);
//        }

//        [Fact]
//        public void AddItem_WhenOrderServiceIsNull_ShouldAddItemToOrder()
//        {
//            // Arrange
//            var order = new Order(1);
//            var productId = Guid.NewGuid();

//            var price = new Money(100_000);

//            // Act
//            order.AddItem(
//                productId,
//                2,
//                price,
//                null);

//            // Assert
//            order.Items.Should().ContainSingle();

//            order.TotalItems.Should().Be(2);
//            order.TotalPrice.Should().Be(price.RialValue * 2);
//        }

//        [Fact]
//        public void AddItem_WhenProductExists_ShouldCheckProductExistenceOnce()
//        {
//            // Arrange
//            var order = new Order(1);
//            var productId = Guid.NewGuid();

//            var orderService = Substitute.For<IOrderDomainService>();

//            orderService
//                .IsProductNotExist(productId)
//                .Returns(false);

//            // Act
//            order.AddItem(
//                productId,
//                2,
//                new Money(100_000),
//                orderService);

//            // Assert
//            orderService.Received(1)
//                .IsProductNotExist(productId);
//        }

//        [Fact]
//        public void AddItem_WhenDifferentProductsAreAdded_ShouldUpdateOrderTotals()
//        {
//            // Arrange
//            var order = new Order(1);

//            var productId1 = Guid.NewGuid();
//            var productId2 = Guid.NewGuid();

//            var price1 = new Money(100_000);
//            var price2 = new Money(200_000);

//            var orderService = Substitute.For<IOrderDomainService>();

//            orderService
//                .IsProductNotExist(Arg.Any<Guid>())
//                .Returns(false);

//            // Act
//            order.AddItem(productId1, 2, price1, orderService);

//            order.AddItem(productId2, 3, price2, orderService);

//            // Assert
//            order.Items.Should().HaveCount(2);

//            order.TotalItems.Should().Be(5);

//            order.TotalPrice.Should().Be(
//                price1.RialValue * 2 +
//                price2.RialValue * 3);
//        }

//        #endregion


//        #region Remove Tests

//        [Fact]
//        public void Remove_WhenProductExists_ShouldRemoveItemAndUpdateOrderTotals()
//        {
//            // Arrange
//            var order = new Order(1);

//            var productId = Guid.NewGuid();
//            var price = new Money(100_000);
//            var count = 2;

//            order.AddItem(
//                productId,
//                count,
//                price,
//                null);

//            // Act
//            order.Remove(productId);

//            // Assert
//            order.Items.Should().BeEmpty();

//            order.TotalItems.Should().Be(0);
//            order.TotalPrice.Should().Be(0);
//        }

//        [Fact]
//        public void Remove_WhenProductDoesNotExist_ShouldThrowException()
//        {
//            // Arrange
//            var order = new Order(1);

//            // Act
//            var act = () => order.Remove(Guid.NewGuid());

//            // Assert
//            act.Should()
//                .ThrowExactly<Exception>()
//                .WithMessage("Product not found in order.");
//        }

//        [Fact]
//        public void Remove_WhenOrderIsFinalized_ShouldThrowInvalidOperationException()
//        {
//            // Arrange
//            var order = new Order(1);

//            order.Finally();

//            // Act
//            var act = () => order.Remove(Guid.NewGuid());

//            // Assert
//            act.Should()
//                .ThrowExactly<InvalidOperationException>()
//                .WithMessage("Order is finalized.");
//        }

//        [Fact]
//        public void Remove_WhenMultipleProductsExist_ShouldRemoveOnlySpecifiedProduct()
//        {
//            // Arrange
//            var order = new Order(1);

//            var productId1 = Guid.NewGuid();
//            var productId2 = Guid.NewGuid();

//            var price1 = new Money(100_000);
//            var price2 = new Money(200_000);

//            order.AddItem(productId1, 2, price1, null);
//            order.AddItem(productId2, 3, price2, null);

//            // Act
//            order.Remove(productId1);

//            // Assert
//            order.Items.Should().ContainSingle();

//            order.Items.Single().ProductId.Should().Be(productId2);

//            order.TotalItems.Should().Be(3);

//            order.TotalPrice.Should().Be(
//                price2.RialValue * 3);
//        }

//        #endregion
//    }
//}
