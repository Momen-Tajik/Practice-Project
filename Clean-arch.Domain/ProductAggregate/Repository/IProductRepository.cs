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
        Task<Product> GetById(Guid productId);
        List<Product> GetAll();
        void Delete(Guid productId);
        Task SaveChanges();

        bool IsProductExist(Guid Id);

    }
}
