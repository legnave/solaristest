using Autofac;
using Solaris.BLL;
using Solaris.Common;
using Solaris.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Solaris.Web.Extension
{
    [Authorize]
    public class SessionAuthorizeAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                var culture = CultureInfo.CreateSpecificCulture("en-GB");
                Thread.CurrentThread.CurrentCulture = culture;
                Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-GB");
                //System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("en-GB");
                //System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo("en-GB");
                if (UserSession.Current != null && UserSession.Current.LocalAuthorityCareID > 0)
                {
                    var data = localAuthorityCareListBll.Get(UserSession.Current.LocalAuthorityCareID, null, null);
                    if (data != null && data.Any(c => c.IsEndedPlacement))
                    {
                        UserSession.Current.IsEndedPlacement = true;
                    }
                }
                return httpContext.Session["UserID"] != null;
            }
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {


            filterContext.Result = new RedirectToRouteResult(
                                  new RouteValueDictionary
                                  {
                                   { "action", "Login" },
                                   { "controller", "Account" },
                                   { "area",""}

                                  });
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {

            if (AuthorizeCore(filterContext.HttpContext))
            {
                if (HttpContext.Current.Request.Url.AbsoluteUri.Contains("/redirectUrl") && !string.IsNullOrEmpty(HttpContext.Current.Request.QueryString.GetValues("redirectUrl").FirstOrDefault()))
                {
                    filterContext.Result = new RedirectResult(HttpContext.Current.Request.QueryString.GetValues("redirectUrl").FirstOrDefault());
                }
            }
            else
            {
                if (HttpContext.Current.Request.Url.AbsoluteUri.Contains("/Login"))
                {
                    filterContext.Result = new RedirectToRouteResult(
                                     new RouteValueDictionary
                                     {
                                   { "action", "Login" },
                                   { "controller", "Account" },
                                   { "area",""}


                                     });
                }
                else
                {
                    filterContext.Result = new RedirectToRouteResult(
                                     new RouteValueDictionary
                                     {
                                   { "action", "Login" },
                                   { "controller", "Account" },
                                   { "area",""}, { "redirectUrl",HttpContext.Current.Request.Url}


                                     });
                }
            }
        }


    }
}