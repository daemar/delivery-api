using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interfaces.Repositories
{
    public interface IUserRepository:IRepository<User>
    {
        Task<User> LoginAsync(string username, string password);
        Task<User> RefreshTokenAsync(string username, string refreshtoken);
        Task<User> GetUserByNameAsync(string username);
        Task<User> GetUserPasswordAsync(string userID);
        Task<int> CrearteAsync(User user);
    }
}
