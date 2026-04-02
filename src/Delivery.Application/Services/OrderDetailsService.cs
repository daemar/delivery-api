using Delivery.Application.Interface.Repositories;
using Delivery.Application.Interface.Services;
using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Services
{
    public class OrderDetailsService:IOrderDetailsService
    {
        private readonly IOrderDetailsRepository _orderDetailsRepository;

        public OrderDetailsService(IOrderDetailsRepository orderDetailsRepository)
        {
            _orderDetailsRepository = orderDetailsRepository;
        }
        public async Task<Response<int>> AddAsync(OrderDetail orderdetails)
        {
            orderdetails.ID=Guid.NewGuid();
            var response = await _orderDetailsRepository.AddAsync(orderdetails);
            var message = response > 0 ? "Orden procesada" : "Error al ingresar la orden";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<OrderDetail>> GetByIDAsync(string id)
        {
            var response = await _orderDetailsRepository.GetByIdAsync(id);
            var message = response != null ? "Información de ordern" : "Orden no existe";
            /*var client = new ClientResponse
            {
                ID = response.ID,
                Name = response.Name,
                Phone = response.Phone,
                Email = response.Email,
                Address = response.Address,
            };*/
            return new Response<OrderDetail>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<List<OrderDetail>>> GetByOrderAsync(string orderID)
        {
            var response= await _orderDetailsRepository.GetEntitiesAsync(od => od.OrderID.ToString() == orderID);
            var message = response != null ? "Información de ordern" : "Orden no existe";
            /*var client = new ClientResponse
            {
                ID = response.ID,
                Name = response.Name,
                Phone = response.Phone,
                Email = response.Email,
                Address = response.Address,
            };*/
            return new Response<List<OrderDetail>>
            {
                Data = response,
                Message = message
            };
        }
    }
}
