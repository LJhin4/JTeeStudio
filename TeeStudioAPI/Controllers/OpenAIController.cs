using Microsoft.AspNetCore.Mvc;
using TeeStudioAPI.Service;
using TeeStudioAPI.Service.Implement;
using TeeStudioAPI.Service.Interface;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Database.Object;

namespace TeeStudioAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OpenAIController : BaseController
    {
        private readonly OpenAIService _openAIService;
        private readonly IConfiguration _configuration;
        private readonly IImageService _imageService;

        public OpenAIController(OpenAIService openAIService, IConfiguration configuration, IImageService imageService)
        {
            _configuration = configuration;
            _openAIService = openAIService;
            _imageService = imageService;
        }
        [HttpPost("generate-image")]
        public async Task<IActionResult> GenerateImage(string promt)
        {
            try
            {
                string model = _configuration["Api:OpenAI:Model"];
                var fileName = $"{model}_OpenAI_{Guid.NewGuid()}.png";
                var result = await _openAIService.GenerateImageOpenAI(promt, fileName);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                {
                    if(CurrentUserId == null)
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
        //[HttpPost("variation-image")]
        //public async Task<IActionResult> VariationImage(IFormFile imageFile)
        //{
        //    try
        //    {
        //        var result = await _openAIService.GenerateImageOpenAIVariation(imageFile);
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
