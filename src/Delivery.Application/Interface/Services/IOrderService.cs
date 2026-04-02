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
    public interface IOrderService
    {
        Task<Response<Order>> AddAsync(Order createorder);
        Task<Response<List<Order>>> GetByCLientAsync(string clientId);
        Task<Response<List<Order>>> GetByDateAsync(DateTime date);
        Task<Response<List<Order>>> GetByDeliverDriverAsync(string deliveryDriverId);
    }
}
