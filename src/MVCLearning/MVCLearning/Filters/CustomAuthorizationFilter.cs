using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MVCLearning.Filters
{
    public class CustomAuthorizationFilter : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            //Example to ensure role
            context.HttpContext.Request.Headers["X-UserRole"] = "Admin";

            // Example: Check some fake "IsAdmin" flag from request header or session
            var isAdmin = context.HttpContext.Request.Headers["X-UserRole"] == "Admin";

            if (!isAdmin)
            {
                context.Result = new ContentResult
                {
                    Content = "Access Denied: Admin role required to perform this action.",
                    StatusCode = 403
                };
            }
        }
    }
}
