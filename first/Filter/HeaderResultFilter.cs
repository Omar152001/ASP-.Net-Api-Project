using Microsoft.AspNetCore.Mvc.Filters;

namespace first.Filter
{
    public class HeaderResultFilter : IResultFilter
    {
        public void OnResultExecuted(ResultExecutedContext context)
        {
        }

        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (!context.HttpContext.Response.HasStarted)
            {
                context.HttpContext.Response.Headers.Add("Custom-Key", "Omar");
            }
        }
    }
}
