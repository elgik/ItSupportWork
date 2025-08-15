using Microsoft.AspNetCore.Authentication;

namespace Krost.Net.Infrastructure.Web.Authentication
{
    public class AsuCookieAuthenticationOptions : AuthenticationSchemeOptions
    {
        public const string SchemeName = "KrostCookie";
    }
}
