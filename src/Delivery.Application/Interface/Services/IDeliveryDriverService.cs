using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Services
{
    public interface IDeliveryDriverService
    {
        Task<Response<int>> AddAsync(DeliveryDriver client);
        Task<Response<DeliveryDriverResponse>> GetByIDAsync(string ID);
        Task<Response<int>> UpdateAsync(DeliveryDriver deliveryDriver);
        Task<Response<int>> DeleteAsync(string ID);
    }
}
