using AutoMapper;
using Clean_arch.Api.ViewModels.Products;
using Clean_arch.Query.Products.GetList;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clean_arch.Api.Controllers.V2
{
    [Route("v{version:apiVersion}/[controller]")]
    [ApiVersion("2.0")]
    [ApiController]
    public class ProductController : V1.ProductController
    {
        public ProductController(
            IMediator mediator,
            IMapper mapper) : base(mediator, mapper)
        {
        }

        [HttpGet]
        //[Authorize]
        public override async Task<IActionResult> GetProducts()
        {
            var products = await _mediator.Send(
                new GetProductListQuery()
            );

            var result = _mapper
                .Map<List<ProductViewModel>>(products)
                .AddLinks();

            return Ok(new
            {
                Version = "2.0",
                Count = result.Count,
                Data = result
            });
        }
    }
}