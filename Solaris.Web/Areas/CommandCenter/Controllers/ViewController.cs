using Autofac;
using Solaris.BLL;
using Solaris.BLL.Account;
using Solaris.BLL.Admin;
using Solaris.Common;
using Solaris.Modal.Models;
using Solaris.Web.Extension;
using Solaris.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Solaris.Web.Areas.CommandCenter.Controllers
{
    public class ViewController : Controller
    {
        // GET: CommandCenter/View
        private int ModuleID = 25;
        [SessionAuthorize]
        public ActionResult Index(Guid? LocalAuthorityID)
        {
            if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString()))
            {
                if (LocalAuthorityID.HasValue)
                {
                    using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                    {
                        var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                        var staffDetails = scope.Resolve<IStaffDetailsBLL>();
                        var commandCenterReportsBLL = scope.Resolve<ICommandCenterReportsBLL>();
                        var localAuthorityBll = scope.Resolve<ILocalAuthorityBLL>();
                        var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                        var LocalAuthorities = localAuthorityBll.Get(null, LocalAuthorityID, null).FirstOrDefault();
                        var model = new Solaris.Modal.Models.CommandCenterDataModel();
                        model.lstLocalAuthorityCareList = localAuthorityCareListBll.Get(null, LocalAuthorities.ID, null).ToList();
                        model.lstReportData = commandCenterReportsBLL.BulkGet(UserSession.userDetails.ID, null); //ChiragRathod
                        model.lstStaff = new SelectList(staffDetails.Get(UserSession.userDetails.ID, null), "ID", "FullName");
                        var dueDays = lstSettingDetails.Get().FirstOrDefault().Value;
                        model.DueDays = string.IsNullOrEmpty(dueDays) ? 2 : Convert.ToInt32(dueDays);
                        return View(model);
                    }
                }
                return RedirectToAction("Index", "Home", new { area = "" });
            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }
    }
}