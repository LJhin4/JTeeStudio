using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using TeeStudioAPI.Database.DTOs;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Database.Object;
using TeeStudioAPI.Service.Implement;
using TeeStudioAPI.Service.Interface;

namespace TeeStudioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImageController : BaseController
    {
        private readonly IImageService _imageService;

        public ImageController(IImageService imageService)
        {
            _imageService = imageService;
        }

        [HttpGet("get-image-by-id")]
        public async Task<IActionResult> GetImageById(int id)
        {
            try
            {
                var result = await _imageService.GetImageByIdAsync(id);
                if (result == null || !result.Success)
                    return BadRequest(result.Message);

                // Tránh trường hợp user khác cố ý dùng api để get ảnh theo id khác
                if(result.Data.UserId != CurrentUserId)
                {
                    return BadRequest("User have not permission");
                }    
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-image-by-user")]
        public async Task<IActionResult> GetImagesByUser([FromQuery] ImageSearch img)
        {
            try
            {
                // Tránh trường hợp user khác cố ý dùng api để get ảnh theo id khác
                if (img.UserId != CurrentUserId)
                {
                    return BadRequest("User have not permission");
                }

                var result = await _imageService.GetImagesByUserAsync(img);
                if (!result.Success)
                    return BadRequest(result.Message);

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("delete-image")]
        public async Task<IActionResult> DeleteImageById(long id)
        {
            try
            {
                var result = await _imageService.DeleteImageAsync(id, CurrentUserId.Value);
                if (!result.Success)
                    return BadRequest(result.Message);

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            try
            {
                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var result = await _imageService.UploadImageAsync(file);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                else
                {
                    if (CurrentUserId == null)
                    {
                        return BadRequest("Current user is not authenticated.");
                    }
                    var urlImage = $"{Request.Scheme}://{Request.Host}{result.Data}";
                    Image image = new Image
                    {
                        UserId = (int)CurrentUserId,
                        StorageUrl = urlImage,
                        FileName = fileName,
                        IsUpload = true
                    };

                    var saveResult = await _imageService.SaveImageAsync(image);
                    if (!saveResult.Success)
                    {
                        return BadRequest(saveResult.Message);
                    }
                    return Ok(urlImage);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
