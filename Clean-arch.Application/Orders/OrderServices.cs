using Clean_arch.Application.Orders.DTOs;
using Clean_arch.Contracts;
using Clean_arch.Domain.OrderAggregate.Services;
using Clean_arch.Domain.Orders;
using Clean_arch.Domain.Orders.Repository;
using Clean_arch.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Application.Orders
{
    public class OrderServices : IOrderServives
    {
        private readonly IOrderDomainService _orderDomainService;
        private readonly IOrderRepository _orderRepository;
        private readonly ISmsService _smsService;
        public OrderServices(IOrderRepository orderRepository, ISmsService smsService, IOrderDomainService orderDomainService)
        {
            _orderRepository = orderRepository;
            _smsService = smsService;
            _orderDomainService = orderDomainService;
        }
        public void AddOrder(AddOrderDto command)
        {
            var order = new Order(command.UserId);

            order.AddItem(
                command.ProductId,
                command.Count,
                command.Price,
                _orderDomainService
            );

            _orderRepository.Add(order);
            _orderRepository.SaveChanges();
        }

        public void FinallyOrder(FinallyOrderDto command)
        {
            var order = _orderRepository.GetById(command.Id);
            order.Finally();
            _orderRepository.Update(order);
            _orderRepository.SaveChanges();
            _smsService.SendSms(new SmsBody()
            {
                PhoneNumber="090112564",
                Message = " test"
            });
        }


        public OrderDto GetOrderById(long id)
        {
            var order = _orderRepository.GetById(id);

            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                TotalItems = order.TotalItems,
                TotalPrice = order.TotalPrice,
                IsFinally = order.IsFinally,

                Items = order.Items.Select(item => new OrderItemDto
                {
                    ProductId = item.ProductId,
                    Count = item.Count,
                    Price = item.Price
                }).ToList()
            };
        }



        public List<OrderDto> GetOrders()
        {
            return _orderRepository.GetAll()
                .Select(order => new OrderDto
                {
                    Id = order.Id,
                    UserId = order.UserId,
                    TotalItems = order.TotalItems,
                    TotalPrice = order.TotalPrice,
                    IsFinally = order.IsFinally,

                    Items = order.Items.Select(item => new OrderItemDto
                    {
                        ProductId = item.ProductId,
                        Count = item.Count,
                        Price = item.Price
                    }).ToList()

                }).ToList();
        }

    }
}
