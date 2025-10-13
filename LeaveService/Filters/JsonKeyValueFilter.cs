using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LeaveService.Filters
{
    public class JsonKeyValueFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
          
            var method = context.HttpContext.Request.Method;

            if ((method == "POST" || method == "PUT" || method == "PATCH") &&
                !(context.HttpContext.Request.ContentType?.Contains("application/json") ?? false))
            {
                context.Result = new BadRequestObjectResult("İçerik tipi application/json olmalıdır.");
            }
        }

    }
}
