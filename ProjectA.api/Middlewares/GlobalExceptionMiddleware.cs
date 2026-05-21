using System.Text.Json;

namespace ProjectA.api.Middlewares
{
    public class GlobalExceptionMiddleware : IMiddleware
    {

        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(ILogger<GlobalExceptionMiddleware> logger)
        {
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception err)
            {
                _logger.LogError("[GlobalExceptionMiddleware] Internal Server Error");

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = 500;

                var response = new
                {
                    responseStatus = context.Response.StatusCode,
                    responesMessage = "[GlobalExceptionMiddleware]  Internal Server Error",
                    responseDetail = err.Message,
                    forDev = err.ToString(),
                };  

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(response,new JsonSerializerOptions() { WriteIndented = true}));
            }   
        }
    }
}
