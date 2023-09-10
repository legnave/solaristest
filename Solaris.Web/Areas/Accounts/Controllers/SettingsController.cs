using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Autofac;
using Solaris.BLL;
using Solaris.BLL.Account;
using Solaris.Common;
using Solaris.DAL;
using Solaris.Modal.Models;
using Solaris.Web.Extension;
using Solaris.Web.Helpers;

namespace Solaris.Web.Areas.Accounts.Controllers
{
    public class SettingsController : Controller
    {
        // GET: Accounts/Settings
        private int moduleId = 20;

        [SessionAuthorize]
        public ActionResult Manage()
        {
            if (CommonExtensions.AuthenticateUserPermission(moduleId, enumPermissionType.Edit.ToString()))
            {
                var model = new SettingDetailsModel();
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    model.lstSettingDetails = lstSettingDetails.Get();
                }
                string val = "";
                if (model.lstSettingDetails != null && model.lstSettingDetails.Where(c => c.KeyName == enumSettingKeys.IsMonthlyReport.ToString()).Count() > 0)
                {
                    val = model.lstSettingDetails.Where(c => c.KeyName == enumSettingKeys.IsMonthlyReport.ToString()).FirstOrDefault().Value;
                    if (!string.IsNullOrEmpty(val))
                        model.IsMonthlyReport = Convert.ToBoolean(val);
                }
                return View(model);
            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

       
        [HttpPost]
        [SessionAuthorize]
        public ActionResult Save(SettingDetailsModel model)
        {
            int result = 0;
            foreach (var data in model.lstSettingDetails)
            {
                if (data.KeyName == enumSettingKeys.ClientName.ToString())
                    Session["ClientName"] = data.Value;
                else if (data.KeyName == enumSettingKeys.Logo.ToString())
                {
                    Session["ClientLogo"] = string.IsNullOrEmpty(data.Value) ? "logo.png" : data.Value; ;
                }
                else if (data.KeyName == enumSettingKeys.IsMonthlyReport.ToString())
                {
                    data.Value = Convert.ToString(model.IsMonthlyReport);
                }
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    result = lstSettingDetails.Update(data, UserSession.userDetails.ID);
                }
            }
            if (result == -1)
            {
                TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                return RedirectToAction("Manage", "Settings", new { area = "Accounts" });
            }
            return View("Manage", model);
        }
    }
}