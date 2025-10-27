using Microsoft.AspNetCore.Mvc.Filters;

namespace MVCLearning.Filters
{
    public class AddAppHeaderFilter : ResultFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext context)
        {
            context.HttpContext.Response.Headers.Add("X-App-Name", "MVCLearningApp");
        }
    }
}
