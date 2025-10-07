using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TeeStudioAPI.Database.DTOs;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Service.Interface;

namespace TeeStudioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public ProductController(IProductService productService, IMapper mapper, IWebHostEnvironment env)
        {
            _productService = productService;
            _mapper = mapper;
            _env = env;
        }

        #region Product CRUD

        [HttpGet("get-all-products")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var result = await _productService.GetAllProductsAsync();
                if (!result.Success) 
                    return BadRequest(result.Message);
                var data = _mapper.Map<List<ProductDto>>(result.Data);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-product-by-id")]
        public async Task<IActionResult> GetProductById(long id)
        {
            try
            {
                var result = await _productService.GetProductByIdAsync(id);
                if (!result.Success) return NotFound(result.Message);
                var data = _mapper.Map<ProductDto>(result.Data);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("save-product")]
        public async Task<IActionResult> SaveProduct([FromBody] ProductDto ProductDto)
        {
            try
            {
                var result = await _productService.SaveProductAsync(ProductDto);
                if (!result.Success) return BadRequest(result.Message);
                var data = _mapper.Map<ProductDto>(result.Data);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("delete-product")]
        public async Task<IActionResult> DeleteProduct(long id)
        {
            try
            {
                var result = await _productService.DeleteProductAsync(id);
                if (!result.Success) 
                    return NotFound(result.Message);
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region ProductVariant CRUD

        [HttpGet("get-product-variant-by-product-id")]
        public async Task<IActionResult> GetVariantsByProductId(long productId)
        {
            try
            {
                var result = await _productService.GetVariantsByProductIdAsync(productId);
                if (!result.Success) return NotFound(result.Message);
                var data = _mapper.Map<List<ProductVariantDto>>(result.Data);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-product-variant-by-id")]
        public async Task<IActionResult> GetProductVariantById(long id)
        {
            try
            {
                var result = await _productService.GetProductVariantByIdAsync(id);
                if (!result.Success) 
                    return NotFound(result.Message);
                var data = _mapper.Map<ProductVariantDto>(result.Data);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("save-product-variant")]
        public async Task<IActionResult> SaveProductVariant([FromForm] ProductVariantDto dto)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(dto.ProductId);
                if(product == null)
                {
                    return NotFound("Product not found.");
                }    

                var result = await _productService.SaveProductVariantAsync(dto, Request);
                if (!result.Success) 
                    return BadRequest(result.Message);
                var data = _mapper.Map<ProductVariantDto>(result.Data);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("delete-product-variant")]
        public async Task<IActionResult> DeleteProductVariant(long id)
        {
            try
            {
                var result = await _productService.DeleteProductVariantAsync(id);
                if (!result.Success) 
                    return NotFound(result.Message);
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion
    }
}