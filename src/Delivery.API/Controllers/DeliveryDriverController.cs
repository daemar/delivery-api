using Delivery.Application.Interface.Services;
using Delivery.Application.Requests;
using Delivery.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.API.Controllers
{
    [Route("api/deliverydriver")]
    [ApiController]
    public class DeliveryDriverController : ControllerBase
    {
        private IDeliveryDriverService _deliveryDriverService;

        public DeliveryDriverController(IDeliveryDriverService deliveryDriverService)
        {
            _deliveryDriverService = deliveryDriverService;
        }
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] DeliveryDriverRequest deliveryDriver)
        {
            if (deliveryDriver == null)
            {
                return BadRequest(new { message = "No hay información para ingresar" });
            }
            var delivery = new DeliveryDriver
            {
                ID = deliveryDriver.ID,
                Name = deliveryDriver.Name,
                Vehicle = deliveryDriver.Vehicle,
                Phone = deliveryDriver.Phone,
            };
            var response = await _deliveryDriverService.AddAsync(delivery);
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
            var response = await _deliveryDriverService.GetByIDAsync(id);
            return Ok(response);
        }
        [HttpPut("update")]
        [Authorize]
        public async Task<IActionResult> Update(DeliveryDriverRequest deliveryDriver)
        {
            if (deliveryDriver == null)
            {
                return BadRequest(new { message = "No hay información para modifcar" });
            }
            var delivery = new DeliveryDriver
            {
                ID = deliveryDriver.ID,
                Name = deliveryDriver.Name,
                Vehicle = deliveryDriver.Vehicle,
                Phone = deliveryDriver.Phone,
            };
            var response = await _deliveryDriverService.UpdateAsync(delivery);
            return Ok(response);
        }
        [HttpPut("delete/{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new { message = "Se requiere un ID válido" });
            }
            var response = await _deliveryDriverService.DeleteAsync(id);
            return Ok(response);
        }
    }
}
