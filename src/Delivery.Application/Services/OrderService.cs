using Delivery.Application.Interface.Repositories;
using Delivery.Application.Interface.Services;
using Delivery.Application.Requests;
using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Services
{
    public class OrderService:IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderDetailsRepository _orderDetailsRepository;

        public OrderService(IOrderRepository orderRepository, IOrderDetailsRepository orderDetailsRepository)
        {
            _orderRepository = orderRepository;
            _orderDetailsRepository= orderDetailsRepository;
        }

        public async Task<Response<Order>> AddAsync(Order createorder)
        {
            var order = createorder;
            var orderDetail = createorder.OrderDetails;
            var newOrder=new Order();
            order.DateTime = DateTime.UtcNow;
            order.ID = Guid.NewGuid();
            int result = await _orderRepository.ExecuteInTransactionAsync(async () =>
            {
                 newOrder = await _orderRepository.AddAndReturnEntityAsync(order);
                foreach (var detalle in orderDetail)
                {
                    detalle.OrderID = newOrder.ID;
                }
                await _orderDetailsRepository.AddRangeAsync(orderDetail);
                newOrder.Subtotal = orderDetail.Sum(d => d.Quantity * d.Price);
                await _orderRepository.UpdateAsync(newOrder);
            });
            newOrder.OrderDetails= orderDetail;
            
            var message = result ==1 ? "Orden procesada" : "Error al ingresar la orden";
            return new Response<Order>
            {
                Data =newOrder,
                Message = message
            };
        }
        public async Task<Response<List<Order>>> GetByCLientAsync(string clientId)
        {
            var response=await _orderRepository.GetEntitiesAsync(
                filter: o => o.ClientID == clientId,
                include: query => query.Include(od => od.OrderDetails)                                     
             );
            var message = response != null ? "Información de la orden" : "Orden no existe";
             
            return new Response<List<Order>>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<List<Order>>> GetByDateAsync(DateTime date)
        {
            var response = await _orderRepository.GetEntitiesAsync(
                filter: o => o.DateTime == date,
                include: query => query.Include(od => od.OrderDetails)
             );
            var message = response != null ? "Información de pedidos" : "Pedido no existe";

            return new Response<List<Order>>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<List<Order>>> GetByDeliverDriverAsync(string deliveryDriverId)
        {
            var response = await _orderRepository.GetEntitiesAsync(
                filter: o => o.DeliveryDriverID == deliveryDriverId,
                include: query => query.Include(od => od.OrderDetails)
             );
            var message = response != null ? "Información de pedidos" : "Pedido no existe";

            return new Response<List<Order>>
            {
                Data = response,
                Message = message
            };
        }
    }
}
