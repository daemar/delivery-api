using Delivery.Application.Interface.Repositories;
using Delivery.Application.Interface.Services;
using Delivery.Application.Responses;
using Delivery.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Delivery.Application.Services
{
    public class ProductService:IProductService
    {
        private IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<Response<int>> AddAsync(Product product)
        {
            product.CreatedOn = DateTime.UtcNow;
            var response = await _productRepository.AddAsync(product);
            var message = response > 0 ? "Producto insertado de manera exitosa" : response == 0 ?
                            "Error al ingresar producto" : "Producto ya existe";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<ProductResponse>> GetByIDAsync(string id)
        {
            var response = await _productRepository.GetByIdAsync(id);
            var message = response != null ? "Información del producto" : "Producto no existe";
            var product = new ProductResponse
            {
                ID = response.ID,
                Code = response.Code,
                ProductCategoryID = response.ProductCategoryID,
                RestaurantID=response.RestaurantID, 
                Name = response.Name,
                Description = response.Description,
                Price = response.Price,
                Image = response.Image,
                Quantity= response.Quantity,
                Available= response.Available, 
            };
            return new Response<ProductResponse>
            {
                Data = product,
                Message = message
            };
        }
        public async Task<Response<int>> UpdateAsync(Product product)
        {
            var article = await _productRepository.GetByIdAsync(product.ID.ToString());
            article.ID=product.ID;
            article.Code = product.Code;
            article.ProductCategoryID = product.ProductCategoryID;
            article.RestaurantID = product.RestaurantID;
            article.Name = product.Name;
            article.Description = product.Description;
            article.Price = product.Price;
            article.Image = product.Image;
            article.Quantity = product.Quantity;
            article.Available = product.Available;
            article.UpdatedOn = DateTime.UtcNow;
            var response = await _productRepository.UpdateAsync(article);
            var message = response > 0 ? "Producto modificado de manera exitosa" : "Error al modificar producto";
            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
        public async Task<Response<int>> DeleteAsync(string ID)
        {
            var response = await _productRepository.DeleteAsync(ID);
            var message = response == 1 ? "Producto eliminado" : "Error al intentar eliminar producto";

            return new Response<int>
            {
                Data = response,
                Message = message
            };
        }
    }
}
