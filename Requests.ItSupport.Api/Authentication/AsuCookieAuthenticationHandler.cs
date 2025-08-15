using Krost.Net.Infrastructure.Web.Authentication;
using Microsoft.Extensions.Options;
using Requests.Shared;
using Requests.Shared.AccessOptions;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace Requests.ItSupport.Api.Authentication
{
    public class AsuCookieAuthenticationHandler(
        IOptionsMonitor<AsuCookieAuthenticationOptions> options, 
        ILoggerFactory logger, 
        UrlEncoder encoder,
        IAccessOptionsRepository accessOptionsRepository)
        : AbstractAsuCookieAuthenticationHandler(options, logger, encoder)
    {
        protected override async Task<IEnumerable<Claim>> GetUserClaimsAsync(int userId)
        {
            var accessOptions = await accessOptionsRepository.GetAsync(
                userId,
                [KrostProgramsIds.HELP_DESK, KrostProgramsIds.DOCUMENT_MANAGEMENT]);

            return AccessOptionsToClaimsMapper.Map(accessOptions);
        }
    }
}
