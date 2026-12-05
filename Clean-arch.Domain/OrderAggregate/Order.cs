using Clean_arch.Domain.OrderAggregate;
using Clean_arch.Domain.OrderAggregate.Services;
using Clean_arch.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.Orders
{
    public class Order
    {
        public long Id { get; private set; }
        public Guid ProductId { get; private set; }
        public int TotalItems { get; private set; }
        public int TotalPrice;
        public bool IsFinally { get; private set; }
        public DateTime FinallyDate { get; private set; }
        public ICollection<OrderItem> Items { get; private set; }
        public Order( Guid productId,int count, Money price)
        {
            ProductId = productId;

        }

        public void Finally() 
        {
            IsFinally = true;
            FinallyDate = DateTime.Now;
        }

        public void AddItem(Guid productId, int count, Money price,IOrderDomainService orderService) 
        {
            if (orderService.IsProductNotExist(productId))
                throw new Exception("sdffs");
            if (Items.Any(p => p.ProductId == productId))
                return;
            Items.Add(new OrderItem(Id , count, productId,Money.FromToman(price.Value)));
            TotalItems+=count;
        }

        public void Remove(Guid productId)
        {
            var product = Items.FirstOrDefault(p => p.ProductId == productId);
            if (product == null)
                throw new Exception("sdsd");
            TotalItems -= Items.Count;
        }
    }
}
