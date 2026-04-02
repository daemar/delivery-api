using Delivery.Application.Interface.Services;
using Delivery.Application.Requests;
using Delivery.Application.Services;
using Delivery.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.API.Controllers
{
    [Route("api/product")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpPost("register")]
        [Authorize]
        public async Task<IActionResult> Register([FromBody] ProductRequest product)
        {
            if (product == null)
            {
                return BadRequest(new { message = "No hay información para ingresar" });
            }
            var article = new Product
            {
                ID = product.ID,
                Code = product.Code,
                ProductCategoryID = product.ProductCategoryID,
                RestaurantID=product.RestaurantID, 
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Image = product.Image,
                Quantity= product.Quantity,
                Available= product.Available, 
            };
            var response = await _productService.AddAsync(article);
            return Ok(response);
        }
        [HttpGet("getBy/{id}")]
        [Authorize]
        public async Task<IActionResult> GetByID(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new { message = "Se requiere un ID válido" });
            }
            var response = await _productService.GetByIDAsync(id);
            return Ok(response);
        }
        [HttpPut("update")]
        [Authorize]
        public async Task<IActionResult> Update(ProductRequest product)
        {
            if (product == null)
            {
                return BadRequest(new { message = "No hay información para modifcar" });
            }
            var article = new Product
            {
                ID = product.ID,
                Code = product.Code,
                ProductCategoryID = product.ProductCategoryID,
                RestaurantID = product.RestaurantID,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Image = product.Image,
                Quantity = product.Quantity,
                Available = product.Available,
            };
            var response = await _productService.UpdateAsync(article);
            return Ok(response);
        }
        [HttpPut("delete/{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new { message = "Se requiere un ID válido" });
            }
            var response = await _productService.DeleteAsync(id);
            return Ok(response);
        }
    }
}
