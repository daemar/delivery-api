using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Requests
{
    public class CreateOrderRequest
    {
        public Order order { get; set; }
        public List<OrderDetail> orderDetail { get; set; }
    }
}
