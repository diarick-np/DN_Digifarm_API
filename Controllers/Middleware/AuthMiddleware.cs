using DN_Digifarm_API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace DN_Digifarm_API.Controllers.Middleware
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IAuthService userService)
        {
            if (context.Request.Method == "OPTIONS")
            {
                await _next(context);
                return;
            }

            var endpoint = context.GetEndpoint();

            var authorizeAttribute = endpoint?.Metadata.GetMetadata<IAuthorizeData>();

            if (authorizeAttribute != null)
            {

                var token = context.Request.Headers["Authorization"];

                var result = await userService.isTokenExisted(token);

                if (result.Data == false)
                {
                    context.Response.StatusCode = 401;
                    return;
                }

                Console.WriteLine("Clear.");
            }

            await _next(context);
        }
    }
}
