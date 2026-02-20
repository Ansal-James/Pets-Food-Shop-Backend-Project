using PFS.Application.Execeptions;
using PFS.Application.Responses;
using System.Net;
using System.Text.Json;

namespace PFS.API.Middlewares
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
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                context.Response.ContentType = "application/json";

                var statusCode = ex switch
                {
                    BadRequestException => HttpStatusCode.BadRequest,      // 400
                    NotFoundException => HttpStatusCode.NotFound,          // 404
                    UnAuthorizedException => HttpStatusCode.Unauthorized,  // 401
                    ForbiddenException => HttpStatusCode.Forbidden,        // 403
                    _ => HttpStatusCode.InternalServerError                // 500
                };

                context.Response.StatusCode = (int)statusCode;

                // Hide internal error details for 500
                var message = statusCode == HttpStatusCode.InternalServerError
                    ? "Something went wrong. Please try again later."
                    : ex.Message;

                var response = ApiResponse<string>.FailureResponse(
                    message,
                    context.Response.StatusCode
                );

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(response)
                );
            }
        }
    }
}
