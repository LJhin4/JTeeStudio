using System.Threading.Tasks;
using TeeStudioAPI.Database.Object;
using TeeStudioAPI.Database.Models;

namespace TeeStudioAPI.Service.Interface;

public interface IAuthService
{
    Task<Result<string>> GoogleLoginAsync(string idToken, ClientTypeEnum clientType);
}