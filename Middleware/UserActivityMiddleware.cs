using Microsoft.AspNetCore.Identity;
using OnlineComputerPartShop.Models;

namespace OnlineComputerPartShop.Middleware
{
    public class UserActivityMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<UserActivityMiddleware> _logger;

        public UserActivityMiddleware(RequestDelegate next, ILogger<UserActivityMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, UserManager<ApplicationUser> userManager)
        {
            try
            {
                if (context.User.Identity?.IsAuthenticated == true)
                {
                    var user = await userManager.GetUserAsync(context.User);
                    if (user != null)
                    {
                        user.LastActive = DateTime.UtcNow;
                        await userManager.UpdateAsync(user);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error but don't throw - we don't want to break the request
                _logger.LogWarning(ex, "Error updating user activity");
            }

            await _next(context);
        }
    }
}