using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace ProjectA.api.Filters
{
    public class ResponseTimeFilter : IAsyncActionFilter
    {

        private readonly ILogger<ResponseTimeFilter> _logger;

        public ResponseTimeFilter(ILogger<ResponseTimeFilter> logger)
        {
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var watch = Stopwatch.StartNew();

            var path = context.HttpContext.Request.Path;
            var method = context.HttpContext.Request.Method;

            _logger.LogInformation($"[ResponseTimeFilter] {path} | {method}");

            await next();

            watch.Stop();

            _logger.LogInformation($"[ResponseTimeFilter] {watch.ElapsedMilliseconds}ms");
        }
    }
}
