using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using TeeStudioAPI.Database.Object;
using TeeStudioAPI.Database.Models;

namespace TeeStudioAPI.Service.Implement
{
    public class OpenAIService
    {
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ExtensionService _extensionService;
        public OpenAIService(IConfiguration configuration, IHttpClientFactory httpClientFactory, ExtensionService extensionService)
        {
            _config = configuration;
            _httpClientFactory = httpClientFactory;
            _extensionService = extensionService;
        }
        public async Task<Result<string>> GenerateImageOpenAI(string promt, string fileName)
        {
            try
            {
                string apiKey = _config["ApiKey:OpenAI"];
                string url = _config["Api:OpenAI:Generation"];
                string model = _config["Api:OpenAI:Model"];
                if (string.IsNullOrEmpty(apiKey))
                    return new Result<string>() { Success = false, Message = "Missing OpenAI API Key" };

                var client = new HttpClient();
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                // 1. Tạo payload yêu cầu ảnh từ DALL·E 3
                var payload = new
                {
                    model = "dall-e-3",
                    prompt = promt,
                    n = 1,
                    size = "1024x1024",
                    response_format = "b64_json"
                };

                var content = new StringContent(
                    JsonConvert.SerializeObject(payload),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync("https://api.openai.com/v1/images/generations", content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return new Result<string>() { Success = false, Message = error };
                }

                // 2. Lấy ảnh từ base64
                dynamic result = JsonConvert.DeserializeObject(responseString);
                string base64Image = result.data[0].b64_json;

                byte[] imageBytes = Convert.FromBase64String(base64Image);

                // Optional: check finish-reason header
                if (response.Headers.TryGetValues("finish-reason", out var reasons) && reasons.Contains("CONTENT_FILTERED"))
                {
                    return new Result<string>() { Success = false, Message = "Image generation failed due to content filter." };
                }

                var pathSave = _config["FolderSave:OpenAI"];
                var resultSave = await _extensionService.SaveFile(fileName, imageBytes, pathSave);

                if (resultSave.Success)
                {
                    return new Result<string>() { Success = true, Data = resultSave.Data };
                }
                else
                {
                    return new Result<string>() { Success = false, Message = resultSave.Message ?? "Failed to save image." };
                }
            }
            catch (Exception ex)
            {
                return new Result<string>() { Success = false, Message = ex.Message };
            }
        }
        public async Task<Result<string>> GenerateImageOpenAIVariation(IFormFile imageFile)
        {
            try
            {
                string apiKey = _config["ApiKey:OpenAI"];
                string url = _config["Api:OpenAI:Variation"];
                if (string.IsNullOrEmpty(apiKey))
                    return new Result<string>() { Success = false, Message = "Missing OpenAI API Key" };

                if (imageFile == null || imageFile.Length == 0)
                {
                    return new Result<string>() { Success = false, Message = "Vui lòng upload một file ảnh (PNG hoặc JPEG)." };
                }

                // 1. Đọc bytes từ IFormFile
                byte[] originalImageBytes;
                using (var ms = new MemoryStream())
                {
                    await imageFile.CopyToAsync(ms);
                    originalImageBytes = ms.ToArray();
                }

                // 2. Khởi tạo HttpClient và gán API Key
               var client = new HttpClient();
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                // 3. Tạo MultipartFormDataContent để gửi request
                var form = new MultipartFormDataContent();

                // Phần "image" chứa bytes ảnh gốc, tên file giữ đuôi .png hoặc .jpg
                var imgContent = new ByteArrayContent(originalImageBytes);
                // Giả sử client upload ảnh dưới dạng PNG hoặc JPEG
                imgContent.Headers.ContentType = new MediaTypeHeaderValue(imageFile.ContentType);
                form.Add(imgContent, "image", imageFile.FileName);

                // Số lượng biến thể muốn tạo (DALL·E 2 chỉ hỗ trợ n = 1..10, ví dụ ở đây dùng 1)
                form.Add(new StringContent("1"), "n");

                // Kích thước ảnh đầu ra (DALL·E 2 hỗ trợ 256x256, 512x512, 1024x1024)
                form.Add(new StringContent("1024x1024"), "size");

                // Yêu cầu trả về base64 (dễ dàng chuyển thành file PNG)
                form.Add(new StringContent("b64_json"), "response_format");

                // 4. Gửi request tới endpoint /v1/images/variations
                var response = await client.PostAsync(url, form);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return new Result<string>() { Success = false, Message = error };
                }

                // 5. Đọc kết quả JSON và lấy chuỗi base64
                dynamic result = JsonConvert.DeserializeObject(responseString);
                // Thông thường sẽ có "data": [ { "b64_json": "<data>" } ]
                string base64Image = result.data[0].b64_json;
                byte[] imageBytes = Convert.FromBase64String(base64Image);

                // Optional: check finish-reason header
                if (response.Headers.TryGetValues("finish-reason", out var reasons) && reasons.Contains("CONTENT_FILTERED"))
                {
                    return new Result<string>() { Success = false, Message = "Image generation failed due to content filter." };
                }

                var pathSave = _config["FolderSave:OpenAI"];
                var resultSave = await _extensionService.SaveFile($"variation_OpenAI_{Guid.NewGuid()}.png", imageBytes, pathSave);

                if (resultSave.Success)
                {
                    return new Result<string>() { Success = true, Data = resultSave.Data };
                }
                else
                {
                    return new Result<string>() { Success = false, Message = resultSave.Message ?? "Failed to save image." };
                }
            }
            catch (Exception ex)
            {
                return new Result<string>() { Success = false, Message = ex.Message };
            }
        }
    }
}
