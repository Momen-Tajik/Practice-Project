using Clean_arch.Domain.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.Products.Repository
{
    public interface IProductRepository
    {

        void Update(Product product);
        void Add(Product product);
        Product GetById(Guid productId);
        List<Product> GetAll();
        void Delete(Guid productId);
        void SaveChanges();

        bool IsProductExist(Guid Id);

    }
}
