//using Clean_arch.Domain.Orders;
//using Clean_arch.Domain.Orders.Repository;
//using System;
//using System.Collections.Generic;
//using System.Linq;

//namespace Clean_arch.Infrastructure.Persistent.Memory.Orders
//{
//    public class OrderRepository : IOrderRepository
//    {
//        private readonly Context _context;

//        public OrderRepository(Context context)
//        {
//            _context = context;
//        }

//        public void Add(Order order)
//        {
//            _context.Orders.Add(order);
//        }

//        public void Delete(long id)
//        {
//            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
//            _context.Orders.Remove(order);
//        }

//        public List<Order> GetAll()
//        {
//            return _context.Orders;
//        }

//        public Order GetById(long id)
//        {
//            return _context.Orders.FirstOrDefault(o => o.Id == id);
//        }

//        public void SaveChanges()
//        {
//            //
//        }

//        public void Update(Order order)
//        {
//            var oldOrder = _context.Orders.FirstOrDefault(o => o.Id == order.Id);

//            _context.Orders.Remove(oldOrder);
//            _context.Orders.Add(order);
//        }
//    }
//}