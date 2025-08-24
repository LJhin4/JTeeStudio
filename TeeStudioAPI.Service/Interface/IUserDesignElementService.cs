using TeeStudioAPI.Database.DTOs;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Database.Object;

namespace TeeStudioAPI.Service.Interface
{
    public interface IUserDesignElementService
    {
        Task<Result<UserDesignElement?>> GetUserDesignElementByIdAsync(long id);
        Task<Result<List<UserDesignElement>>> GetUserDesignElementsByDesignIdAsync(long userDesignId);
        Task<Result<UserDesignElement>> SaveUserDesignElementAsync(UserDesignElementDto dto);
        Task<Result<bool>> DeleteUserDesignElementAsync(long id);
    }
}