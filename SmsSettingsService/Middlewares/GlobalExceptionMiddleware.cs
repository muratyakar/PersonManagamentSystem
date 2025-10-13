using System.Net;
using System.Text.Json;

namespace SmsSettingsService.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var error = new
                {
                    status = context.Response.StatusCode,
                    message = ex.Message,
                    stackTrace = ex.StackTrace
                };

                var errorJson = JsonSerializer.Serialize(error);
                await context.Response.WriteAsync(errorJson);
            }
        }
    }
}
