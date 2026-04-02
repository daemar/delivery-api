using Delivery.Application.Interface.Services;
using Delivery.Application.Interfaces.Repositories;
using Delivery.Application.Responses;
using Delivery.Application.Services;
using Delivery.Domain.Entities;
using Delivery.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Infrastructure.Repositories
{
    public class UserRepository(ApplicationDbContext context, IRepository<User> userRepository, IHashingService hashingService, ITokenService tokenService) : Repository<User>(context), IUserRepository
    {
        private IRepository<User> _userRepository = userRepository;
        private IHashingService _hashingService=hashingService;
        private ITokenService _tokenService=tokenService;

        public async Task<User> LoginAsync(string username, string password)
        {
            var user = await GetUserByNameAsync(username);
            if (user != null && user.IsActive)
            {
                var result = _hashingService.ValidatePassword(password, user.Password, user.Salt) ? user : null;
                if (result != null)
                {
                    var refreshTokenHash = _tokenService.GenerateRefreshToken();
                    user.RefreshToken = refreshTokenHash;
                    await _userRepository.UpdateAsync(user);
                    return user;
                }
            }
            return null;
        }
        public async Task<User> RefreshTokenAsync(string username, string refreshtoken)
        {
            var user = await GetUserByNameAsync(username);
           
            if(user != null)
            {
                var result = await _userRepository.GetEntitiesAsync(u => u.RefreshToken == refreshtoken);
                if (result != null)
                {
                    var refreshTokenHash = _tokenService.GenerateRefreshToken();
                    user.RefreshToken = refreshTokenHash;
                    await _userRepository.UpdateAsync(user);
                    return user;
                }
            }
            return null;
        }
        public async Task<User> GetUserByNameAsync(string username)
        {
            var user = await _userRepository.GetEntitiesAsync(u => u.UserName == username);
            return user.FirstOrDefault();
        }

        public async Task<User> GetUserPasswordAsync(string userID)
        {
            var password=await _userRepository.GetEntitiesAsync(p=>p.ID==userID);
            return password.FirstOrDefault();
        }
        public async Task<int> CrearteAsync(User user)
        {
            var validateExists = await _userRepository.GetEntitiesAsync(u => u.UserName == user.UserName);
            var usr = validateExists.FirstOrDefault();
            if (usr == null)
            {
                string salt;
                var pwd = _hashingService.CreateHash(user.Password, out salt);
                user.Password = pwd;
                user.Salt = salt;
                user.IsActive = true;
                user.CreatedOn= DateTime.UtcNow;
                
               return await _userRepository.AddAsync(user);
                
            }
            else
            {
                return -1;
            }
        }
    }
}
