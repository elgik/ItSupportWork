using System.Security.Claims;

namespace Krost.Net.Infrastructure.Web.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetId(this ClaimsPrincipal principal)
        {
            var claim = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(claim) || !int.TryParse(claim, out int id)) 
            {
                return default;
            }

            return id;
        }
    }
}
