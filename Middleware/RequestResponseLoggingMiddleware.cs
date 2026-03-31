using System.Text;

namespace Admin_Api.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        public RequestResponseLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            if (context.Request.Method == "OPTIONS")
            {
                await _next(context);
                return;
            }

            var startTime = DateTime.UtcNow;

            context.Request.EnableBuffering();

            string requestBody = "";
            if (context.Request.ContentLength > 0)
            {
                using var reader = new StreamReader(
                    context.Request.Body,
                    Encoding.UTF8,
                    leaveOpen: true
                );

                requestBody = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;
            }

            if (context.Request.Path.ToString().Contains("login", StringComparison.OrdinalIgnoreCase) ||
                context.Request.Path.ToString().Contains("refresh", StringComparison.OrdinalIgnoreCase))
            {
                requestBody = "[HIDDEN]";
            }

            var originalBodyStream = context.Response.Body;
            var authHeader = context.Request.Headers["Authorization"].ToString();

            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            var duration = DateTime.UtcNow - startTime;

            responseBody.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(responseBody).ReadToEndAsync();

            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);

            if (!string.IsNullOrEmpty(responseText) && responseText.Length > 1000)
            {
                responseText = responseText.Substring(0, 1000) + "...(truncated)";
            }
            _logger.LogInformation("Authorization: {Auth}", authHeader);
            _logger.LogInformation(@"
================ REQUEST ================
{Method} {Path}

RequestBody:
{RequestBody}

StatusCode: {StatusCode}

ResponseBody:
{ResponseBody}

Duration: {Duration} ms
========================================",
                context.Request.Method,
                context.Request.Path,
                string.IsNullOrEmpty(requestBody) ? "(empty)" : requestBody,
                context.Response.StatusCode,
                string.IsNullOrEmpty(responseText) ? "(empty)" : responseText,
                duration.TotalMilliseconds
            );
            _logger.LogInformation("        DONE LOGGING        ");
        }
    }
}