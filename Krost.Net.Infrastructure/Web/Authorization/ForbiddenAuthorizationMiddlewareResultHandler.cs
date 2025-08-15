using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;

namespace Krost.Net.Infrastructure.Web.Authorization
{
    public class ForbiddenAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
    {
        private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

        public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
        {
            if (authorizeResult.Forbidden && authorizeResult.AuthorizationFailure!.FailureReasons.Any())
            {
                var reasons = authorizeResult.AuthorizationFailure.FailureReasons.Select(r => r.Message);

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Недостаточно прав",
                    details = reasons
                });
            }
            else
            {
                await _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
            }
        }

    }
}
