using Clean_arch.Application.Orders.DTOs;
using Clean_arch.Contracts;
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
        private readonly IOrderRepository _orderRepository;
        private readonly ISmsService _smsService;
        public OrderServices(IOrderRepository orderRepository, ISmsService smsService)
        {
            _orderRepository = orderRepository;
            _smsService = smsService;
        }
        public void AddOrder(AddOrderDto command)
        {
            var order = new Order(command.ProductId, command.Count, Money.FromToman(command.Price.Value));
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
            return new OrderDto()
            {
                Id = id,
                ProductId = order.ProductId,
                Count = order.Count,
                Price = order.Price,
            };

        }

        public List<OrderDto> GetOrders()
        {
            return _orderRepository.GetAll().Select(order => new OrderDto()
            {
                Id = order.Id,
                ProductId = order.ProductId,
                Count = order.Count,
                Price = order.Price,
            }).ToList();
        }
    }
}
