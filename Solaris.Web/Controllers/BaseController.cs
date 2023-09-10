using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Solaris.Web.Controllers
{
    [Authorize]
    public class BaseController : Controller
    {
        // GET: Base
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext == null || filterContext.HttpContext == null)
                return;
             HttpRequestBase request = filterContext.HttpContext.Request;
            if (request == null)
                return;
        }
    }
}