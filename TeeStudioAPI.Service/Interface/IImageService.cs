using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Threading.Tasks;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Database.Object;

namespace TeeStudioAPI.Service.Interface
{
    public interface IImageService
    {
        Task<Result<Image>> SaveImageAsync(Image image);
        Task<Result<Image?>> GetImageByIdAsync(long id);
        Task<Result<bool>> DeleteImageAsync(long id, int userId);
        Task<Result<List<Image>>> GetImagesByUserAsync(ImageSearch img);
        Task<Result<string>> UploadImageAsync(IFormFile file);
    }
}