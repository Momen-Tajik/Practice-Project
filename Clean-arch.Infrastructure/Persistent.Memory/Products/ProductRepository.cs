//using Clean_arch.Domain.Products;
//using Clean_arch.Domain.Products.Repository;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Clean_arch.Infrastructure.Persistent.Memory.Products
//{
//    public class ProductRepository : IProductRepository
//    {
//        private readonly Context _context;
//        public ProductRepository(Context context)
//        {
//            _context = context;
//        }

//        public void Add(Product product)
//        {
//            _context.Products.Add(product);
//        }

//        public void Delete(Guid productId)
//        {
//            var product = _context.Products.FirstOrDefault(p=> p.Id == productId);
//            _context.Products.Remove(product);
//        }

//        public List<Product> GetAll()
//        {
//            return _context.Products;
//        }

//        public Product GetById(Guid productId)
//        {
//            return _context.Products.FirstOrDefault(p => p.Id == productId);
//        }

//        public bool IsProductExist(Guid Id)
//        {
//            return _context.Products.Any(p => p.Id == Id);
//        }

//        public void SaveChanges()
//        {
//            //
//        }

//        public void Update(Product product)
//        {
//            var oldproduct = _context.Products.FirstOrDefault(p => p.Id == product.Id);
//            _context.Products.Remove(oldproduct);
//            _context.Products.Add(product);
//        }
//    }
//}
