using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace PersonService.Filters
{
    public class JsonKeyValueFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // İstek gelmeden önce yapılacak işlemler(şimdilik boş)
        }
        public void OnActionExecuted(ActionExecutedContext context)
        {
             if (context.Result is ObjectResult result)
             {
                var formattedResponse = new
                {
                    status = result.StatusCode ?? (int)HttpStatusCode.OK,
                    succes = result.StatusCode >= 200 && result.StatusCode < 300,
                    data = result.Value
                };

                context.Result = new JsonResult(formattedResponse)
                {
                    StatusCode = result.StatusCode
                };
             }   
        }
    }
}
