using Delivery.Application.Interface.Repositories;
using Delivery.Application.Interface.Services;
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
    public class ProductCategoryService:IProductCategoryService
    {
        private readonly IProductCategoryRepository _productCategoryRepository;

        public ProductCategoryService(IProductCategoryRepository productCategoryRepository)
        {
            _productCategoryRepository = productCategoryRepository;
        }
        public async Task<Response<int>> AddAsync(ProductCategory productCategory)
        {
            var response = await _productCategoryRepository.AddAsync(productCategory);
            var message = response > 0 ? "Categoria insertada de manera exitosa" : response == 0 ?
                            "Error al ingresar categoria" : "Categoria ya existe";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<ProductCategory>> GetByIDAsync(string id)
        {
            var response = await _productCategoryRepository.GetByIdAsync(id);
            var message = response != null ? "Información de la categoria" : "Categoria no existe";
            var productCategory = new ProductCategory
            {
                ID = response.ID,
                Name = response.Name,
            };
            return new Response<ProductCategory>
            {
                Data = productCategory,
                Message = message
            };
        }
        public async Task<Response<List<ProductCategoryResponse>>> GetAllDAsync()
        {
            var list = new List<ProductCategoryResponse>();
            var model = new ProductCategoryResponse();
            var response = await _productCategoryRepository.GetAllAsync();
            var message = response != null ? "Listado de la categorias" : "No se encontraron categorias";
            foreach (var item in response)
            {
                 model = new ProductCategoryResponse 
                { 
                    ID = item.ID,
                    Name = item.Name,
                    Image=item.Image,
                };

                list.Add(model);
            }
            return new Response<List<ProductCategoryResponse>>
            {
                Data = list,
                Message = message
            };
        }
        public async Task<Response<ProductCategory>> GetProductAsync(string ID)
        {
            var response = await _productCategoryRepository.GetEntitiesAsync(
                filter: c => c.ID.ToString() == ID,
                include: query => query.Include(cp => cp.Product)
             );
            var result=response.FirstOrDefault();
            var message = response != null ? "Listado de productos por categoria" : "No hay productos para mostrar";

            return new Response<ProductCategory>
            {
                Data = result,
                Message = message
            };
        }
        public async Task<Response<int>> UpdateAsync(ProductCategory productCategory)
        {
            var category = await _productCategoryRepository.GetByIdAsync(productCategory.ID.ToString());
            category.Name = category.Name;           
            var response = await _productCategoryRepository.UpdateAsync(category);
            var message = response > 0 ? "Categoria modificada de manera exitosa" : "Error al modificar categoria";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<int>> DeleteAsync(string ID)
        {
            var response = await _productCategoryRepository.DeleteAsync(ID);
            var message = response == 1 ? "Categoria eliminada" : "Error al intentar eliminar categoria";

            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
    }
}
