using PFS.Application.Execeptions;
using System.Security.Claims;

namespace PFS.API.Helpers
{
    public class ClaimsHelper
    {
        public static Guid GetUserId(ClaimsPrincipal user)
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (string.IsNullOrEmpty(userId))
                throw new UnAuthorizedException("User ID claim is missing");

            return Guid.Parse(userId);
        }
        public static string GetUserRole(ClaimsPrincipal user)
        {
            var role = user.FindFirstValue(ClaimTypes.Role);
            
            if (string.IsNullOrEmpty(role))
                throw new UnAuthorizedException("User Role claim is missing");
            return role;
        }
    }
}
