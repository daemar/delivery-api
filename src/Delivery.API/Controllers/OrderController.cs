using Delivery.Application.Interface.Services;
using Delivery.Application.Requests;
using Delivery.Application.Services;
using Delivery.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.API.Controllers
{
    [Route("api/order")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        [HttpPost("register")]
        [Authorize]
        public async Task<IActionResult> Register([FromBody] Order order)
        {
            if (order == null)
            {
                return BadRequest(new { message = "No hay información para ingresar" });
            }
            var response = await _orderService.AddAsync(order);
            return Ok(response);
        }
        [HttpGet("getByClientid/{clientId}")]
        [Authorize]
        public async Task<IActionResult> GetByClient(string clientId)
        {
            if (string.IsNullOrEmpty(clientId))
            {
                return BadRequest(new { message = "Se requiere un ID válido" });
            }
            var response = await _orderService.GetByCLientAsync(clientId);
            return Ok(response);
        }
        [HttpGet("getByDate/{date}")]
        [Authorize]
        public async Task<IActionResult> GetByDate(DateTime date)
        {
            if (date!=null)
            {
                return BadRequest(new { message = "Se requiere una fecha" });
            }
            var response = await _orderService.GetByDateAsync(date);
            return Ok(response);
        }
        [HttpGet("getByDeliveryDriver/{deliveryDriverId}")]
        [Authorize]
        public async Task<IActionResult> GetByID(string deliveryDriverId)
        {
            if (string.IsNullOrEmpty(deliveryDriverId))
            {
                return BadRequest(new { message = "Se requiere una fecha" });
            }
            var response = await _orderService.GetByDeliverDriverAsync(deliveryDriverId);
            return Ok(response);
        }
    }
}
