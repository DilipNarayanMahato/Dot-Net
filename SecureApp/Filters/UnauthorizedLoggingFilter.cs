using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace SecureApp.Filters
{
    public class UnauthorizedLoggingFilter : IAsyncAuthorizationFilter
    {
        private readonly ILogger<UnauthorizedLoggingFilter> _logger;

        public UnauthorizedLoggingFilter(ILogger<UnauthorizedLoggingFilter> logger)
        {
            _logger = logger;
        }

        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            if (!user.Identity?.IsAuthenticated ?? true)
            {
                _logger.LogWarning("Unauthorized access attempt to {Path} from {IP}",
                    context.HttpContext.Request.Path,
                    context.HttpContext.Connection.RemoteIpAddress);
            }
            return Task.CompletedTask;
        }
    }
}
