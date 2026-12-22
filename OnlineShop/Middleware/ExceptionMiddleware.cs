using Application.Interfaces;
using System.Net;
using System.Security.Claims;
using System.Text.Json;

namespace OnlineShop.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ITelegramAlertService alert)
        {
            try
            {
                await _next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                // Mijoz so'rovni o'zi bekor qildi, xato emas
                context.Response.StatusCode = 499;
            }
            catch (Exception ex)
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

                _logger.LogError(ex, "Ushlanmagan xato: {Method} {Path}",
                    context.Request.Method, context.Request.Path);

                // Telegram'ga yuborish so'rovni kutdirmasligi uchun fonda
                _ = Task.Run(() => alert.SendErrorAsync(
                    ex, context.Request.Method, context.Request.Path, userId));

                if (context.Response.HasStarted)
                    throw;

                context.Response.Clear();
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var body = JsonSerializer.Serialize(new
                {
                    message = "Serverda xatolik yuz berdi",
                    statusCode = 500,
                    traceId = context.TraceIdentifier
                });
                await context.Response.WriteAsync(body);
            }
        }
    }
}
