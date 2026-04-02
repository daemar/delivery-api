using Delivery.Application.Interface.Services;
using Delivery.Application.Requests;
using Delivery.Application.Services;
using Delivery.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.API.Controllers
{
    [Route("api/client")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] ClientRequest client)
        {
            if (client == null)
            {
                return BadRequest(new { message = "No hay información para ingresar" });
            }
            var clientModel = new Client
            {
                ID = client.ID,
                Name = client.Name,
                Phone = client.Phone,
                Email = client.Email,
                Address = client.Address,
            };
            var response = await _clientService.AddAsync(clientModel);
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
            var response = await _clientService.GetByIDAsync(id);
            return Ok(response);
        }
        [HttpPut("update")]
        [Authorize]
        public async Task<IActionResult> Update(ClientRequest client)
        {
            if (client == null)
            {
                return BadRequest(new { message = "No hay información para modifcar" });
            }
            var clientModel = new Client
            {
                ID = client.ID,
                Name = client.Name,
                Phone = client.Phone,
                Email = client.Email,
                Address = client.Address,
            };
            var response = await _clientService.UpdateAsync(clientModel);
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
            var response = await _clientService.DeleteAsync(id);
            return Ok(response);
        }
    }
}
