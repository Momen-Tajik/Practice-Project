using Clean_arch.Infrastructure.Persistent.EF;
using Clean_arch.Query.Products.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Clean_arch.Query.Products.GetList
{
    public class GetProductListQueryHandler
        : IRequestHandler<GetProductListQuery, List<ProductDto>>
    {
        private readonly AppDbContext _context;

        public GetProductListQueryHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDto>> Handle(
            GetProductListQuery request,
            CancellationToken cancellationToken)
        {
            var products = await _context.Products
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return products
                .Select(ProductMapper.MapProductToDto)
                .ToList();
        }
    }
}