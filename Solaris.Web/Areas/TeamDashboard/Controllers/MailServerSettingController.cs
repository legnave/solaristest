using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.DAL;
using Solaris.Web.Helpers;
using Solaris.Modal.Models;
using Solaris.Web.Extension;
using Solaris.Common;
using Autofac;
using Solaris.BLL.TeamDashboard;

namespace Solaris.Web.Areas.TeamDashboard.Controllers
{
    public class MailServerSettingController : Controller
    {
        // GET: TeamDashboard/MailServerSetting
        private int ModuleID = 18;
        [SessionAuthorize]
        public ActionResult Add(string viewtype="")
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                if ((viewtype != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString())) || (viewtype == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString())))
                {
                    var model = mailServerDetails.Get();
                    if (model == null)
                    {
                        model = new MailServerDetailsGet_Result();
                    }
                    ViewBag.ViewType = viewtype;
                    return View(model);
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                    return RedirectToAction("Index", "Home", new { area = "" });
                }
            }
        }

        [HttpPost]
        [SessionAuthorize]
        public ActionResult Add(MailServerDetailsGet_Result data)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                if (ModelState.IsValid)
                {
                    var result = mailServerDetails.insert(data, UserSession.userDetails.ID);
                    if (result == -1)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        return RedirectToAction("Add");
                    }
                }
            }
            return View(data);
        }
    }
}