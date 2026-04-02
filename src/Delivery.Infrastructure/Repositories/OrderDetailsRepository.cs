using Delivery.Application.Interface.Repositories;
using Delivery.Application.Interfaces.Repositories;
using Delivery.Domain.Entities;
using Delivery.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Infrastructure.Repositories
{
    public class OrderDetailsRepository(ApplicationDbContext context, IRepository<OrderDetail> orderDetailsRepository) : Repository<OrderDetail>(context), IOrderDetailsRepository
    {
        IRepository<OrderDetail> _orderDetailsRepository= orderDetailsRepository;
        public async Task<List<OrderDetail>> GetByOrderAsync(string orderID)
        {
            return await _orderDetailsRepository.GetEntitiesAsync(od => od.OrderID.ToString() == orderID);
        }
    }
}
