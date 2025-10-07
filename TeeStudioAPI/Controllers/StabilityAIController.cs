using Microsoft.AspNetCore.Mvc;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Database.Object;
using TeeStudioAPI.Service;
using TeeStudioAPI.Service.Implement;
using TeeStudioAPI.Service.Interface;

namespace TeeStudioAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StabilityAIController : BaseController
    {

        private readonly StabilityAIService _stabilityAIService;
        private readonly IConfiguration _configuration;
        private readonly IImageService _imageService;

        public StabilityAIController(StabilityAIService StabilityAIService, IConfiguration configuration, IImageService imageService)
        {
            _stabilityAIService = StabilityAIService;
            _configuration = configuration;
            _imageService = imageService;
        }
        #region Create Image StabilityAI
        [HttpPost("generate-image-core")]
        public async Task<IActionResult> GenerateImageCore(string promt)
        {
            try
            {
                var fileName = $"core_stabilityAI_{Guid.NewGuid()}.png";
                string url = _configuration["Api:StabilityAI:Core"];
                var result = await _stabilityAIService.GenerateImageStabilityAI(promt, url, fileName);
                if(!result.Success)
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
        [HttpPost("generate-image-ultra")]
        public async Task<IActionResult> GenerateImageUltra(string promt)
        {
            try
            {
                var fileName = $"ultra_stabilityAI_{Guid.NewGuid()}.png";
                string url = _configuration["Api:StabilityAI:Core"];
                var result = await _stabilityAIService.GenerateImageStabilityAI(promt, url, fileName);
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
        [HttpPost("generate-image-sd3")]
        public async Task<IActionResult> GenerateImageSd3(string promt)
        {
            try
            {
                var fileName = $"sd3_stabilityAI_{Guid.NewGuid()}.png";
                string url = _configuration["Api:StabilityAI:Sd3"];
                var result = await _stabilityAIService.GenerateImageStabilityAI(promt, url, fileName);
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
        #endregion

        //#region Control

        //[HttpPost("control-image-structure")]
        //public async Task<IActionResult> ControlImageStructure(string promt, IFormFile imageFile)
        //{
        //    try
        //    {
        //        string url = _configuration["Api:StabilityAI:Structure"];
        //        var result = await _stabilityAIService.GenerateImageStabilityControl(promt, url, imageFile, "structure");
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
        //[HttpPost("control-image-sketch")]
        //public async Task<IActionResult> ControlImageSketch(string promt, IFormFile imageFile)
        //{
        //    try
        //    {
        //        string url = _configuration["Api:StabilityAI:Sketch"];
        //        var result = await _stabilityAIService.GenerateImageStabilityControl(promt, url, imageFile, "sketch");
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
        //[HttpPost("control-image-style")]
        //public async Task<IActionResult> ControlImageStyle(string promt, IFormFile imageFile)
        //{
        //    try
        //    {
        //        string url = _configuration["Api:StabilityAI:Style"];
        //        var result = await _stabilityAIService.GenerateImageStabilityControl(promt, url, imageFile, "style");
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
        //[HttpPost("control-image-style-transfer")]
        //public async Task<IActionResult> ControlImageStyleTransfer(IFormFile imageFile, IFormFile styleFile)
        //{
        //    try
        //    {
        //        string url = _configuration["Api:StabilityAI:StyleTransfer"];
        //        var result = await _stabilityAIService.GenerateImageStabilityStyleTransfer("", url, imageFile, styleFile, "transfer");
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
        //#endregion
    }
}
