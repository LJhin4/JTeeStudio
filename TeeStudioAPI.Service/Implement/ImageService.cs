using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TeeStudioAPI.Database.Context;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Database.Object;
using TeeStudioAPI.Service.Interface;

namespace TeeStudioAPI.Service.Implement
{
    public class ImageService : IImageService
    {
        private readonly EComDbContext _db;
        private readonly IConfiguration _config;
        private readonly ExtensionService _extensionService;

        public ImageService(EComDbContext db, IConfiguration config, ExtensionService extensionService)
        {
            _db = db;
            _config = config;
            _extensionService = extensionService;
        }

        public async Task<Result<Image>> SaveImageAsync(Image image)
        {
            image.CreatedOn = DateTime.Now;
            image.ModifiedOn = DateTime.Now;
            image.RecordStatus = 1;
            _db.Images.Add(image);
            await _db.SaveChangesAsync();
            return new Result<Image> { Success = true, Data = image };
        }

        public async Task<Result<Image?>> GetImageByIdAsync(long id)
        {
            var image = await _db.Images.FirstOrDefaultAsync(x => x.Id == id && x.RecordStatus != 99);
            if (image == null)
                return new Result<Image?> { Success = false, Message = "Image not found." };
            return new Result<Image?> { Success = true, Data = image };
        }

        public async Task<Result<bool>> DeleteImageAsync(long id, int userId)
        {
            var image = await _db.Images.FirstOrDefaultAsync(x => x.Id == id && x.RecordStatus != 99);
            if (image == null)
                return new Result<bool> { Success = false, Message = "Image not found." };
            if (image.UserId == userId)
                return new Result<bool> { Success = false, Message = "User have not permission." };
            image.RecordStatus = 99;
            image.ModifiedOn = DateTime.Now;
            await _db.SaveChangesAsync();
            return new Result<bool> { Success = true, Data = true };
        }

        public async Task<Result<List<Image>>> GetImagesByUserAsync(ImageSearch img)
        {
            IQueryable<Image> query = _db.Images.Where(x => x.UserId == img.UserId && x.RecordStatus != 99);
            if (img.IsAll != true)
            {
                query = query.Where(x => x.IsUpload == img.IsUpload);
            }
            var images = await query.ToListAsync();
            return new Result<List<Image>> { Success = true, Data = images };
        }

        public async Task<Result<string>> UploadImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return new Result<string> { Success = false, Message = "No file uploaded." };

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var pathSave = _config["FolderSave:Upload"];

            byte[] imageBytes;
            using (var ms = new MemoryStream())
            {
                await file.CopyToAsync(ms);
                imageBytes = ms.ToArray();
            }

            var resultSave = await _extensionService.SaveFile(fileName, imageBytes, pathSave);

            if (resultSave.Success)
            {
                return new Result<string> { Success = true, Data = resultSave.Data };
            }
            else
            {
                return new Result<string> { Success = false, Message = resultSave.Message ?? "Failed to save image." };
            }
        }
    }
}