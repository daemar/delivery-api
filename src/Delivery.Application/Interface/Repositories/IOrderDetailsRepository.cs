using Delivery.Application.Interfaces.Repositories;
using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Repositories
{
    public interface IOrderDetailsRepository:IRepository<OrderDetail>
    {
        Task<List<OrderDetail>> GetByOrderAsync(string orderID);
    }
}
