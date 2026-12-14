using System.Net;
using System.Text.Json;
using IncidenciasApi.Dominio.Exceptions;

namespace IncidenciasApi.Presentacion.Middlewares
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
                if (ex is DomainException)
                    _logger.LogInformation("Error de negocio: {Mensaje}", ex.Message);
                else
                    _logger.LogError(ex, "Excepción no controlada capturada en Middleware");

                if (context.Response.HasStarted) throw;
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var statusCode = HttpStatusCode.InternalServerError;
            var message = "Ocurrió un error interno en el servidor.";

            switch (exception)
            {
                case NotFoundException notFoundEx:
                    statusCode = HttpStatusCode.NotFound;
                    message = notFoundEx.Message;
                    break;
                case ValidationException valEx:
                    statusCode = HttpStatusCode.BadRequest;
                    message = valEx.Message;
                    break;
                case UnauthorizedDomainException unauthEx:
                    statusCode = HttpStatusCode.Unauthorized;
                    message = unauthEx.Message;
                    break;
                case DomainException domainEx:
                    statusCode = HttpStatusCode.BadRequest;
                    message = domainEx.Message;
                    break;
            }

            context.Response.StatusCode = (int)statusCode;

            var responsePayload = new
            {
                status = (int)statusCode,
                error = statusCode.ToString(),
                mensaje = message,
                timestamp = DateTime.UtcNow
            };

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return context.Response.WriteAsync(JsonSerializer.Serialize(responsePayload, options));
        }
    }
}
