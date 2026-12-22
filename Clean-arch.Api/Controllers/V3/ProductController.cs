using AutoMapper;
using Clean_arch.Api.ViewModels.Products;
using Clean_arch.Query.Products.GetList;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clean_arch.Api.Controllers.V3
{
    [Route("v{version:apiVersion}/[controller]")]
    [ApiVersion("3.0")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public ProductController(
            IMediator mediator,
            IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        // GET: api/v3/Product
        [HttpGet]
        public async Task<IActionResult> BrowseProducts()
        {
            var products = await _mediator.Send(
                new GetProductListQuery()
            );

            var result = _mapper
                .Map<List<ProductViewModel>>(products)
                .AddLinks();

            return Ok(new
            {
                Message = "Products retrieved successfully",
                TotalCount = result.Count,
                Products = result
            });
        }

        // GET: api/v3/Product/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> FindProduct(Guid id)
        {
            var product = await _mediator.Send(
                new Clean_arch.Query.Products.GetById.GetProductByIdQuery(id)
            );

            if (product == null)
                return NotFound(new
                {
                    Message = "Product was not found"
                });

            var result = _mapper
                .Map<ProductViewModel>(product)
                .AddLinks();

            return Ok(new
            {
                Message = "Product found",
                Data = result
            });
        }

        // GET: api/v3/Product/summary
        [HttpGet("summary")]
        public async Task<IActionResult> GetProductSummary()
        {
            var products = await _mediator.Send(
                new GetProductListQuery()
            );

            return Ok(new
            {
                TotalProducts = products.Count(),
                Message = "Product summary retrieved"
            });
        }
    }
}