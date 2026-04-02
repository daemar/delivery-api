using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Services
{
    public interface IOrderDetailsService
    {
         Task<Response<int>> AddAsync(OrderDetail order);
         Task<Response<OrderDetail>> GetByIDAsync(string id);
         Task<Response<List<OrderDetail>>> GetByOrderAsync(string orderID);        
    }
}
