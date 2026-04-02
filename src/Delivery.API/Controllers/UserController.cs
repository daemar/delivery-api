using Delivery.Application.Interface.Services;
using Delivery.Application.Requests;
using Delivery.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.API.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UserLoginRequest user)
        {
            var response = await _userService.LoginAsync(user.UserName, user.Password);
            if (response == null)
                return Unauthorized(new { message = "Credenciales incorrectas" });

            return Ok(response);
        }
        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest refreshTokenRequest)
        {
            var response = await _userService.RefreshTokenAsync(refreshTokenRequest.UserName, refreshTokenRequest.RefreshToken);
            if (response == null)
                return Unauthorized(new { message = "Usuario no encontrado" });

            return Ok(response);
        }
        [HttpPost("create")]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] UserRequest user)
        {
            if (user == null)
            {
                return BadRequest(new { message = "No hay información para ingresar" });
            }
            var usr = new User 
            { 
                ID=user.ID,
                UserName=user.UserName,
                Password=user.Password,
                RoleID=user.RolID,
            };
            var response = await _userService.AddAsync(usr);
            return Ok(response);
        }
        [HttpGet("getBy/{id}")]
        [Authorize]
        public async Task<IActionResult> GetByID(string id)
        {
            if(string.IsNullOrEmpty(id))
            {
                return BadRequest(new { message = "Se requiere un ID válido" });
            }
            var response=await _userService.GetByIDAsync(id);
            return Ok(response);
        }
        [HttpPut("update")]
        [Authorize]
        public async Task<IActionResult> Update([FromBody] UserRequest user)
        {
            if (user == null)
            {
                return BadRequest(new { message = "No hay información para modifcar" });
            }
            var usr = new User
            {
                ID = user.ID,
                RoleID=user.RolID,
            };
            var response = await _userService.UpdateAsync(usr);
            return Ok(response);
        }
        [HttpPut("changepwd")]
        [Authorize]
        public async Task<IActionResult> ChancePassword([FromBody] ChangePasswordRequest user)
        {
            if (user == null)
            {
                return BadRequest(new { message = "No hay información para modifcar" });
            }
            var usr = new User
            {
                ID = user.ID,
                Password = user.newPassword,
                
            };
            var response = await _userService.ChangePasswordAsync(usr);
            return Ok(response);
        }
        [HttpGet("forgotpwd/{email}")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (email==string.Empty)
            {
                return BadRequest(new { message = "Debe colocar un correo" });
            }
            var response = await _userService.ForgotPasswordAsync(email);
            return Ok(response);
        }
    }
}
