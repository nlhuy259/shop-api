using Admin_Api.Dtos;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;

namespace Admin_Api.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
                _logger.LogError(ex, "An unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            var response = new ApiResponse();

            switch (exception)
            {
                case ValidationException validationEx: //Bad Request 400
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response = ApiResponse.ErrorResponse(validationEx.Message, 400);
                    break;

                case KeyNotFoundException keyNotFoundEx: //Not Found 404
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    response = ApiResponse.ErrorResponse(keyNotFoundEx.Message, 404);
                    break;

                case UnauthorizedAccessException unauthorizedEx: //UnAuthorized 401
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response = ApiResponse.ErrorResponse(unauthorizedEx.Message, 401);
                    break;

                default: //Server Error 500
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    response = ApiResponse.ErrorResponse("An internal server error occurred", 500);
                    break;
            }

            return context.Response.WriteAsJsonAsync(response);
        }
    }
}
