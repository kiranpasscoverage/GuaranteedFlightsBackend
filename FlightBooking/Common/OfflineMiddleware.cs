using System.Net.NetworkInformation;

namespace FlightBooking.Common
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class OfflineMiddleware : IMiddleware
    {
        /// <summary>
        /// Disable access to .NET Core Swagger APIs if the server is offline.
        /// </summary>
        /// <param name="context"></param>
        /// <param name="next"></param>
        /// <returns></returns>
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            Ping ping = new();
            int timeout = 120;

            Uri uri = new("https://www.google.com");

            try
            {
                PingReply reply = ping.Send(uri.Host, timeout);

                if (reply.Status != IPStatus.Success)
                {
                    context.Response.StatusCode = 503;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync("The server is currently offline, unable to access the third-party APIs (e.g. Amadeus). Please try again later.");

                    return;
                }

                // Call the next delegate/middleware in the pipeline.
                await next(context);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 503;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync("The server is currently offline, unable to access the third-party APIs (e.g. Amadeus). Please try again later.");

                return;
            }
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class OfflineMiddlewareExtensions
    {
        public static IApplicationBuilder UseOfflineMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<OfflineMiddleware>();
        }
    }
}
