using Microsoft.AspNetCore.Hosting;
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
    }
}
