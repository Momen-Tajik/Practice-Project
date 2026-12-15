
//using Clean_arch.Application.Orders;
//using Clean_arch.Application.Orders.DTOs;
//using Clean_arch.Contracts;
//using Clean_arch.Domain.OrderAggregate.Services;
//using Clean_arch.Domain.Orders;
//using Clean_arch.Domain.Orders.Repository;
//using Clean_arch.Domain.Shared;
//using FluentAssertions;
//using NSubstitute;
//using Xunit;

//namespace Clean_arch.Application.Test.Unit.OrderServices
//{
//    public class OrderServiceTests
//    {
//        private readonly OrderService _orderService;
//        private readonly IOrderDomainService _orderDomainService;
//        private readonly IOrderRepository _orderRepository;
//        private readonly ISmsService _smsService;

//        public OrderServiceTests()
//        {
//            _orderRepository = Substitute.For<IOrderRepository>();
//            _smsService = Substitute.For<ISmsService>();
//            _orderDomainService = Substitute.For<IOrderDomainService>();

//            _orderService = new OrderService(
//                _orderRepository,
//                _smsService,
//                _orderDomainService
//            );
//        }

//        // AddOrder

//        [Fact]
//        public void AddOrder_ShouldCreateOrderAndSaveChanges()
//        {
//            // Arrange
//            var productId = Guid.NewGuid();
//            var userId = 1L;
//            var count = 3;
//            var price = new Money(3000000);

//            var command = new AddOrderDto(
//                productId,
//                userId,
//                count,
//                price
//            );

//            _orderDomainService
//                .IsProductNotExist(productId)
//                .Returns(false);

//            // Act
//            _orderService.AddOrder(command);

//            // Assert
//            _orderRepository.Received(1).Add(
//                Arg.Is<Order>(order =>
//                    order.UserId == userId &&
//                    order.Items.Count == 1 &&
//                    order.Items.Any(item =>
//                        item.ProductId == productId &&
//                        item.Count == count &&
//                        item.Price.RialValue == price.RialValue
//                    )
//                )
//            );

//            _orderRepository.Received(1).SaveChanges();

//            _orderDomainService.Received(1)
//                .IsProductNotExist(productId);
//        }

//        // FinallyOrder

//        [Fact]
//        public void FinallyOrder_ShouldFinalizeOrderAndSendSms()
//        {
//            // Arrange
//            var orderId = 1L;
//            var order = new Order(1);

//            _orderRepository
//                .GetById(orderId)
//                .Returns(order);

//            var command = new FinallyOrderDto(orderId);

//            // Act
//            _orderService.FinallyOrder(command);

//            // Assert
//            order.IsFinally.Should().BeTrue();

//            _orderRepository.Received(1).GetById(orderId);

//            _orderRepository.Received(1).Update(order);

//            _orderRepository.Received(1).SaveChanges();

//            _smsService.Received(1).SendSms(
//                Arg.Is<SmsBody>(sms =>
//                    sms.PhoneNumber == "090112564" &&
//                    sms.Message == " test"
//                )
//            );
//        }

//        // GetOrderById

//        [Fact]
//        public void GetOrderById_ShouldReturnOrderDto()
//        {
//            // Arrange
//            var orderId = 1L;
//            var userId = 10L;
//            var productId = Guid.NewGuid();
//            var count = 2;
//            var price = new Money(500000);

//            var order = new Order(userId);

//            _orderDomainService
//                .IsProductNotExist(productId)
//                .Returns(false);

//            order.AddItem(
//                productId,
//                count,
//                price,
//                _orderDomainService
//            );

//            _orderRepository
//                .GetById(orderId)
//                .Returns(order);

//            // Act
//            var result = _orderService.GetOrderById(orderId);

//            // Assert
//            result.Should().NotBeNull();

//            result.UserId.Should().Be(userId);
//            result.TotalItems.Should().Be(order.TotalItems);
//            result.TotalPrice.Should().Be(order.TotalPrice);
//            result.IsFinally.Should().Be(order.IsFinally);

//            result.Items.Should().ContainSingle();

//            result.Items[0].ProductId.Should().Be(productId);
//            result.Items[0].Count.Should().Be(count);

//            result.Items[0].Price.RialValue
//                .Should().Be(order.Items.First().Price.RialValue);

//            _orderRepository.Received(1).GetById(orderId);
//        }

//        // GetOrders

//        [Fact]
//        public void GetOrders_ShouldReturnListOfOrderDtos()
//        {
//            // Arrange
//            var productId1 = Guid.NewGuid();
//            var productId2 = Guid.NewGuid();

//            var order1 = new Order(1);
//            var order2 = new Order(2);

//            _orderDomainService
//                .IsProductNotExist(productId1)
//                .Returns(false);

//            _orderDomainService
//                .IsProductNotExist(productId2)
//                .Returns(false);

//            order1.AddItem(
//                productId1,
//                2,
//                new Money(100000),
//                _orderDomainService
//            );

//            order2.AddItem(
//                productId2,
//                3,
//                new Money(200000),
//                _orderDomainService
//            );

//            var orders = new List<Order>
//            {
//                order1,
//                order2
//            };

//            _orderRepository
//                .GetAll()
//                .Returns(orders);

//            // Act
//            var result = _orderService.GetOrders();

//            // Assert
//            result.Should().NotBeNull();
//            result.Should().HaveCount(2);

//            result[0].UserId.Should().Be(order1.UserId);
//            result[1].UserId.Should().Be(order2.UserId);

//            result[0].Items.Should().ContainSingle();
//            result[1].Items.Should().ContainSingle();

//            result[0].Items[0].ProductId.Should().Be(productId1);
//            result[1].Items[0].ProductId.Should().Be(productId2);

//            _orderRepository.Received(1).GetAll();
//        }

//        [Fact]
//        public void GetOrders_WhenThereIsNoOrder_ShouldReturnEmptyList()
//        {
//            // Arrange
//            _orderRepository
//                .GetAll()
//                .Returns(new List<Order>());

//            // Act
//            var result = _orderService.GetOrders();

//            // Assert
//            result.Should().NotBeNull();
//            result.Should().BeEmpty();

//            _orderRepository.Received(1).GetAll();
//        }
//    }
//}
