using Microsoft.AspNetCore.Hosting;
using System.Net.Http;
using TeeStudioAPI.Database.Object;

namespace TeeStudioAPI.Service.Implement
{
    public class ExtensionService
    {
        private readonly IWebHostEnvironment _env;
        public ExtensionService(IWebHostEnvironment env)
        {
            _env = env;
        }
        public async Task<Result<string>> SaveFile(string fileName, byte[] fileContent, string path)
        {
            try
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, path);
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var filePath = Path.Combine(uploadsFolder, fileName);

                await File.WriteAllBytesAsync(filePath, fileContent);

                // Since we don't have access to HttpContext here, just return the relative path
                var url = $"/{path.TrimStart('/').TrimEnd('/')}/{fileName}";
                return new Result<string> { Success = true, Data = url };
            }
            catch (Exception ex)
            {
                return new Result<string> { Success = false, Message = "Failed to save file." };
            }
        }
        public async Task<Result<string>> SaveFile_V2(string fileName, byte[] fileContent, string path)
        {
            try
            {
                using var client = new HttpClient();

                // API key IMGBB (thay bằng key thật của bạn)
                string apiKey = "84722dc58ace3405eb33b5c2b1834007";

                using var content = new MultipartFormDataContent();
                content.Add(new ByteArrayContent(fileContent), "image", fileName);

                var response = await client.PostAsync($"https://api.imgbb.com/1/upload?key={apiKey}", content);

                if (!response.IsSuccessStatusCode)
                {
                    return new Result<string>
                    {
                        Success = false,
                        Message = $"Upload thất bại: {response.StatusCode}"
                    };
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = System.Text.Json.JsonDocument.Parse(json);

                // Lấy URL public từ JSON trả về
                var url = doc.RootElement.GetProperty("data").GetProperty("url").GetString();

                return new Result<string>
                {
                    Success = true,
                    Data = url
                };
            }
            catch (Exception ex)
            {
                return new Result<string>
                {
                    Success = false,
                    Message = $"Failed to upload file. Error: {ex.Message}"
                };
            }
        }

    }
}
