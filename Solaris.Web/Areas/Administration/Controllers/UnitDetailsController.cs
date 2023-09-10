using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.Modal.Models;
using Solaris.BLL.Admin;
using Solaris.Web.Extension;
using Solaris.BLL;
using Solaris.Web.Helpers;
using Solaris.DAL;
using Solaris.Web.Models;
using Solaris.Common;
using Autofac;

namespace Solaris.Web.Areas.Administration.Controllers
{
    public class UnitDetailsController : Controller
    {
        private int ModuleID = 21;

        // GET: Administration/UnitDetails
        [SessionAuthorize]
        public ActionResult List()
        {
            if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString()))
            {
                var model = new UnitDetailsDataModel();
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var unitDatails = scope.Resolve<IUnitDetailsBLL>();
                    model.lstUnitDetails = unitDatails.Get(UserSession.userDetails.ID);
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
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var unitDatails = scope.Resolve<IUnitDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                if ((ID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString())) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString())) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString()))
                {
                    var model = new UnitDetailsDataModel();
                    if (ID.HasValue)
                    {

                        model.unitDetails = unitDatails.Get(UserSession.userDetails.ID, NewID: ID).FirstOrDefault();

                    }
                    model.dailyLogDetails.LocalAuthorityCareList = new SelectList(localAuthorityCareListBll.Get(null, null, null), "ID", "Name");
                    model.viewType = viewType;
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
        public ActionResult Add(UnitDetailsDataModel model)
        {
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var unitDatails = scope.Resolve<IUnitDetailsBLL>();
                    var result = unitDatails.AddUpdate(model.unitDetails, UserSession.userDetails.ID);

                    if (result > 0)
                    {
                        if (TempData["ImageDetails"] != null)
                        {
                            var lstImageDetails = new List<UnitDetailsImagesGet_Result>();
                            lstImageDetails = (List<UnitDetailsImagesGet_Result>)TempData["ImageDetails"];
                            result = unitDatails.AddImages(result, lstImageDetails);
                        }
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        TempData["ImageDetails"] = null;
                        return RedirectToAction("List");
                    }
                }

            }
            catch (Exception ex)
            {

            }
            return RedirectToAction("Add", new { ID = model.unitDetails.ID });
        }


        [HttpPost]
        [SessionAuthorize]
        public JsonResult AddDailyLog(DailyLogAddModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                bool status = false;
                var html = "";
                try
                {
                    model.dailyLog.LogDate = DateTime.Now;
                    var result = dailyLogBLL.AddUpdate(model.dailyLog, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        status = true;
                    }
                }
                catch (Exception ex)
                {

                }
                return Json(new { status = status, html = html }, JsonRequestBehavior.AllowGet);
            }
        }

        [SessionAuthorize]
        public ActionResult ViewDetails()
        {
            var model = new List<UnitDetailsDataModel>();
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var unitDatailss = scope.Resolve<IUnitDetailsBLL>();
                var unitDetails = unitDatailss.Get(UserSession.userDetails.ID);
                foreach (var data in unitDetails)
                {
                    var udetails = new UnitDetailsDataModel();
                    udetails.unitDetails = data;
                    udetails.lstImageDetails = unitDatailss.ImageDetailsGet(data.ID);
                    model.Add(udetails);
                }
                return View(model);
            }


        }

        [SessionAuthorize]
        public ActionResult LocalAuthorityCareUnitDetails()
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                LocalAuthorityCareListModel model = new LocalAuthorityCareListModel();
                model.lstAuthorityData = localAuthorityCareListBll.Get(null, null, null);
                return View(model);
            }
        }

        [SessionAuthorize]
        public ActionResult DailyLogList()
        {
            if (CommonExtensions.AuthenticateUserPermission(22, enumPermissionType.View.ToString()))
            {
                var model = new UnitDetailsDataModel();
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var unitDatails = scope.Resolve<IUnitDetailsBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                    model.lstUnitDetails = unitDatails.Get(UserSession.userDetails.ID);
                    model.lstLocalAuthority = localAuthorityCareListBll.Get(null, null, true);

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
        public ActionResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var unitDatails = scope.Resolve<IUnitDetailsBLL>();
                var result = unitDatails.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
                }
                return Content(result.ToString());
            }

        }
    }
}