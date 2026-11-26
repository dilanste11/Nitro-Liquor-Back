using System.Net;
using System.Text.Json;

namespace NitroLiquor.API.Middlewares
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

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Permite que la petición continúe su camino
                await _next(context);
            }
            catch (Exception ex)
            {
                // Si algo explota en cualquier parte de la API, lo atrapamos aquí
                _logger.LogError(ex, "Ha ocurrido un error no controlado.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            // Estructura estándar para el JSON de error
            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "Error interno del servidor. Por favor, contacte al administrador.",
                Detailed = exception.Message // En producción, esto se suele ocultar
            };

            var jsonResponse = JsonSerializer.Serialize(response);
            return context.Response.WriteAsync(jsonResponse);
        }
    }
}