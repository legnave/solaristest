using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.Modal.Models;
using Solaris.DAL;
using Solaris.BLL;
using Solaris.Web.Helpers;
using Solaris.Web.Extension;
using Solaris.Common;
using Autofac;
using Solaris.BLL.Admin;

namespace Solaris.Web.Areas.Administration.Controllers
{
    public class AssignedTaskController : Controller
    {
        private int ModuleID = 15;
        // GET: Administration/AssignedTask
        [SessionAuthorize]
        public ActionResult Add(Guid LocalAuthorityCareID, string viewType)
        {
            if ((viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(),LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(),LocalAuthorityCareID))
            {
                using(var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var staffDetailsBLL = scope.Resolve<IStaffDetailsBLL>();
                    var commandCenterReportsBLL = scope.Resolve<ICommandCenterReportsBLL>();
                    var model = new CommandCenterReportsViewModel();
                    model.lstReportDetails = commandCenterReportsBLL.Get(UserSession.userDetails.ID, LocalAuthorityCareID);
                    model.lstStaffDetails = new SelectList(staffDetailsBLL.Get(UserSession.userDetails.ID, null), "ID", "FullName");
                    model.viewType = viewType;
                    return View(model);
                }
                
            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        
        [HttpPost]
        [SessionAuthorize]
        public ActionResult Add(CommandCenterReportsViewModel model)
        {
            bool status = false;
            string message = "";
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var commandCenterReportsBLL = scope.Resolve<ICommandCenterReportsBLL>();
                    model.LocalAuthorityCareID = UserSession.Current.NewID;
                    var result = commandCenterReportsBLL.AddUpdate(model, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        status = true;
                        //return RedirectToAction("Add", "AssignedTask", new { area = "Administration", LocalAuthorityCareID = model.LocalAuthorityCareID });
                    }
                }
                
            }
            catch (Exception ex)
            {
                status = false;
                message = ex.Message;
            }
            return Json(new { status = status, message = message }, JsonRequestBehavior.AllowGet);
            //return View(model);
        }

        [SessionAuthorize]
        public JsonResult GetAssignedTaskDetails(int ReportType, Guid LocalCareAuthorityID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var commandCenterReportsBLL = scope.Resolve<ICommandCenterReportsBLL>();
                var data = commandCenterReportsBLL.Get(UserSession.userDetails.ID, LocalCareAuthorityID, ReportType).FirstOrDefault();
                if (data == null)
                {
                    data = new CommandCenterReportDetailsGet_Result();
                }
                return Json(new { data = data, ReportDueDate = data.ReportDueDate.HasValue ? data.ReportDueDate.Value.ToString("d") : null }, JsonRequestBehavior.AllowGet);
            }
            
        }

       
        [HttpPost]
        [SessionAuthorize]
        public JsonResult AssignTask(CommandCenterDataModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var commandCenterReportsBLL = scope.Resolve<ICommandCenterReportsBLL>();
                var result = commandCenterReportsBLL.AddUpdate(model.LocalAuthorityCareID, model.StaffID, model.ReportType, model.ReportDueDate);
                if (result > 0)
                {
                    return Json(new { status = true }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { status = false }, JsonRequestBehavior.AllowGet);
            }
                
        }
    }
}