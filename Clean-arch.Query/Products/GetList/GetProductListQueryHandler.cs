using Clean_arch.Query.Models.Products;
using MediatR;

namespace Clean_arch.Query.Products.GetList;

public class GetProductListQueryHandler: IRequestHandler<GetProductListQuery, List<ProductQueryModel>>
{
    private readonly IProductQueryRepository _readRepository;

    public GetProductListQueryHandler(IProductQueryRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<List<ProductQueryModel>> Handle(GetProductListQuery request,CancellationToken cancellationToken)
    {
        return await _readRepository.GetAllAsync();
    }
}