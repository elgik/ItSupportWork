using Krost.Net.Infrastructure.Web.Extensions;
using Requests.Shared;
using System.Security.Claims;

namespace Requests.ItSupport.Api
{
    public class CurrentUserRepository(IHttpContextAccessor httpContextAccessor) : ICurrentUserRepository
    {
        public string? GetEmail()
            => httpContextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.Email);

        public int GetId()
        {
            return httpContextAccessor?.HttpContext?.User.GetId()
                ?? throw new InvalidOperationException("Отсутствует текущий юзер");
        }
    }
}
