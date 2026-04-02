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
    public class RoleService:IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }
        public async Task<Response<int>> AddAsync(Role role)
        {
            var response = await _roleRepository.AddAsync(role);
            var message = response > 0 ? "Rol insertado de manera exitosa" : response == 0 ?
                            "Error al ingresar rol" : "Rol ya existe";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<Role>> GetByIDAsync(string id)
        {
            var response = await _roleRepository.GetByIdAsync(id);
            var message = response != null ? "Información del rol" : "rol no existe";
            var role = new Role
            {
                ID = response.ID,
                Name = response.Name,
            };
            return new Response<Role>
            {
                Data = role,
                Message = message
            };
        }
        public async Task<Response<int>> UpdateAsync(Role role)
        {
            var rolee = await _roleRepository.GetByIdAsync(role.ID.ToString());
            rolee.Name = role.Name;
            var response = await _roleRepository.UpdateAsync(rolee);
            var message = response > 0 ? "Rol modificado de manera exitosa" : "Error al modificar rol";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<int>> DeleteAsync(string ID)
        {
            var response = await _roleRepository.DeleteAsync(ID);
            var message = response == 1 ? "Rol eliminada" : "Error al intentar eliminar rol";

            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
    }
}
