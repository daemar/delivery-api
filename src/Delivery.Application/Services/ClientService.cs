using Delivery.Application.Interface.Repositories;
using Delivery.Application.Interface.Services;
using Delivery.Application.Interfaces.Repositories;
using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Delivery.Application.Services
{
    public class ClientService:IClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }
        public async Task<Response<int>> AddAsync(Client client)
        {
            client.CreatedOn = DateTime.UtcNow;
            var response = await _clientRepository.AddAsync(client);
            var message = response > 0 ? "Cliente insertado de manera exitosa" : response == 0 ?
                            "Error al ingresar cliente" : "Cliente ya existe";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<ClientResponse>> GetByIDAsync(string id)
        {
            var response = await _clientRepository.GetByIdAsync(id);
            var message = response != null ? "Información del cliente" : "Cliente no existe";
            var client = new ClientResponse
            {
                ID = response.ID,
                Name = response.Name,
                Phone = response.Phone,
                Email = response.Email,
                Address= response.Address,
            };
            return new Response<ClientResponse>
            {
                Data = client,
                Message = message
            };
        }
        public async Task<Response<int>> UpdateAsync(Client client)
        {
            var clientModel = await _clientRepository.GetByIdAsync(client.ID);
            clientModel.Name = client.Name;
            clientModel.Phone = client.Phone;
            clientModel.Email = client.Email;
            clientModel.Address = client.Address;
            clientModel.UpdatedOn = DateTime.UtcNow;
            var response = await _clientRepository.UpdateAsync(clientModel);
            var message = response > 0 ? "Cliente modificado de manera exitosa" : "Error al modificar cliente";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<int>> DeleteAsync(string ID)
        {
            var response = await _clientRepository.DeleteAsync(ID);
            var message = response ==1 ? "Cliente eliminado" : "Error al intentar eliminar cliente";
       
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
    }
}
