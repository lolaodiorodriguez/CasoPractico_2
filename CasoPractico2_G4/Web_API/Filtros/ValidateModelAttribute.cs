
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Web_API.Filters
{
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(HttpActionContext ctx)
        {
            if (!ctx.ModelState.IsValid)
                ctx.Response = ctx.Request.CreateErrorResponse(HttpStatusCode.BadRequest, ctx.ModelState);
        }
    }
}
