using Autofac;
using Solaris.BLL;
using Solaris.BLL.Account;
using Solaris.BLL.Admin;
using Solaris.Common;
using Solaris.DAL;
using Solaris.Modal.Models;
using Solaris.Web.Extension;
using Solaris.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Solaris.Web.Areas.Administration.Controllers
{
    public class AdminController : Controller
    {
        // GET: Administration/Admin
        [SessionAuthorize]
        public ActionResult AdminCenter()
        {
            var model = new TeamDashboardViewModel();
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserID"])))
            {
                Guid? UserID = Guid.Parse(Convert.ToString(Session["UserID"]));
                if (UserID.HasValue)
                {
                    using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                    {
                        var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                        model.IsSuperAdmin = userDetailsBll.Get(UserSession.userDetails.ID, UserID).FirstOrDefault().IsSuperAdmin;
                        model.lstPermission = userDetailsBll.UsersPermissionGet(UserID, null);
                        return View(model);
                    }
                }
            }
            return View(model);
        }

        [SessionAuthorize]
        public ActionResult ActiveChildDetails(int page = 1, int pageSize = 10)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                var model = new List<ActiveChildDetailsGet_Result>();
                try
                {
                    model = localAuthorityCareListBll.ActiveChildDetails();

                }
                catch (Exception ex)
                { }
                return View(model);
            }
        }

        [SessionAuthorize]
        public ActionResult ActivityLog()
        {
            var model = new TeamDashboardViewModel();
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserID"])))
            {
                Guid? UserID = Guid.Parse(Convert.ToString(Session["UserID"]));
                if (UserID.HasValue)
                {
                    using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                    {
                        var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                        model.IsSuperAdmin = userDetailsBll.Get(UserSession.userDetails.ID, UserID).FirstOrDefault().IsSuperAdmin;
                        if (!model.IsSuperAdmin)
                        {
                            return RedirectToAction("Index", "Home", new { area = "" });
                        }
                    }
                }
            }
            return View(model);
        }


        [HttpPost]
        public ActionResult ActivityLog(JQDTParams jqdtParams, string filterText)
        {
            JsonResult jResult = new JsonResult();
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var activityLog = scope.Resolve<IActivityLogBLL>();
                    int Total = 0;
                    var data = activityLog.Get(null, jqdtParams.Start, jqdtParams.Length, out Total);
                    if (data != null && data.Any())
                    {
                        data.ForEach(c =>
                        {
                            c.strLogDate = c.LogDate.ToString("dd/MM/yyyy hh:mm");
                        });
                    }
                    jResult = Json(new { draw = jqdtParams.Draw, recordsFiltered = Total, recordsTotal = Total, data = data });
                }

            }
            catch (Exception ex)
            {
                return jResult = Json(new { status = false, error = ex.Message, draw = jqdtParams.Draw, recordsFiltered = 0, recordsTotal = 0, data = new List<ActivityLogWithPagination_Result>() });
            }
            return jResult;
        }

        [SessionAuthorize]
        public ActionResult EmailLog(int page = 1, int pageSize = 10)
        {
            var model = new TeamDashboardViewModel();
            if (!string.IsNullOrEmpty(Convert.ToString(Session["UserID"])))
            {
                Guid? UserID = Guid.Parse(Convert.ToString(Session["UserID"]));
                if (UserID.HasValue)
                {
                    using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                    {
                        var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                        model.IsSuperAdmin = userDetailsBll.Get(UserSession.userDetails.ID, UserID).FirstOrDefault().IsSuperAdmin;
                        if (!model.IsSuperAdmin)
                        {
                            return RedirectToAction("Index", "Home", new { area = "" });
                        }
                    }
                }
            }
            return View(model);
        }

        [HttpPost]
        public ActionResult EmailLog(JQDTParams jqdtParams, string filterText)
        {
            JsonResult jResult = new JsonResult();
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var activityLog = scope.Resolve<IActivityLogBLL>();
                    int Total = 0;
                    var data = new ActivityLogBLL().GetEmailLog(Convert.ToInt32(Activities.Email), jqdtParams.Start, jqdtParams.Length, out Total);
                    if (data != null && data.Any())
                    {
                        data.ForEach(c =>
                        {
                            c.strLogDate = c.LogDate.ToString("dd/MM/yyyy hh:mm");
                        });
                    }
                    jResult = Json(new { draw = jqdtParams.Draw, recordsFiltered = Total, recordsTotal = Total, data = data });
                }

            }
            catch (Exception ex)
            {
                return jResult = Json(new { status = false, error = ex.Message, draw = jqdtParams.Draw, recordsFiltered = 0, recordsTotal = 0, data = new List<ActivityLogWithPagination_Result>() });
            }
            return jResult;
        }
    }
}