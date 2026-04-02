using Delivery.Application.Requests;
using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Services
{
    public interface IUserService
    {
        Task<Response<UserResponse>> LoginAsync(string username, string password);
        Task<Response<UserResponse>> RefreshTokenAsync(string username, string refreshtoken);
        Task<Response<PasswordResetsResponse>> ForgotPasswordAsync(string email);
        Task<Response<int>> AddAsync(User user);
        Task<Response<UserResponse>> GetByIDAsync(string ID);
        Task<Response<int>> UpdateAsync(User user);
        Task<Response<int>> ChangePasswordAsync(User user);
        Task<Response<int>> DeleteAsync(string ID);
    }
}
