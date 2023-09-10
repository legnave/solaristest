using Solaris.Web.Extension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.Modal.Models;
using Solaris.BLL;
using Solaris.DAL;
using Solaris.Web.Helpers;
using Solaris.Common;
using Autofac;

namespace Solaris.Web.Areas.Administration.Controllers
{
    public class LocalAthoritiesController : Controller
    {
        private int ModuleID = 24;
        // GET: Administration/LocalAthorities
        [SessionAuthorize]
        public ActionResult List()
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityBll = scope.Resolve<ILocalAuthorityBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString()))
                {
                    var model = new LocalAuthorityViewModel();
                    model.lstLocalAuthorities = localAuthorityBll.Get(null, null, null, UserID: UserSession.userDetails.ID);
                    return View(model);
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                    return RedirectToAction("Index", "Home", new { area = "" });
                }
            }
        }

        [SessionAuthorize]
        public ActionResult Add(int? ID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityBll = scope.Resolve<ILocalAuthorityBLL>();
                if ((ID > 0 && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString())) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString())) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString()))
                {
                    var model = new LocalAuthorityViewModel();
                    if (ID.HasValue && ID > 0)
                    {
                        model.localAuthorities = localAuthorityBll.Get(ID, null, null, UserID: UserSession.userDetails.ID).FirstOrDefault();
                        model.ViewType = viewType;

                    }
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
        public ActionResult Add(LocalAuthorityViewModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityBll = scope.Resolve<ILocalAuthorityBLL>();
                try
                {
                    var result = localAuthorityBll.AddUpdate(model.localAuthorities, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        return RedirectToAction("List");
                    }
                }
                catch (Exception ex)
                {

                }
                return RedirectToAction("Add", new { ID = model.localAuthorities.ID });
            }
        }


        [HttpPost]
        [SessionAuthorize]
        public JsonResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityBll = scope.Resolve<ILocalAuthorityBLL>();
                bool status = false;
                int result = 0;
                try
                {
                    result = localAuthorityBll.Delete(ID, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        status = true;
                    }

                }
                catch (Exception ex)
                {

                }
                return Json(new { result = result, status = status }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}