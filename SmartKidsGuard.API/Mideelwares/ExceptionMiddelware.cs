using SmartKidsGuard.API.Error;
using System.Net;
using System.Text.Json;

namespace SmartKidsGuard.API.Mideelwares
{
    public class ExceptionMiddelware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddelware> _logger;
        private readonly IWebHostEnvironment _env;

        public ExceptionMiddelware(RequestDelegate next, ILogger<ExceptionMiddelware> logger, IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                if (httpContext.Request.Path.StartsWithSegments("/swagger"))
                {
                    throw;
                }

                _logger.LogError(ex, ex.Message);

                httpContext.Response.ContentType = "application/json";

                int statusCode = ex switch
                {
                    KeyNotFoundException => (int)HttpStatusCode.NotFound,
                    UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
                    _ => (int)HttpStatusCode.InternalServerError
                };

                httpContext.Response.StatusCode = statusCode;

                ApiExceprtionErrorRespons response;

                if (_env.IsDevelopment())
                {
                    response = new ApiExceprtionErrorRespons(
                        statusCode,
                        ex.Message,
                        ex.StackTrace
                    );
                }
                else
                {
                    response = new ApiExceprtionErrorRespons(
                        statusCode,
                        ex.Message
                    );
                }

                var json = JsonSerializer.Serialize(response);

                await httpContext.Response.WriteAsync(json);
            }
        }
    }
}