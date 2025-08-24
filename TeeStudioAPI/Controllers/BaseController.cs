using Microsoft.AspNetCore.Mvc;

namespace TeeStudioAPI.Controllers
{
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected int? CurrentUserId
        {
            get
            {
                var userIdStr = HttpContext.Items["UserId"] as string;
                if (int.TryParse(userIdStr, out int userId))
                    return userId;
                return null;
            }
        }

        protected string? CurrentUserEmail
        {
            get
            {
                return HttpContext.Items["UserEmail"] as string;
            }
        }
    }
}