using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Api.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception has occurred.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // استفاده از switch expression برای تعیین کد وضعیت (Status Code)
            var statusCode = exception switch
            {
                InvalidOperationException => StatusCodes.Status400BadRequest,
                DbUpdateConcurrencyException => StatusCodes.Status409Conflict,
                DbUpdateException => StatusCodes.Status400BadRequest,
                KeyNotFoundException => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status500InternalServerError
            };

            var message = exception switch
            {
                DbUpdateConcurrencyException => "تعارض در ویرایش داده رخ داده است. لطفا مجددا تلاش کنید.",
                DbUpdateException => "خطایی در ذخیره‌سازی داده‌ها در دیتابیس رخ داد.",
                _ => exception.Message
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var response = JsonSerializer.Serialize(new
            {
                error = message,
                status = statusCode,
                timestamp = DateTime.UtcNow
            });

            return context.Response.WriteAsync(response);
        }
    }
}