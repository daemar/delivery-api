using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Services
{
    public interface IProductCategoryService
    {
        Task<Response<int>> AddAsync(ProductCategory productCategory);
        Task<Response<ProductCategory>> GetByIDAsync(string ID);
        Task<Response<List<ProductCategoryResponse>>> GetAllDAsync();
        Task<Response<ProductCategory>> GetProductAsync(string ID);
        Task<Response<int>> UpdateAsync(ProductCategory productCategory);
        Task<Response<int>> DeleteAsync(string ID);
    }
}
