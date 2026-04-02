using Delivery.Application.Interface.Services;
using Delivery.Application.Requests;
using Delivery.Application.Services;
using Delivery.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.API.Controllers
{
    [Route("api/produtcategory")]
    [ApiController]
    public class ProductCategoryController : ControllerBase
    {
        private IProductCategoryService _productCategoryService;

        public ProductCategoryController(IProductCategoryService productCategoryService)
        {
            _productCategoryService = productCategoryService;
        }
        [HttpPost("register")]
        [Authorize]
        public async Task<IActionResult> Register([FromBody] ProductCategory productCategory)
        {
            if (productCategory == null)
            {
                return BadRequest(new { message = "No hay información para ingresar" });
            }
            var category = new ProductCategory { Name = productCategory.Name };
            var response = await _productCategoryService.AddAsync(category);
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
            var response = await _productCategoryService.GetByIDAsync(id);
            return Ok(response);
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {           
            var response = await _productCategoryService.GetAllDAsync();
            return Ok(response);
        }
        [HttpGet("getproducts/{id}")]
        [Authorize]
        public async Task<IActionResult> GetPorducts(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest(new { message = "Se requiere un ID válido" });
            }
            var response = await _productCategoryService.GetProductAsync(id);
            return Ok(response);
        }
        [HttpPut("update")]
        [Authorize]
        public async Task<IActionResult> Update(ProductCategory productCategory)
        {
            if (productCategory == null)
            {
                return BadRequest(new { message = "No hay información para modifcar" });
            }           
            var response = await _productCategoryService.UpdateAsync(productCategory);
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
            var response = await _productCategoryService.DeleteAsync(id);
            return Ok(response);
        }
    }
}
