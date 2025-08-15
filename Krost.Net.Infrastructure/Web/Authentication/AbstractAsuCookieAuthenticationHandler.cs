using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace Krost.Net.Infrastructure.Web.Authentication
{
    public abstract class AbstractAsuCookieAuthenticationHandler(
        IOptionsMonitor<AsuCookieAuthenticationOptions> options, 
        ILoggerFactory logger, 
        UrlEncoder encoder)
        : AuthenticationHandler<AsuCookieAuthenticationOptions>(options, logger, encoder)
    {
        protected abstract Task<IEnumerable<Claim>> GetUserClaimsAsync(int userId);

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            try
            {
                var userIdEncrypted = Request.Cookies["_ym_uid"];
                if (string.IsNullOrWhiteSpace(userIdEncrypted))
                {
                    return AuthenticateResult.Fail("Invalid token");
                }

                var userIdDecrypted = int.Parse(AsuCypher.Decrypt(userIdEncrypted));

                var userClaims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, userIdDecrypted.ToString(), ClaimValueTypes.Integer)
                };

                var emailCookie = Request.Cookies["_useremails"];
                if (!string.IsNullOrWhiteSpace(emailCookie))
                {
                    var inEmail = AsuCypher.Decrypt(emailCookie).Split(";").ElementAtOrDefault(0);

                    if (inEmail is not ("in" or null))
                    {
                        userClaims.Add(new Claim(ClaimTypes.Email, inEmail));
                    }
                }

                userClaims.AddRange(await GetUserClaimsAsync(userIdDecrypted));

                var identity = new ClaimsIdentity(userClaims, "krost");
                var principal = new ClaimsPrincipal(identity);
                var ticket = new AuthenticationTicket(principal, Scheme.Name);

                return AuthenticateResult.Success(ticket);
            }
            catch (Exception ex)
            {
                return AuthenticateResult.Fail(ex);
            }
        }
    }
}
