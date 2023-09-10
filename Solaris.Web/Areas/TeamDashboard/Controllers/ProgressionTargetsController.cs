using Autofac;
using Solaris.BLL;
using Solaris.BLL.Account;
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

namespace Solaris.Web.Areas.TeamDashboard.Controllers
{
    public class ProgressionTargetsController : Controller
    {
        private int ModuleID = 4;
        // GET: TeamDashboard/ProgressionTargets
        [SessionAuthorize]
        public ActionResult Add(Guid? localAthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();

                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), localAthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), localAthorityCareID)) //ChiragRathod
                {
                    if (localAthorityCareID.HasValue)
                    {
                        ProgressionTargetAddModel model = new ProgressionTargetAddModel();
                        model.localAuthorityCareID = localAthorityCareID.Value;
                        model.lstProgressionTypes = progressionTargets.ProgressionTargetTypesGet(0);
                        model.lstProgressionTargets = progressionTargets.Get(localAthorityCareID.Value, false);

                        if (model.lstProgressionTargets.Count() == 0)
                        {
                            model.lstProgressionTypes.ForEach(c =>
                            {
                                model.lstProgressionTargets.Add(new DAL.ProgressionTargetsGet_Result() { TypeID = c.ID });
                            });
                        }
                        else
                        {
                            model.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), localAthorityCareID); //ChiragRathod
                        }


                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 4).FirstOrDefault(); //ChiragRathod
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        return View(model);


                    }
                    else
                    {
                        return RedirectToAction("Index", "Home", new { area = "" });
                    }
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                    return RedirectToAction("Index", "Home", new { area = "" });
                }
            }
               
        }



        [HttpPost]
        //[SessionAuthorize]
        public ActionResult Add(ProgressionTargetAddModel model)
        {
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();

                    foreach (var data in model.lstProgressionTargets)
                    {
                        data.LocalAuthorityCareID = model.localAuthorityCareID;
                        int result = progressionTargets.Insert(data);
                    }
                    TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                }
                  
            }
            catch (Exception ex)
            {

            }
            return RedirectToAction("ViewReport", "ProgressionTargets", new { localAuthorityCareID = model.localAuthorityCareID });
        }

        [HttpGet]
        [SessionAuthorize]
        public ActionResult ViewReport(Guid? localAuthorityCareID, int ProgressionType = 1)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();

                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), localAuthorityCareID)) //ChiragRathod
                {
                    ProgressionTargetAddModel model = new ProgressionTargetAddModel();
                    if (localAuthorityCareID.HasValue)
                    {
                        model.weeklyReport = weeklyReport.Get(UserSession.userDetails.ID, null, localAuthorityCareID, NewID: null).lstWeeklyReport.FirstOrDefault(); //ChiragRathod
                        model.localAuthorityCareID = localAuthorityCareID.Value;
                        model.lstProgressionTargets = progressionTargets.Get(localAuthorityCareID.Value, false);
                        model.weeklyReport = model.weeklyReport == null ? new WeeklyReportsGet_Result() : model.weeklyReport; ;
                        model.ProgressionType = ProgressionType;

                        DateTime now = DateTime.Now;
                        DateTime startDate, endDate;
                        if (ProgressionType == 1)
                        {
                            startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-3); //ChiragRathod
                            endDate = startDate.AddMonths(3).AddDays(-1);
                            model.weeklyReportScore = weeklyReport.Get(UserSession.userDetails.ID, null, localAuthorityCareID, startDate, endDate);
                        }
                        else if (ProgressionType == 2)
                        {
                            startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-6); //ChiragRathod
                            endDate = startDate.AddMonths(6).AddDays(-1);
                            model.weeklyReportScore = weeklyReport.Get(UserSession.userDetails.ID, null, localAuthorityCareID, startDate, endDate);
                        }
                        else if (ProgressionType == 3)
                        {
                            startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-12);
                            endDate = startDate.AddMonths(12).AddDays(-1);
                            model.weeklyReportScore = weeklyReport.Get(UserSession.userDetails.ID, null, localAuthorityCareID, startDate, endDate); //ChiragRathod
                        }
                        return View(model);
                    }
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                }
                return RedirectToAction("index", "home", new { area = "" });
            }                
        }

        [SessionAuthorize]
        public ActionResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                var result = progressionTargets.Delete(UserSession.Current.NewID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = "Report deleted successfully!";
                }
                return Content(result.ToString());
            }               
        }
    }
}