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
    public class DeliveryDriverService:IDeliveryDriverService
    {
        private IDeliveryDriverRepository _deliveryDriverRepository;

        public DeliveryDriverService(IDeliveryDriverRepository deliveryDriverRepository)
        {
            _deliveryDriverRepository = deliveryDriverRepository;
        }
        public async Task<Response<int>> AddAsync(DeliveryDriver deliveryDriver)
        {
            deliveryDriver.CreatedOn = DateTime.UtcNow;
            var response = await _deliveryDriverRepository.AddAsync(deliveryDriver);
            var message = response > 0 ? "Repartidor insertado de manera exitosa" : response == 0 ?
                            "Error al ingresar repartidor" : "Repartidor ya existe";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<DeliveryDriverResponse>> GetByIDAsync(string id)
        {
            var response = await _deliveryDriverRepository.GetByIdAsync(id);
            var message = response != null ? "Información del repartidor" : "Repartidor no existe";
            var deliveryDriver = new DeliveryDriverResponse
            {
                ID = response.ID,
                Name = response.Name,
                Vehicle=response.Vehicle,
                Phone = response.Phone, 
            };
            return new Response<DeliveryDriverResponse>
            {
                Data = deliveryDriver,
                Message = message
            };
        }
        public async Task<Response<int>> UpdateAsync(DeliveryDriver deliveryDriver)
        {
            var delivery = await _deliveryDriverRepository.GetByIdAsync(deliveryDriver.ID);
            delivery.Name =  deliveryDriver.Name;
            delivery.Vehicle = deliveryDriver.Vehicle;
            delivery.Phone = deliveryDriver.Phone;
            delivery.UpdatedOn = DateTime.UtcNow;
            var response = await _deliveryDriverRepository.UpdateAsync(delivery);
            var message = response > 0 ? "Repartidor modificado de manera exitosa" : "Error al modificar repartidor";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<int>> DeleteAsync(string ID)
        {
            throw new NotImplementedException();
        }
    }
}
