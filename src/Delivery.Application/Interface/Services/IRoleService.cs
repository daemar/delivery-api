using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Services
{
    public interface IRoleService
    {
        Task<Response<int>> AddAsync(Role role);
        Task<Response<Role>> GetByIDAsync(string ID);
        Task<Response<int>> UpdateAsync(Role role);
        Task<Response<int>> DeleteAsync(string ID);
    }
}
