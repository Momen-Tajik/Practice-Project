using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.Orders.Repository
{
    public interface IOrderRepository
    {
        void Update(Order order);
        void Add(Order order);
        Order GetById(long id);
        List<Order> GetAll();
        void SaveChanges();
    }
}
