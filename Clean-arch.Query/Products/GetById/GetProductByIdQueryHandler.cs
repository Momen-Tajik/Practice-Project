using Clean_arch.Infrastructure.Persistent.EF;
using Clean_arch.Query.Models.Products;
using Clean_arch.Query.Products.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Clean_arch.Query.Products.GetById
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductQueryModel?> 
    {
        private readonly IProductQueryRepository _readRepository;

        public GetProductByIdQueryHandler(IProductQueryRepository readRepository)
        {
            _readRepository = readRepository;
        }

        public async Task<ProductQueryModel?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            return await _readRepository.GetByIdAsync(request.ProductId);
        }
    }

}
