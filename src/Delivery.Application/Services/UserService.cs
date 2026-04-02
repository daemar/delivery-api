using Delivery.Application.Interface.Services;
using Delivery.Application.Interfaces.Repositories;
using Delivery.Application.Requests;
using Delivery.Application.Responses;
using Delivery.Domain;
using Delivery.Domain.Entities;
using Hangfire;
using MailKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Delivery.Application.Services
{
    public class UserService:IUserService
    {
        private readonly IUserRepository _userRepository;
        private ITokenService _tokenService;
        private IHashingService _hashingService;
        private readonly ISendEmailService _sendEmailService;
        public UserService(IUserRepository userRepository, ITokenService tokenService,IHashingService hashingService, ISendEmailService sendEmailService)
        {
            _userRepository = userRepository;
             _tokenService = tokenService;
            _hashingService = hashingService;
            _sendEmailService= sendEmailService;
        }
        public async Task<Response<UserResponse>> LoginAsync(string username, string password)
        {
            if (username == null || password == null) 
            {
                return new Response<UserResponse>
                {
                    Message = "Debe colocar usuario y contraseña"
                };
            }
            var response=await _userRepository.LoginAsync(username, password);
            if (response == null) 
            {
                return new Response<UserResponse>
                {
                    Message = "Usuario o contraseña inválidos"
                };
            }
            var token = _tokenService.GenerateJwtToken(response,1);
            var data = new UserResponse
            {
                ID = response.ID,
                UserName = response.UserName,
                Token = token,
                RefreshToken = response.RefreshToken,
            };
            return new Response<UserResponse>
            {
                Data = data,
                Message = "Sesión iniciada con éxito"
            };

        }
        public async Task<Response<UserResponse>> RefreshTokenAsync(string username, string refreshtoken)
        {
            if (username == null)
            {
                return new Response<UserResponse>
                {
                    Message = "Debe colocar usuario"
                };
            }
            var response = await _userRepository.RefreshTokenAsync(username,refreshtoken);
            if (response == null)
            {
                return new Response<UserResponse>
                {
                    Message = "Error la gerar toke, la sesión sera cerrada"
                };
            }
            var token = _tokenService.GenerateJwtToken(response,24);
            var data = new UserResponse
            {
                ID = response.ID,
                UserName = response.UserName,
                Token = token,
                RefreshToken= response.RefreshToken,
            };
            return new Response<UserResponse>
            {
                Data = data,
                Message = "Token generado con éxito"
            };
        }
        public async Task<Response<PasswordResetsResponse>> ForgotPasswordAsync(string email)
        {
            var result = await _userRepository.GetEntitiesAsync(u => u.UserName ==email);
            var response = result.FirstOrDefault();
            if (response != null)
            {
                Random random = new Random();
                int otp = random.Next(100000, 999999);
                var code = otp.ToString();
                var token = _tokenService.GenerateJwtToken(response, 1);
                var data = new PasswordResetsResponse 
                { 
                    ID=response.ID,
                    UserName=response.UserName,
                    Token= token,
                    Code = code,

                };
                var request = new MailRequest()
                {
                    Body = $@"<html>
                    <body>
                        {Literals.Hello},
                        <br>
                        {Literals.PasswordResetRequest}
                        <br>
                        {Literals.VerificationCode}<strong>{code}</strong>
                        <br>
                        <br>
                        {Literals.IgnoreMail}
                        <br>
                    </body>
                    </html>",
                    Subject = Literals.Subjet,
                    To = email,
                    From = "daemaro@gmail.com",

                };
                 await _sendEmailService.SendAsync(request);
                return new Response<PasswordResetsResponse>
                {
                    Data = data,
                    Message = "Información enviada con éxito"
                };
            }
            else 
            {
                return new Response<PasswordResetsResponse>
                {
                    Data = null,
                    Message = "No se puedo enviar la informacón, verificar correo"
                };
            }
        }
        public async Task<Response<int>> AddAsync(User user)
        {
            var response= await _userRepository.CrearteAsync(user);
            var message = response > 0 ? "Usuario insertado de manera exitosa" : response==0 ? 
                            "Error al ingresar usuario" : "Usuario ya existe";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<UserResponse>> GetByIDAsync(string id)
        {
            var response= await _userRepository.GetByIdAsync(id);
            var message = response!=null ? "Información del usuario" :"Usuario no existe";
            var usr = new UserResponse
            {
                ID=response.ID,
                UserName = response.UserName,
            };
            return new Response<UserResponse>
            {
                Data = usr,
                Message=message
            };
        }
        public async Task<Response<int>> UpdateAsync(User user)
        {
            var usr =  await _userRepository.GetByIdAsync(user.ID);
            usr.RoleID = user.RoleID;
            usr.UpdatedOn = DateTime.UtcNow;
            var response = await _userRepository.UpdateAsync(usr);
            var message = response > 0 ? "Usuario modificado de manera exitosa" : "Error al modificar usuario";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<int>> ChangePasswordAsync(User user)
        {
            string salt;
            var usr = await _userRepository.GetByIdAsync(user.ID);
            var pwd = _hashingService.CreateHash(user.Password, out salt);
            usr.Password = pwd;
            usr.Salt = salt;
            usr.UpdatedOn = DateTime.UtcNow;
            var response = await _userRepository.UpdateAsync(usr);
            var message = response > 0 ? "Contraseña modificada de manera exitosa" : "Error al modificar contraseña";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<int>> DeleteAsync(string ID)
        {
            var response = await _userRepository.DeleteAsync(ID);
            var message = response > 0 ? "Usuario eliminado de manera exitosa" : "Error al eliminar usuario";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
    }
}
