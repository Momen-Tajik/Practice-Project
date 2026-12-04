using Clean_arch.Application.Orders;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {

        private IOrderServives _orderServives;

        public OrderController(IOrderServives orderServives)
        {
            _orderServives = orderServives;
        }

        [HttpGet]
        public IActionResult GetOrders()
        {
            return Ok(_orderServives.GetOrders());
        }
    }
}
