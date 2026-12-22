using AutoMapper;
using Clean_arch.Api.ViewModels.Products;
using Clean_arch.Application.Products.Create;
using Clean_arch.Application.Products.Edit;
using Clean_arch.Query.Models.Products;
using Clean_arch.Query.Products.GetById;
using Clean_arch.Query.Products.GetList;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clean_arch.Api.Controllers.V1
{
    [Route("v{version:ApiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        protected readonly IMediator _mediator;
        protected readonly IMapper _mapper;
        public ProductController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        //[Authorize]
        [HttpGet]
        public virtual async Task<IActionResult> GetProducts()
        {
            var products = await _mediator.Send(new GetProductListQuery());

            var result = _mapper
                .Map<List<ProductViewModel>>(products)
                .AddLinks();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductViewModel>> GetProductById(Guid id)
        {
            var product = await _mediator.Send(new GetProductByIdQuery(id));
            if (product == null)
                return NotFound("product not found");
            return _mapper.Map<ProductViewModel>(product).AddLinks();
        }

        [HttpPost]
        public async Task<IActionResult> CreatProduct(CreateProductCommand command)
        {
            var result = await _mediator.Send(command);
            var url = Url.Action(nameof(GetProductById), "Product", new { id = result }, Request.Scheme);
            return Created(url, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProduct(EditProductCommand command)
        {
            await _mediator.Send(command);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteProduct(EditProductCommand command)
        {
            //
            return Ok();
        }
    }
}
