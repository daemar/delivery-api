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
    public class CardService : ICardService
    {
        private ICardRepository _cardRepository;

        public CardService(ICardRepository cardRepository)
        {
            _cardRepository = cardRepository;
        }

        public async Task<Response<int>> AddAsync(Card card)
        {
            var response = await _cardRepository.AddAsync(card);
            var message = response > 0 ? "Tarjeta insertada de manera exitosa" : response == 0 ?
                            "Error al ingresar tarjeta" : "Tarjeta ya existe";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }

        public async Task<Response<List<Card>>> GetAllAsync(string CLientID)
        {
            var response= await _cardRepository.GetEntitiesAsync(card => card.ClientID == CLientID);
            var message = response != null ? "Listado de tarjetas" : "Error al obtener tarjetas";
            return new Response<List<Card>>()
            {
                Data = response,
                Message = message

            };
        }

        public async Task<Response<Card>> GetByIDAsync(string ID)
        {
            var response = await _cardRepository.GetByIdAsync(ID); ;
            var message = response != null ? "Información de tarjeta" : "Error al obtener tarjeta";
            return new Response<Card>()
            {
                Data = response,
                Message = message

            };
        }

        public async Task<Response<int>> UpdateAsync(Card card)
        {
            var response = await _cardRepository.UpdateAsync(card);
            var message = response > 0 ? "Tarjeta modificada de manera exitosa" : "Error al modificar tarjeta";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<int>> DeleteAsync(string id)
        {
            var response = await _cardRepository.DeleteAsync(id);
            var message = response > 0 ? "Tarjeta eliminada de manera exitosa" : "Error al eliminar tarjeta";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
    }
}
