using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Services
{
    public interface IProductService
    {
        Task<Response<int>> AddAsync(Product product);
        Task<Response<ProductResponse>> GetByIDAsync(string ID);
        Task<Response<int>> UpdateAsync(Product product);
        Task<Response<int>> DeleteAsync(string ID);
    }
}
