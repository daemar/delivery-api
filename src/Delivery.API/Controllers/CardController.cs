using Delivery.Application.Interface.Services;
using Delivery.Application.Requests;
using Delivery.Application.Services;
using Delivery.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.API.Controllers
{
    [Route("api/card")]
    [ApiController]
    public class CardController : ControllerBase
    {
        private ICardService _cardService;

        public CardController(ICardService cardService)
        {
            _cardService = cardService;
        }
        [HttpPost("register")]
        [Authorize]
        public async Task<IActionResult> Register([FromBody] Card card)
        {
            if (card == null)
            {
                return BadRequest(new { message = "No hay información para ingresar" });
            }
            
            var response = await _cardService.AddAsync(card);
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
            var response = await _cardService.GetByIDAsync(id);
            return Ok(response);
        }
        [HttpGet("getByClient/{CLientID}")]
        [Authorize]
        public async Task<IActionResult> GetAll(string ClientID)
        {
            if (string.IsNullOrEmpty(ClientID))
            {
                return BadRequest(new { message = "Se requiere un ID válido" });
            }
            var response = await _cardService.GetAllAsync(ClientID);
            return Ok(response);
        }
        [HttpPut("update")]
        [Authorize]
        public async Task<IActionResult> Update(Card card)
        {
            if (card == null)
            {
                return BadRequest(new { message = "No hay información para modifcar" });
            }
            var response = await _cardService.UpdateAsync(card);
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
            var response = await _cardService.DeleteAsync(id);
            return Ok(response);
        }
    }
}
