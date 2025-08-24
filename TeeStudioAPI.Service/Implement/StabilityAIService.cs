using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.Net.Http.Headers;
using System.Text;
using TeeStudioAPI.Database.Object;

namespace TeeStudioAPI.Service.Implement
{
    public class StabilityAIService
    {
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ExtensionService _extensionService;
        public StabilityAIService(IConfiguration configuration, IHttpClientFactory httpClientFactory, ExtensionService extensionService)
        {
            _config = configuration;
            _httpClientFactory = httpClientFactory;
            _extensionService = extensionService;
        }
        public async Task<Result<string>> GenerateImageStabilityAI(string promt, string url, string fileName)
        {
            try 
            {
                string apiKey = _config["ApiKey:StabilityAI"];
                if (string.IsNullOrEmpty(apiKey))
                    return new Result<string>() { Success = false, Message = "Missing Stability AI API Key" };

                // Prepare HTTP client
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                // Build multipart form data content
                var form = new MultipartFormDataContent();

                // Helper to add form field with proper Content-Disposition
                void AddFormField(string name, string value)
                {
                    var fieldContent = new StringContent(value ?? string.Empty, Encoding.UTF8);
                    fieldContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                    {
                        Name = $"\"{name}\""
                    };
                    form.Add(fieldContent);
                }

                AddFormField("prompt", promt);
                AddFormField("negative_prompt", string.Empty);
                AddFormField("aspect_ratio", "1:1");
                AddFormField("seed", "0");
                AddFormField("output_format", "png");
                //if (!string.IsNullOrWhiteSpace(request.StylePreset) && request.StylePreset != "None")
                //{
                //    AddFormField("style_preset", request.StylePreset);
                //}

                //// Send request
                var response = await client.PostAsync(url, form);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return new Result<string>() { Success = false, Message = error };
                }

                // Read image binary
                var imageBytes = await response.Content.ReadAsByteArrayAsync();

                // Optional: check finish-reason header
                if (response.Headers.TryGetValues("finish-reason", out var reasons) && reasons.Contains("CONTENT_FILTERED"))
                {
                    return new Result<string>() { Success = false, Message = "Image generation failed due to content filter." };
                }

                var pathSave = _config["FolderSave:StabilityAI"];
                var result = await _extensionService.SaveFile(fileName, imageBytes, pathSave);

                if (result.Success)
                {
                    return new Result<string>() { Success = true, Data = result.Data };
                }
                else
                {
                    return new Result<string>() { Success = false, Message = result.Message ?? "Failed to save image." };
                }
            }
            catch(Exception ex)
            {
                return new Result<string>() { Success = false, Message = ex.Message };
            }
        }
        public async Task<Result<string>> GenerateImageStabilityControl(string promt, string url, IFormFile imageFile, string typeUrl)
        {
            try
            {
                string apiKey = _config["ApiKey:StabilityAI"];
                if (string.IsNullOrEmpty(apiKey))
                    return new Result<string>() { Success = false, Message = "Missing Stability AI API Key" };

                if (imageFile == null || imageFile.Length == 0)
                {
                    return new Result<string>() { Success = false, Message = "Image is required." };
                }

                // 2. Ensure the image is PNG, convert if necessary
                byte[] originalBytes;
                string originalFileName = Path.GetFileNameWithoutExtension(imageFile.FileName) + ".png";
                string contentType = "image/png";
                using (var ms = new MemoryStream())
                {
                    await imageFile.CopyToAsync(ms);
                    var inputBytes = ms.ToArray();

                    if (imageFile.ContentType == "image/png")
                    {
                        originalBytes = inputBytes;
                    }
                    else
                    {
                        // Convert to PNG using ImageSharp
                        using (var inputStream = new MemoryStream(inputBytes))
                        using (var image = SixLabors.ImageSharp.Image.Load<Rgba32>(inputStream))
                        using (var outStream = new MemoryStream())
                        {
                            image.SaveAsPng(outStream);
                            originalBytes = outStream.ToArray();
                        }
                    }
                }

                var imgContent = new ByteArrayContent(originalBytes);
                imgContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);

                var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Add("Accept", "image/*");
                request.Headers.Add("Authorization", $"Bearer {apiKey}");
                // With this block (ensures Content-Disposition header with name is set for each part):
                var content = new MultipartFormDataContent();

                void AddFormField(string name, string value)
                {
                    var fieldContent = new StringContent(value ?? string.Empty, Encoding.UTF8);
                    fieldContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                    {
                        Name = $"\"{name}\""
                    };
                    content.Add(fieldContent);
                }

                // Add image part with correct Content-Disposition
                imgContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                {
                    Name = "\"image\"",
                    FileName = $"\"{originalFileName}\""
                };
                content.Add(imgContent);

                // Add other fields
                AddFormField("prompt", promt);
                AddFormField("control_strength", "0.7");
                AddFormField("output_format", "jpeg");
                AddFormField("negative_prompt", "");
                AddFormField("seed", "0");

                request.Content = content;
                var response = await client.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return new Result<string>() { Success = false, Message = error };
                }

                // Read image binary
                var imageBytes = await response.Content.ReadAsByteArrayAsync();

                // Optional: check finish-reason header
                if (response.Headers.TryGetValues("finish-reason", out var reasons) && reasons.Contains("CONTENT_FILTERED"))
                {
                    return new Result<string>() { Success = false, Message = "Image generation failed due to content filter." };
                }

                var pathSave = _config["FolderSave:StabilityAI"];
                var result = await _extensionService.SaveFile($"{typeUrl}_stabilityAI_{Guid.NewGuid()}.png", imageBytes, pathSave);

                if (result.Success)
                {
                    return new Result<string>() { Success = true, Data = result.Data };
                }
                else
                {
                    return new Result<string>() { Success = false, Message = result.Message ?? "Failed to save image." };
                }
            }
            catch (Exception ex)
            {
                return new Result<string>() { Success = false, Message = ex.Message };
            }
        }
        public async Task<Result<string>> GenerateImageStabilityStyleTransfer(string promt, string url, IFormFile initImage, IFormFile styleImage, string typeUrl)
        {
            try
            {
                string apiKey = _config["ApiKey:StabilityAI"];
                if (string.IsNullOrEmpty(apiKey))
                    return new Result<string>() { Success = false, Message = "Missing Stability AI API Key" };

                if (initImage == null || initImage.Length == 0)
                {
                    return new Result<string>() { Success = false, Message = "initImage is required." };
                }
                if (styleImage == null || styleImage.Length == 0)
                {
                    return new Result<string>() { Success = false, Message = "Image is required." };
                }

                // 2. Ensure the image is PNG, convert if necessary
                byte[] originalBytes;
                string originalFileName = Path.GetFileNameWithoutExtension(initImage.FileName) + ".png";
                string contentType = "image/png";
                using (var ms = new MemoryStream())
                {
                    await initImage.CopyToAsync(ms);
                    var inputBytes = ms.ToArray();

                    if (initImage.ContentType == "image/png")
                    {
                        originalBytes = inputBytes;
                    }
                    else
                    {
                        // Convert to PNG using ImageSharp
                        using (var inputStream = new MemoryStream(inputBytes))
                        using (var image = SixLabors.ImageSharp.Image.Load<Rgba32>(inputStream))
                        using (var outStream = new MemoryStream())
                        {
                            image.SaveAsPng(outStream);
                            originalBytes = outStream.ToArray();
                        }
                    }
                }
                var imgContent = new ByteArrayContent(originalBytes);
                imgContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                imgContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                {
                    Name = "\"init_image\"",
                    FileName = $"\"{originalFileName}\""
                };

                // 3. Ensure the image is PNG, convert if necessary - Style Image
                ByteArrayContent styleImgContent = null;
                if (styleImage != null && styleImage.Length > 0)
                {
                    byte[] styleBytes;
                    string styleFileName = Path.GetFileNameWithoutExtension(styleImage.FileName) + ".png";
                    using (var ms = new MemoryStream())
                    {
                        await styleImage.CopyToAsync(ms);
                        var inputBytes = ms.ToArray();

                        if (styleImage.ContentType == "image/png")
                        {
                            styleBytes = inputBytes;
                        }
                        else
                        {
                            using (var inputStream = new MemoryStream(inputBytes))
                            using (var image = SixLabors.ImageSharp.Image.Load<Rgba32>(inputStream))
                            using (var outStream = new MemoryStream())
                            {
                                image.SaveAsPng(outStream);
                                styleBytes = outStream.ToArray();
                            }
                        }
                    }
                    styleImgContent = new ByteArrayContent(styleBytes);
                    styleImgContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                    styleImgContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                    {
                        Name = "\"style_image\"",
                        FileName = $"\"{styleFileName}\""
                    };
                }

                //var client = new HttpClient();
                //var request = new HttpRequestMessage(HttpMethod.Post, url);
                //request.Headers.Add("Accept", "image/*");
                //request.Headers.Add("Authorization", $"Bearer {apiKey}");
                var client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Add("Accept", "image/*");
                // KHÔNG cần thêm dòng request.Headers.Add("Authorization", ...) nữa
                // With this block (ensures Content-Disposition header with name is set for each part):
                var content = new MultipartFormDataContent();

                void AddFormField(string name, string value)
                {
                    var fieldContent = new StringContent(value ?? string.Empty, Encoding.UTF8);
                    fieldContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                    {
                        Name = $"\"{name}\""
                    };
                    content.Add(fieldContent);
                }

                content.Add(imgContent);
                if (styleImgContent != null)
                    content.Add(styleImgContent);

                // Add other fields
                AddFormField("output_format", "webp");

                request.Content = content;
                var response = await client.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return new Result<string>() { Success = false, Message = error };
                }

                // Read image binary
                var imageBytes = await response.Content.ReadAsByteArrayAsync();

                // Optional: check finish-reason header
                if (response.Headers.TryGetValues("finish-reason", out var reasons) && reasons.Contains("CONTENT_FILTERED"))
                {
                    return new Result<string>() { Success = false, Message = "Image generation failed due to content filter." };
                }

                var pathSave = _config["FolderSave:StabilityAI"];
                var result = await _extensionService.SaveFile($"{typeUrl}_stabilityAI_{Guid.NewGuid()}.png", imageBytes, pathSave);

                if (result.Success)
                {
                    return new Result<string>() { Success = true, Data = result.Data };
                }
                else
                {
                    return new Result<string>() { Success = false, Message = result.Message ?? "Failed to save image." };
                }
            }
            catch (Exception ex)
            {
                return new Result<string>() { Success = false, Message = ex.Message };
            }
        }
    }
}
