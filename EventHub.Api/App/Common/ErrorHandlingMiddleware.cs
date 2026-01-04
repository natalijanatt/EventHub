using System.Text.Json;

namespace EventHub.Api.App.Common;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorHandlingMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex)
        {
            context.Response.StatusCode = ex.StatusCode;
            context.Response.ContentType = "application/json";

            var payload = JsonSerializer.Serialize(new
            {
                success = false,
                error = new { code = ex.Code, message = ex.Message }
            });

            await context.Response.WriteAsync(payload);
        }
    }
}
