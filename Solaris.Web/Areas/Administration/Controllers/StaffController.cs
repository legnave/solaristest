using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Autofac;
using Solaris.BLL.Account;
using Solaris.BLL.Admin;
using Solaris.Common;
using Solaris.DAL;
using Solaris.Modal.Models;
using Solaris.Web.Extension;
using Solaris.Web.Helpers;

namespace Solaris.Web.Areas.Administration.Controllers
{
    public class StaffController : Controller
    {
        // GET: Administration/Staff
        private int ModuleID = 17;
        [SessionAuthorize]
        public ActionResult List()
        {
            if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString()))
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var staffDetails = scope.Resolve<IStaffDetailsBLL>();
                    var model =  staffDetails.Get(UserSession.userDetails.ID, null);

                    return View(model);
                }                    
               
            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        [SessionAuthorize]
        public ActionResult Add(Guid? ID, string viewType)
        {
            if ((ID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString())) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString())) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString()))
            {
                var model = new StaffDetailsModel();
                if (ID.HasValue)
                {
                    using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                    {
                        var staffDetails = scope.Resolve<IStaffDetailsBLL>();
                        model.staffDetails = staffDetails.Get(UserSession.userDetails.ID, null, ID).FirstOrDefault();
                    }
                       
                }
                model.viewType = viewType;
                return View(model);
            }
            else {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

       
        [HttpPost]
        [SessionAuthorize]
        public ActionResult Add(StaffDetailsModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var staffDetails = scope.Resolve<IStaffDetailsBLL>();
                var result = staffDetails.AddUpdate(model.staffDetails, UserSession.userDetails.ID);

                if (result > 0)
                {
                    TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                    return RedirectToAction("List", "Staff", new { area = "Administration" });
                }
            }               
            
            return View();
        }

        [SessionAuthorize]
        public ActionResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var staffDetails = scope.Resolve<IStaffDetailsBLL>();

                var result = staffDetails.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
                }
                return Content(result.ToString());
            }
               
            
        }
    }
}