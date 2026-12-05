using Clean_arch.Domain.OrderAggregate.Services;
using Clean_arch.Domain.Products.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Application.Orders.Services
{
    public class OrderDomainService : IOrderDomainService
    {
        private readonly IProductRepository _productRepository;

        public OrderDomainService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public bool IsProductNotExist(Guid productId)
        {
            var productIsExist = _productRepository.IsProductExist(productId);
            return !productIsExist;
        }
    }
}
