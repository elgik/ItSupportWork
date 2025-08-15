using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Krost.Net.Infrastructure.Web.Authorization
{
    public class LocalNetworkRequirementHandler(
        IHttpContextAccessor httpContextAccesser,
        IConfiguration configuration)
        : AuthorizationHandler<LocalNetworkRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, LocalNetworkRequirement requirement)
        {
            if (httpContextAccesser?.HttpContext?.Connection.RemoteIpAddress?.GetAddressBytes()[0] == 172
                || context.User.HasClaim("KrostOption", "FilesRemoteDownload")
                || configuration.GetValue("RemoteFilesDownloadingAllowed", false))
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail(new AuthorizationFailureReason(this, "Отсутствуют права на получение файла из внешней сети"));
            }

            return Task.CompletedTask;
        }
    }
}
