using Clean_arch.Domain.Orders;
using Clean_arch.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Infrastructure.Persistent.Memory
{
    public  class Context
    {
        public  List<Product> Products { get; set; }
        public  List<Order> Orders { get; set; } 
    }
}
