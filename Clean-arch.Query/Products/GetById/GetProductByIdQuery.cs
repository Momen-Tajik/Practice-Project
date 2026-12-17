using Clean_arch.Query.Models.Products;
using Clean_arch.Query.Products.DTOs;
using MediatR;


namespace Clean_arch.Query.Products.GetById
{
    public record GetProductByIdQuery (Guid ProductId):IRequest<ProductQueryModel>;

}
