using Clean_arch.Query.Models.Products;
using Clean_arch.Query.Shared.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Query.Repositories
{
    public class ProductQueryRepository : BaseQueryRepository<ProductQueryModel>, IProductQueryRepository
    {
        public ProductQueryRepository(IMongoClient client) : base(client)
        {
        }
    }
}
