using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Services
{
    public interface IPaymentService
    {
        Task<Response<Payment>> GetByOrder(string  orderId);
        Task<Response<int>> AddAsync(Payment payment);
        Task<Response<int>> UpdateAsync(Payment payment);
    }
}
