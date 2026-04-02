using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Services
{
    public interface IClientService
    {
        Task<Response<int>> AddAsync(Client client);
        Task<Response<ClientResponse>> GetByIDAsync(string ID);
        Task<Response<int>> UpdateAsync(Client client);
        Task<Response<int>> DeleteAsync(string ID);
    }
}
