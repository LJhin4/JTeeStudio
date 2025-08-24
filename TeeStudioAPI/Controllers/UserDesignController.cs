using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TeeStudioAPI.Database.DTOs;
using TeeStudioAPI.Service.Interface;

namespace TeeStudioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserDesignController : BaseController
    {
        private readonly IUserDesignService _userDesignService;
        private readonly IMapper _mapper;
        private readonly IProductService _productService;
        private readonly IUserDesignElementService _userDesignElementService;

        public UserDesignController(IUserDesignService userDesignService, IMapper mapper, IProductService productService, IUserDesignElementService userDesignElementService)
        {
            _userDesignService = userDesignService;
            _mapper = mapper;
            _productService = productService;
            _userDesignElementService = userDesignElementService;
        }

        #region UserDesign
        [HttpGet("get-user-designs-by-user-id")]
        public async Task<IActionResult> GetUserDesignByUserId(long userId)
        {
            // Tránh trường hợp user khác cố ý dùng api để get ảnh theo id khác
            if (userId != CurrentUserId)
            {
                return BadRequest("User have not permission");
            }

            var result = await _userDesignService.GetUserDesignsByUserIdAsync(userId);
            if (!result.Success) 
                return BadRequest(result.Message);

            var data = _mapper.Map<List<UserDesignDto>>(result.Data);
            return Ok(data);
        }

        [HttpGet("get-user-designs-by-id")]
        public async Task<IActionResult> GetUserDesignById(long id)
        {
            var result = await _userDesignService.GetUserDesignByIdAsync(id);
            if (!result.Success) 
                return NotFound(result.Message);

            // Tránh trường hợp user khác cố ý dùng api để get ảnh theo id khác
            if (result.Data.UserId != CurrentUserId)
            {
                return BadRequest("User have not permission");
            }

            var data = _mapper.Map<UserDesignDto>(result.Data);
            return Ok(data);
        }

        [HttpPost("save-user-designs")]
        public async Task<IActionResult> SaveUserDesign([FromBody] UserDesignDto dto)
        {
            if (CurrentUserId == null)
            {
                return BadRequest("Current user is not authenticated.");
            }
            if (dto.Id != null && dto.Id > 0)
            {
                if(dto.UserId != CurrentUserId)
                {
                    return BadRequest("User have not permission");
                }    
            }
            else
            {
                dto.UserId = CurrentUserId.Value;
            }    

            var productVarian = await _productService.GetProductVariantByIdAsync(dto.ProductVarianId);
            if (productVarian == null || productVarian.Success == false)
            {
                return NotFound("Product Variant is not found.");
            }

            var result = await _userDesignService.SaveUserDesignAsync(dto, Request);
            if (!result.Success) 
                return BadRequest(result.Message);
            var data = _mapper.Map<UserDesignDto>(result.Data);
            return Ok(data);
        }

        [HttpPost("delete-user-designs")]
        public async Task<IActionResult> DeleteUserDesign(long id)
        {
            var result = await _userDesignService.DeleteUserDesignAsync(id, CurrentUserId.Value);
            if (!result.Success) 
                return NotFound(result.Message);
            return Ok(new { success = true });
        }
        #endregion

        #region UserDesignElement
        [HttpGet("get-design-elements-by-id")]
        public async Task<IActionResult> GetUserDesignElementById(long id)
        {
            var result = await _userDesignElementService.GetUserDesignElementByIdAsync(id);
            if (!result.Success) return NotFound(result.Message);
            var data = _mapper.Map<UserDesignElementDto>(result.Data);
            return Ok(data);
        }

        [HttpGet("get-design-elements-by-user-design-id")]
        public async Task<IActionResult> GetUserDesignElementByDesignId(long userDesignId)
        {
            var result = await _userDesignElementService.GetUserDesignElementsByDesignIdAsync(userDesignId);
            if (!result.Success) return NotFound(result.Message);
            var data = _mapper.Map<List<UserDesignElementDto>>(result.Data);
            return Ok(data);
        }

        [HttpPost("save-design-elements")]
        public async Task<IActionResult> SaveUserDesignElement([FromBody] UserDesignElementDto dto)
        {
            if (dto.UserDesignId == null)
            {
                return BadRequest("UserDesignId cannot be null.");
            }

            var userDesign = await _userDesignService.GetUserDesignByIdAsync(dto.UserDesignId.Value);
            if (userDesign == null || userDesign.Success == false)
            {
                return NotFound("User Design is not found.");
            }

            var result = await _userDesignElementService.SaveUserDesignElementAsync(dto);
            if (!result.Success)
                return BadRequest(result.Message);
            var data = _mapper.Map<UserDesignElementDto>(result.Data);
            return Ok(data);
        }

        [HttpPost("delete-design-elements")]
        public async Task<IActionResult> DeleteUserDesignElement(long id)
        {
            var result = await _userDesignElementService.DeleteUserDesignElementAsync(id);
            if (!result.Success) return NotFound(result.Message);
            return Ok(new { success = true });
        }
        #endregion
    }
}