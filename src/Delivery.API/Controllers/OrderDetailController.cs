using Delivery.Application.Interface.Services;
using Delivery.Application.Services;
using Delivery.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.API.Controllers
{
    [Route("api/orderdetail")]
    [ApiController]
    public class OrderDetailController : ControllerBase
    {
        private IOrderDetailsService _orderDetailsService;

        public OrderDetailController(IOrderDetailsService orderDetailsService)
        {
            _orderDetailsService = orderDetailsService;
        }
        [HttpPost("register")]
        [Authorize]
        public async Task<IActionResult> Register([FromBody] OrderDetail orderDetail)
        {
            if (orderDetail == null)
            {
                return BadRequest(new { message = "No hay información para ingresar" });
            }
            /*var order = new Order
            {
                ID = client.ID,
                Name = client.Name,
                Phone = client.Phone,
                Email = client.Email,
                Address = client.Address,
            };*/
            var response = await _orderDetailsService.AddAsync(orderDetail);
            return Ok(response);
        }
        [HttpGet("getBy/{id}")]
        [Authorize]
        public async Task<IActionResult> GetByID(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new { message = "Se requiere un ID válido" });
            }
            var response = await _orderDetailsService.GetByIDAsync(id);
            return Ok(response);
        }
        [HttpGet("getByOrder/{id}")]
        [Authorize]
        public async Task<IActionResult> GetByOrder(string orderID)
        {
            if (string.IsNullOrEmpty(orderID))
            {
                return BadRequest(new { message = "Se requiere un ID válido" });
            }
            var response = await _orderDetailsService.GetByOrderAsync(orderID);
            return Ok(response);
        }
    }
}
