using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace MVCLearning.Filters
{
    public class LogActionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            Debug.WriteLine($"[Before Action]: {context.ActionDescriptor.DisplayName}");
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            Debug.WriteLine($"[After Action]: {context.ActionDescriptor.DisplayName}");
        }
    }
}
