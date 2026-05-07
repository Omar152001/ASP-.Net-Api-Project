using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace first.Filter
{
    public class HandleExceptionFilterAttribute : Attribute, IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            ContentResult result = new ContentResult();
            result.Content = $"An error occurred: {context.ActionDescriptor.DisplayName},{context.Exception.Message} , this is the filter error handler";
            context.Result = result;
            context.ExceptionHandled = true;
        }
    }
}
