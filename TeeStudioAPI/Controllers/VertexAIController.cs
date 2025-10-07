using Microsoft.AspNetCore.Mvc;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Database.Object;
using TeeStudioAPI.Service;
using TeeStudioAPI.Service.Implement;
using TeeStudioAPI.Service.Implement;
using TeeStudioAPI.Service.Interface;

namespace TeeStudioAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class VertexAIController : BaseController
    {
        private readonly VertexAIService _vertexAIService;
        private readonly IConfiguration _configuration;
        private readonly ExtensionService _extensionService;
        private readonly IImageService _imageService;

        public VertexAIController(VertexAIService vertexAIService, IConfiguration configuration, ExtensionService extensionService, IImageService imageService)
        {
            _configuration = configuration;
            _vertexAIService = vertexAIService;
            _extensionService = extensionService;
            _imageService = imageService;
        }
        [HttpPost("generate-image")]
        public async Task<IActionResult> GenerateImage(string promt)
        {
            try
            {
                var fileName = $"VertexAI_{Guid.NewGuid()}.png";
                var result = await _vertexAIService.GenerateImageVertexAI(promt, fileName);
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
                        Promt = promt,
                        StorageUrl = urlImage,
                        FileName = fileName,
                        SourceType = (int?)SourceTypeEnum.OpenAI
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
        //[HttpPost("generate-image-translate")]
        //public async Task<IActionResult> GenerateImageTranslate(string promt)
        //{
        //    try
        //    {
        //        promt = await _extensionService.TranslateVietnameseToEnglishAsyncV2(promt);
        //        var result = await _vertexAIService.GenerateImageVertexAI(promt);
        //        if (!result.Success)
        //        {
        //            return BadRequest(result.Message);
        //        }
        //        return Ok($"{Request.Scheme}://{Request.Host}{result.Data}");
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}
    }
}
