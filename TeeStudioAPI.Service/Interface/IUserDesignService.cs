using Microsoft.AspNetCore.Http;
using TeeStudioAPI.Database.DTOs;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Database.Object;

namespace TeeStudioAPI.Service.Interface
{
    public interface IUserDesignService
    {
        Task<Result<UserDesign?>> GetUserDesignByIdAsync(long id);
        Task<Result<List<UserDesign>>> GetUserDesignsByUserIdAsync(long userId);
        Task<Result<UserDesign>> SaveUserDesignAsync(UserDesignDto dto, HttpRequest Request);
        Task<Result<bool>> DeleteUserDesignAsync(long id, int userId);
    }
}