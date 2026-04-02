using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Interface.Services
{
    public interface ICardService
    {
        Task <Response<int>> AddAsync(Card card);
        Task<Response<Card>> GetByIDAsync(string ID);
        Task<Response<List<Card>>> GetAllAsync(string CLientID);
        Task<Response<int>> UpdateAsync(Card client);
        Task<Response<int>> DeleteAsync(string id);
    }
}
