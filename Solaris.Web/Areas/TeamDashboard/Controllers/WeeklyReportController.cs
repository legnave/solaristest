using Autofac;
using Solaris.BLL;
using Solaris.BLL.Account;
using Solaris.BLL.Admin;
using Solaris.BLL.TeamDashboard;
using Solaris.Common;
using Solaris.DAL;
using Solaris.Modal.Models;
using Solaris.Web.Extension;
using Solaris.Web.Helpers;
using Solaris.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Solaris.Web.Areas.TeamDashboard.Controllers
{
    //[SessionAuthorize]
    public class WeeklyReportController : Controller
    {
        private int ModuleID = 3;
        // GET: TeamDashboard/WeeklyReport
        [SessionAuthorize]
        public ActionResult Add(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        WeeklyReportModels model = new WeeklyReportModels();
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        if (1 != 1)
                        {
                            model.weeklyReport = weeklyReport.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID).lstWeeklyReport.FirstOrDefault();
                        }
                        else
                        {
                            model.weeklyReport = new DAL.WeeklyReportsGet_Result();
                            model.lstAppointmentAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstAppointmentAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstEducationAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                            model.lstEducationAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                            model.weeklyReport.CreatedBy = UserSession.userDetails.FullName;
                        }


                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, ModuleID, LocalAuthorityCareID).FirstOrDefault(); //ChiragRathod
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value);
                        model.weeklyReport.ClientName = UserSession.Current.Name;
                        model.weeklyReport.DOB = UserSession.Current.DOB;
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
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

        [SessionAuthorize]
        public ActionResult Edit(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();



                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        WeeklyReportModels model = new WeeklyReportModels();
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        var details = weeklyReport.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID);
                        if (details != null && details.lstWeeklyReport != null && details.lstWeeklyReport.Count() > 0)
                        {
                            //model = weeklyReport.Get(data.ID, null);
                            model.weeklyReport = details.lstWeeklyReport.FirstOrDefault();
                            model.lstAppointmentAttendance = details.lstAppointment.Where(c => c.Type == 1).ToList();
                            model.lstEducationAttendance = details.lstAppointment.Where(c => c.Type == 2).ToList();
                            model.statisticBehavioursDetails = behaviourStatisticsBLL.Get(null, null, model.weeklyReport.ID).FirstOrDefault();

                            DateTime now = DateTime.Now;
                            var startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-1);
                            var endDate = startDate.AddMonths(1).AddDays(-1);
                            bool IsMonthReport = false;
                            var MonthReportSetting = lstSettingDetails.Get(enumSettingKeys.IsMonthlyReport.ToString()).FirstOrDefault();
                            if (MonthReportSetting != null && MonthReportSetting.Value == "True")
                                IsMonthReport = true;
                            if (IsMonthReport == true)
                                model.IsWeeklyReportMonthlyView = monthlyReportsNewBLL.GetDetails(null, LocalAuthorityCareID, FromDate: startDate, ToDate: endDate).lstMonthlyReport.Count() >= 1 ? true : false;
                            else
                                model.IsWeeklyReportMonthlyView = weeklyReport.GetDetails(UserSession.userDetails.ID, null, LocalAuthorityCareID, FromDate: startDate, ToDate: endDate).lstWeeklyReport.Count() >= 4 ? true : false;

                            //model.IsWeeklyReportMonthlyView = true;
                            if (model.IsWeeklyReportMonthlyView == true)
                            {
                                model.weeklyReportMonthlyView = weeklyReport.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, startDate, endDate);
                                model.MonthlyViewStartDate = startDate;
                                model.MonthlyViewEndDate = endDate;
                            }
                            model.lstProgressionTargets = progressionTargets.Get(LocalAuthorityCareID.Value);
                        }
                        else
                        {
                            model.weeklyReport = new DAL.WeeklyReportsGet_Result();
                            model.lstAppointmentAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstAppointmentAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstEducationAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                            model.lstEducationAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                        }
                        if (model.lstAppointmentAttendance == null || model.lstAppointmentAttendance.Count() == 0)
                        {
                            model.lstAppointmentAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstAppointmentAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });

                        }
                        if (model.lstEducationAttendance == null || model.lstEducationAttendance.Count() == 0)
                        {
                            model.lstEducationAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                            model.lstEducationAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                        }
                        model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value, model.weeklyReport.FromDate, model.weeklyReport.ToDate);
                        model.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID);
                        model.weeklyReport.ClientName = UserSession.Current.Name;
                        model.weeklyReport.DOB = UserSession.Current.DOB;
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        return View("Add", model);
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
        public JsonResult AddUpdate(WeeklyReportModels model)
        {
            int result = 0;
            string message = "";
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                    var weeklyReport = scope.Resolve<IWeeklyReportBLL>();
                    if (!model.weeklyReport.FromDate.HasValue || !model.weeklyReport.FromDate.HasValue)
                    {
                        result = -1;
                        message = "From Date or To Date are not null.Please enter valid Start Date or End Date to continue";
                    }
                    else
                    {
                        model.weeklyReport.LocalAuthorityCareID = model.LocalAuthorityCareID;
                        model.lstAppointment = model.lstAppointmentAttendance.Concat(model.lstEducationAttendance).ToList();
                        if (model.weeklyReport.ID == 0 && model.weeklyReport.NewID == Guid.Empty)
                        {
                            model.weeklyReport.NewID = Guid.NewGuid();
                        }
                        result = weeklyReport.AddUpdate(model, UserSession.userDetails.ID);
                        if (result == -401)
                        {
                            message = "Weekly report already created with this date.please select other dates";
                            //return View("Add", model);
                        }
                        else if (result > 0)
                        {
                            model.statisticBehavioursDetails.weeklyReportID = result;
                            model.statisticBehavioursDetails.LocalAuthorityCareID = model.LocalAuthorityCareID;
                            behaviourStatisticsBLL.AddUpdate(model.statisticBehavioursDetails);
                            TempData["SuccessMsg"] = Resources.Resources.SavedSucessfully;
                        }
                    }
                }
                //return RedirectToAction("List", new { LocalAuthorityCareID = model.LocalAuthorityCareID, viewtype= "edit" });
            }
            catch (Exception ex)
            {
                result = -1;
                message = ex.Message;
                //TempData["ErrorMsg"] = ex.Message;
            }
            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
            //return RedirectToAction("Index", "Home", new { area = "" });
        }

        [SessionAuthorize]
        public ActionResult ViewReport(Guid? ID, Guid? LocalAuthorityCareID, bool IsProfilePage = false)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();



                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {

                    if (LocalAuthorityCareID.HasValue)
                    {
                        WeeklyReportModels model = new WeeklyReportModels();
                        var data = weeklyReport.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID, IsShowActivity: true).lstWeeklyReport.FirstOrDefault();
                        if (data != null && data.ID > 0)
                        {

                            model = weeklyReport.Get(UserSession.userDetails.ID, data.ID, null, NewID: null, IsShowActivity: false);
                            model.weeklyReport = model.lstWeeklyReport.FirstOrDefault();
                            model.lstWeeklyAttendanceScore = weeklyReport.WeeklyAttendanceScoreGet(LocalAuthorityCareID.Value, data.ID);
                            model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value, data.FromDate, data.ToDate);
                            model.statisticBehavioursDetails = behaviourStatisticsBLL.Get(null, null, data.ID).FirstOrDefault();
                            model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                            model.weeklyReport.ClientName = UserSession.Current.Name;
                            model.weeklyReport.DOB = UserSession.Current.DOB;
                            model.AppointmentList = appointmentsBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID.Value, StartDate: data.FromDate, EndDate: data.ToDate, IsShowActivity: false);
                            DateTime now = DateTime.Now;
                            var startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-1);
                            var endDate = startDate.AddMonths(1).AddDays(-1);
                            bool IsMonthReport = false;
                            var MonthReportSetting = lstSettingDetails.Get(enumSettingKeys.IsMonthlyReport.ToString()).FirstOrDefault();
                            if (MonthReportSetting != null && MonthReportSetting.Value == "True")
                                IsMonthReport = true;
                            if (IsMonthReport == true)
                                model.IsWeeklyReportMonthlyView = monthlyReportsNewBLL.GetDetails(null, LocalAuthorityCareID, FromDate: startDate, ToDate: endDate).lstMonthlyReport.Count() >= 1 ? true : false;
                            else
                                model.IsWeeklyReportMonthlyView = weeklyReport.GetDetails(UserSession.userDetails.ID, null, LocalAuthorityCareID, FromDate: startDate, ToDate: endDate).lstWeeklyReport.Count() >= 4 ? true : false;

                            //model.IsWeeklyReportMonthlyView = true;
                            if (model.IsWeeklyReportMonthlyView == true)
                            {
                                model.weeklyReportMonthlyView = weeklyReport.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, startDate, endDate);
                                model.MonthlyViewStartDate = startDate;
                                model.MonthlyViewEndDate = endDate;
                            }
                            model.lstProgressionTargets = progressionTargets.Get(LocalAuthorityCareID.Value);
                            model.CSPSDetails = new CSPSViewModel();
                            model.CSPSDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                            model.CSPSDetails.lstProgressionTargets = model.lstProgressionTargets;
                            model.CSPSDetails.weeklyReports = weeklyReport.LatestGet(LocalAuthorityCareID);
                            if (model.CSPSDetails.weeklyReports == null)
                            {
                                model.CSPSDetails.weeklyReports = new DAL.WeeklyReportsLatestCreatedGet_Result();
                            }
                            var AppointmentList = appointmentsBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID.Value, IsShowActivity: false);
                            if (AppointmentList != null && AppointmentList.Any(c => c.Type == 2 || c.Type == 4))
                                model.CSPSDetails.AppointmentScore = Convert.ToDecimal(AppointmentList.Where(c => c.Type == 2).Count()) / Convert.ToDecimal(AppointmentList.Where(c => c.Type == 2 || c.Type == 4).Count()) * 10;

                            if (UserSession.userDetails.IsGuestUser == true && (model.weeklyReport.IsPublish == null || model.weeklyReport.IsPublish == false))
                            {
                                TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                if (IsProfilePage == true)
                                    return RedirectToAction("ViewProfile", "Home", new { area = "", localAuthorityCareID = LocalAuthorityCareID });
                                else
                                    return RedirectToAction("List", "WeeklyReport", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID, viewtype = "view" });
                            }
                            else if (UserSession.FromProfilePage == true && (model.weeklyReport.IsPublish == null || model.weeklyReport.IsPublish == false))
                            {
                                TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                if (IsProfilePage == true)
                                    return RedirectToAction("ViewProfile", "Home", new { area = "", localAuthorityCareID = LocalAuthorityCareID });
                                else
                                    return RedirectToAction("List", "WeeklyReport", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID, viewtype = "view" });
                            }
                            else
                            {
                                model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                                return View("view", model);
                            }
                        }
                        else
                        {
                            model.weeklyReport.CreatedBy = UserSession.userDetails.FullName;
                        }

                        //else
                        //{
                        //    model.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                        //    model.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                        //    model.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                        //    model.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                        //}

                    }
                    //else
                    //{
                    return RedirectToAction("Index", "Home", new { area = "" });
                    //}
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                    return RedirectToAction("Index", "Home", new { area = "" });
                }
            }
        }

        [SessionAuthorize]
        public ActionResult Print(Guid? ID, Guid? LocalAuthorityCareID, string ViewType = "")
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString()))
                {

                    if (LocalAuthorityCareID.HasValue)
                    {
                        var localAuthority = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                        setUserSession(localAuthority);

                        WeeklyReportModels model = new WeeklyReportModels();
                        var data = weeklyReport.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID).lstWeeklyReport.FirstOrDefault();
                        if (data != null && data.ID > 0)
                        {

                            model = weeklyReport.Get(UserSession.userDetails.ID, data.ID, null, NewID: null, IsShowActivity: false);
                            model.weeklyReport = model.lstWeeklyReport.FirstOrDefault();
                            model.lstWeeklyAttendanceScore = weeklyReport.WeeklyAttendanceScoreGet(LocalAuthorityCareID.Value, data.ID);
                            //model.lstRelaventDailyLogs = new DailyLogBLL().GetReleventToWeeklyReport(LocalAuthorityCareID.Value, data.FromDate, data.ToDate);
                        }
                        else
                        {
                            model.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                            model.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                        }
                        model.weeklyReport.ClientName = UserSession.Current.Name;
                        model.weeklyReport.DOB = UserSession.Current.DOB;
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        model.statisticBehavioursDetails = behaviourStatisticsBLL.Get(null, null, data.ID).FirstOrDefault();
                        model.viewType = ViewType;
                        return View("print", model);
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

        [SessionAuthorize]
        public ActionResult List(Guid? LocalAuthorityCareID, string viewtype)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();

                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        WeeklyReportViewModel model = new WeeklyReportViewModel();
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        model.lstYears = weeklyReport.YearDetailsGet(LocalAuthorityCareID);
                        if (model.lstYears == null || model.lstYears.Count() == 0)
                        {
                            model.lstYears = new List<int?>();
                            model.lstYears.Add(DateTime.UtcNow.Year);
                        }
                        model.lstWeeklyReport = weeklyReport.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: null).lstWeeklyReport;
                        model.ViewType = viewtype;
                        return View(model);
                    }
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                }
                return RedirectToAction("Index", "Home", new { area = "" });
            }
               
            
        }

        [SessionAuthorize]
        public ActionResult GetWeeklyReportByPreviousMonth(Guid localCareAuthorityID, int? ID, int month, int year)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                LocalAuthorityCareListViewModel model = new LocalAuthorityCareListViewModel();

                model.profileViewModel.lstMonths.Add(new weeklymonths { month = month, year = year, lstWeeklyReport = weeklyReport.Get(null, localCareAuthorityID, month, year), lstProfileImages = localAuthorityCareListBll.LocalAuthorityCareImagesGet(null, ID, month, year), lstDailyLogs = dailyLogBLL.Get(localCareAuthorityID, month, year) });
                model.IsFirst = true;
                return PartialView("_MonthWiseWeeklyReportList", model);
            } 
            
        }

        [SessionAuthorize]
        public ActionResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();
                var result = weeklyReport.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
                }
                return Content(result.ToString());
            }               
        }

        [SessionAuthorize]
        public ActionResult ViewLogs(DateTime FromDate, DateTime ToDate)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var logs = dailyLogBLL.GetReleventToWeeklyReport(UserSession.Current.NewID, FromDate, ToDate);
                return PartialView("~/Areas/TeamDashboard/Views/WeeklyReport/_ReleventDailyLogs.cshtml", logs);
            }
        }
        //public ActionResult test(int? LocalAuthorityCareID = 1)
        //{
        //    if (LocalAuthorityCareID.HasValue)
        //    {
        //        WeeklyReportViewModel model = new WeeklyReportViewModel();
        //        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
        //        model.lstYears = weeklyReport.YearDetailsGet(LocalAuthorityCareID);
        //        if (model.lstYears == null || model.lstYears.Count() == 0)
        //        {
        //            model.lstYears = new List<int?>();
        //            model.lstYears.Add(DateTime.UtcNow.Year);
        //        }
        //        model.lstWeeklyReport = weeklyReport.Get(null, LocalAuthorityCareID, NewID: null).lstWeeklyReport;

        //        return View(model);
        //    }
        //    return RedirectToAction("Index", "Home", new { area = "" });
        //}

        [HttpPost]
        //[SessionAuthorize]
        public async Task<JsonResult> SendReport(EmailSendModel model, List<EmailSendModel> ModelList = null)
        {
            bool status = false;
            string errorMessage = "";
            try
            {

                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var emailTemplatesBLL = scope.Resolve<IEmailTemplatesBLL>();
                    var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                    var weeklyReport = scope.Resolve<IWeeklyReportBLL>();

                    var emailtemple = emailTemplatesBLL.Get(null, 6).FirstOrDefault();

                    if (emailtemple.Active == true)
                    {
                        if (model != null && model.LocalAuthorityCareID != Guid.Empty)
                        {
                            ModelList = new List<EmailSendModel>();
                            ModelList.Add(model);
                        }
                        var to = ModelList.FirstOrDefault().ToEmail;
                        var cc = emailtemple.To;
                        var body = emailtemple.Body;
                        var subject = emailtemple.Subject;
                        var aliasName = "Weekly Reports";
                        List<MultipleAttachment> attachment = new List<MultipleAttachment>();
                        string MultipleContent = "";
                        string MultipleDate = "";

                        foreach (var data in ModelList)
                        {
                            if (1 == 1)
                            {
                                var weeklyReportDetails = new WeeklyReportsGet_Result() { LocalAuthorityCareID = data.LocalAuthorityCareID };
                                if (data.ID > 0)
                                {
                                    var details = weeklyReport.Get(UserSession.userDetails.ID, data.ID, null, NewID: null, IsShowActivity: false);
                                    weeklyReportDetails = details.lstWeeklyReport.FirstOrDefault();
                                }
                                weeklyReportDetails = weeklyReportDetails == null ? new WeeklyReportsGet_Result() { LocalAuthorityCareID = data.LocalAuthorityCareID } : weeklyReportDetails;
                                var statisticBehavioursDetails = behaviourStatisticsBLL.Get(null, null, data.ID).FirstOrDefault();
                                statisticBehavioursDetails = statisticBehavioursDetails == null ? new BehaviourStatisticsGet_Result() : statisticBehavioursDetails;
                                body = body.Replace("{FromDate}", weeklyReportDetails.FromDate.HasValue ? weeklyReportDetails.FromDate.Value.ToString("d") : "");
                                body = body.Replace("{ToDate}", weeklyReportDetails.ToDate.HasValue ? weeklyReportDetails.ToDate.Value.ToString("d") : "");
                                body = body.Replace("{ClientName}", UserSession.Current.Name);
                                body = body.Replace("{DOB}", UserSession.Current.DOB.HasValue ? UserSession.Current.DOB.Value.ToString("d") : "");
                                body = body.Replace("{CreatedBy}", weeklyReportDetails.CreatedBy);
                                body = body.Replace("{PersonalHygiene}", weeklyReportDetails.PersonalHygiene);
                                body = body.Replace("{PersonalHygieneScore}", weeklyReportDetails.PersonalHygieneScore.ToString());
                                body = body.Replace("{Cooking}", weeklyReportDetails.Cooking);
                                body = body.Replace("{CookingScore}", weeklyReportDetails.CookingScore.ToString());
                                body = body.Replace("{EmotionalWelbeing}", weeklyReportDetails.EmotionalWelbeing);
                                body = body.Replace("{EmotionalWelbeingScore}", weeklyReportDetails.EmotionalWelbeingScore.ToString());
                                body = body.Replace("{SocialInteraction}", weeklyReportDetails.SocialInteraction);
                                body = body.Replace("{SocialInteractionScore}", weeklyReportDetails.SocialInteractionScore.ToString());
                                body = body.Replace("{PhysicalHealth}", weeklyReportDetails.PhysicalHealth);
                                body = body.Replace("{PhysicalHealthScore}", weeklyReportDetails.PhysicalHealthScore.ToString());
                                body = body.Replace("{EducationTraining}", weeklyReportDetails.EducationTraining);
                                body = body.Replace("{EducationTrainingScore}", weeklyReportDetails.EducationTrainingScore.ToString());
                                body = body.Replace("{Employement}", weeklyReportDetails.Employement);
                                body = body.Replace("{EmployementScore}", weeklyReportDetails.EmployementScore.ToString());
                                body = body.Replace("{KeyworkDeleveredBy}", weeklyReportDetails.KeyworkDeleveredBy);
                                body = body.Replace("{HoursAcrossWeek}", weeklyReportDetails.HoursAcrossWeek.HasValue ? weeklyReportDetails.HoursAcrossWeek.Value.ToString() : "");
                                body = body.Replace("{OutcomeAction}", weeklyReportDetails.OutcomeAction);
                                body = body.Replace("{FollowupAction}", weeklyReportDetails.FollowupAction);
                                body = body.Replace("{IsPublish}", weeklyReportDetails.IsPublish.HasValue ? weeklyReportDetails.IsPublish.Value.ToString() : "");
                                body = body.Replace("{KeyworkSession}", weeklyReportDetails.KeyworkSession);
                                body = body.Replace("{ReportDueDate}", weeklyReportDetails.ReportDueDate.HasValue ? weeklyReportDetails.ReportDueDate.Value.ToString("d") : "");
                                body = body.Replace("{SideNotes}", weeklyReportDetails.SideNotes);
                                body = body.Replace("{GeneralBudgeting}", weeklyReportDetails.GeneralBudgeting);
                                body = body.Replace("{GeneralBudgetingScore}", weeklyReportDetails.GeneralBudgetingScore.HasValue ? weeklyReportDetails.GeneralBudgetingScore.Value.ToString() : "");
                                body = body.Replace("{CoOperationCompilance}", weeklyReportDetails.CoOperationCompilance);
                                body = body.Replace("{CoOperationCompilanceScore}", weeklyReportDetails.CoOperationCompilanceScore.HasValue ? weeklyReportDetails.CoOperationCompilanceScore.Value.ToString() : "");
                                body = body.Replace("{KnowledgeOfLocalResources}", weeklyReportDetails.KnowledgeOfLocalResources);
                                body = body.Replace("{KnowledgeOfLocalResourcesScore}", weeklyReportDetails.KnowledgeOfLocalResourcesScore.HasValue ? weeklyReportDetails.KnowledgeOfLocalResourcesScore.Value.ToString() : "");

                                body = body.Replace("{BullyingOnce}", Convert.ToString(statisticBehavioursDetails.BullyingOnce));
                                body = body.Replace("{BullyingMultiple}", Convert.ToString(statisticBehavioursDetails.BullyingMultiple));
                                body = body.Replace("{FireSettingOnce}", Convert.ToString(statisticBehavioursDetails.FireSettingOnce));
                                body = body.Replace("{FireSettingMutiple}", Convert.ToString(statisticBehavioursDetails.FireSettingMutiple));
                                body = body.Replace("{CriminalOnce}", Convert.ToString(statisticBehavioursDetails.CriminalOnce));
                                body = body.Replace("{CriminalMultiple}", Convert.ToString(statisticBehavioursDetails.CriminalMultiple));
                                body = body.Replace("{PropertyOnce}", Convert.ToString(statisticBehavioursDetails.PropertyOnce));
                                body = body.Replace("{PropertyMultiple}", Convert.ToString(statisticBehavioursDetails.PropertyMultiple));
                                body = body.Replace("{IndoreOnce}", Convert.ToString(statisticBehavioursDetails.IndoreOnce));
                                body = body.Replace("{IndoreMultiple}", Convert.ToString(statisticBehavioursDetails.IndoreMultiple));
                                body = body.Replace("{GrugDealingOnce}", Convert.ToString(statisticBehavioursDetails.GrugDealingOnce));
                                body = body.Replace("{GrugDealingMultiple}", Convert.ToString(statisticBehavioursDetails.GrugDealingMultiple));
                                body = body.Replace("{RacialAbuseonce}", Convert.ToString(statisticBehavioursDetails.RacialAbuseonce));
                                body = body.Replace("{RacialAbuseMultiple}", Convert.ToString(statisticBehavioursDetails.RacialAbuseMultiple));
                                body = body.Replace("{VerbalAbuseOnce}", Convert.ToString(statisticBehavioursDetails.VerbalAbuseOnce));
                                body = body.Replace("{VerbalAbuseMultiple}", Convert.ToString(statisticBehavioursDetails.VerbalAbuseMultiple));
                                body = body.Replace("{ArgumentOnce}", Convert.ToString(statisticBehavioursDetails.ArgumentOnce));
                                body = body.Replace("{ArgumentMultiple}", Convert.ToString(statisticBehavioursDetails.ArgumentMultiple));
                                body = body.Replace("{AssaultOnce}", Convert.ToString(statisticBehavioursDetails.AssaultOnce));
                                body = body.Replace("{AssaultMutiple}", Convert.ToString(statisticBehavioursDetails.AssaultMutiple));
                                body = body.Replace("{NonCoOperationOnce}", Convert.ToString(statisticBehavioursDetails.NonCoOperationOnce));
                                body = body.Replace("{NonCoOperationMutiple}", Convert.ToString(statisticBehavioursDetails.NonCoOperationMutiple));
                                body = body.Replace("{UnAthorisedAbsenceOnce}", Convert.ToString(statisticBehavioursDetails.UnAthorisedAbsenceOnce));
                                body = body.Replace("{UnAthorisedAbsenceMultiple}", Convert.ToString(statisticBehavioursDetails.UnAthorisedAbsenceMultiple));
                                body = body.Replace("{SexulisedOnce}", Convert.ToString(statisticBehavioursDetails.SexulisedOnce));
                                body = body.Replace("{SexulisedMultiple}", Convert.ToString(statisticBehavioursDetails.SexulisedMultiple));
                                body = body.Replace("{IncitingTerroristOnce}", Convert.ToString(statisticBehavioursDetails.IncitingTerroristOnce));
                                body = body.Replace("{IncitingTerroristMultiple}", Convert.ToString(statisticBehavioursDetails.IncitingTerroristMultiple));
                                body = body.Replace("{SelfHarmOnce}", Convert.ToString(statisticBehavioursDetails.SelfHarmOnce));
                                body = body.Replace("{SelfHarmMultiple}", Convert.ToString(statisticBehavioursDetails.SelfHarmMultiple));
                                body = body.Replace("{SuicidalOnce}", Convert.ToString(statisticBehavioursDetails.SuicidalOnce));
                                body = body.Replace("{SuicidalMultiple}", Convert.ToString(statisticBehavioursDetails.SuicidalMultiple));
                                body = body.Replace("{TheftOnce}", Convert.ToString(statisticBehavioursDetails.TheftOnce));
                                body = body.Replace("{TheftMultiple}", Convert.ToString(statisticBehavioursDetails.TheftMultiple));
                                body = body.Replace("{DrugSubstanceUseOnce}", Convert.ToString(statisticBehavioursDetails.DrugSubstanceUseOnce));
                                body = body.Replace("{DrugSubstanceUseMultiple}", Convert.ToString(statisticBehavioursDetails.DrugSubstanceUseMultiple));

                                string url = "";
                                if (weeklyReportDetails.NewID == Guid.Empty)
                                {
                                    subject = "Weekly Report Template";
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", ID = weeklyReportDetails.NewID, LocalAuthorityCareID = weeklyReportDetails.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.WeeklyReport) });
                                }
                                else
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "WeeklyReport", new { area = "TeamDashboard", ID = weeklyReportDetails.NewID, LocalAuthorityCareID = weeklyReportDetails.LocalAuthorityCareID });
                                body = body.Replace("{ReportLink}", url);

                                var localAuthority = UserSession.Current;
                                if (body.Contains("{Photo}"))
                                {
                                    var strUrl = System.Configuration.ConfigurationManager.AppSettings["Url"];
                                    strUrl += "/content/images/LocalAuthorityPhoto/" + localAuthority.Photo;
                                    //strUrl += "/content/images/LocalAuthorityPhoto/wayneta.jpg";
                                    body = body.Replace("{Photo}", "<div style='width:150px;height:150px;;border:solid black 1px;'><img src='" + strUrl + "' style ='height:100%;width:100%;' alt=''></div>");
                                }
                                if (body.Contains("{Logo}"))
                                {
                                    var strUrl = System.Configuration.ConfigurationManager.AppSettings["Url"];
                                    strUrl += "/content/images/LocalAuthorityLogo/" + localAuthority.Logo;
                                    //strUrl += "/content/images/LocalAuthorityPhoto/wayneta.jpg";
                                    body = body.Replace("{Logo}", "<img src='" + strUrl + "' style ='height:75px;' alt='' />");
                                }
                                if (body.Contains("{SolarisLogo}"))
                                {
                                    var strUrl = System.Configuration.ConfigurationManager.AppSettings["Url"];
                                    strUrl += "/Content/Images/SOLARIS_LOGO.png";
                                    body = body.Replace("{SolarisLogo}", "<img src='" + strUrl + "' style ='height:75px;' alt='' />");
                                }
                                if (body.Contains("{CompanyLogo}"))
                                {
                                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                                    var strUrl = System.Configuration.ConfigurationManager.AppSettings["Url"] + "/Content/Images/ClientLogo/" + logo;
                                    //strUrl += "/content/images/LocalAuthorityPhoto/wayneta.jpg";
                                    body = body.Replace("{CompanyLogo}", "<img src='" + strUrl + "' style ='height:75px;' alt='' />");

                                }
                                if (body.Contains("{Dates}"))
                                {
                                    MultipleContent += "<b style='color:red'>Date : </b> " + (weeklyReportDetails.FromDate.HasValue ? weeklyReportDetails.FromDate.Value.ToString("d") : "-") + " to " + (weeklyReportDetails.ToDate.HasValue ? weeklyReportDetails.ToDate.Value.ToString("d") : "-") + "<br />";
                                    MultipleContent += url + "<br /><br />";
                                }
                                body = body.Replace("{ChildName}", localAuthority.Name);
                                body = body.Replace("{CompanyName}", UserSession.ClientName);
                                subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                                MultipleDate += (weeklyReportDetails.FromDate.HasValue ? weeklyReportDetails.FromDate.Value.ToString("d") : "") + " - " + (weeklyReportDetails.ToDate.HasValue ? weeklyReportDetails.ToDate.Value.ToString("d") : "") + ",";
                                //WeeklyReportModels model1 = new WeeklyReportModels();
                                //var data = weeklyReportDetails;
                                //if (data != null && data.ID > 0)
                                //{
                                //    model1 = weeklyReport.Get(data.ID, null, NewID: null);
                                //    model1.weeklyReport = model1.lstWeeklyReport.FirstOrDefault();
                                //    model1.lstWeeklyAttendanceScore = new WeeklyReportBLL().WeeklyAttendanceScoreGet(data.LocalAuthorityCareID, data.ID);
                                //    //model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value, data.FromDate, data.ToDate);
                                //}
                                //else
                                //{
                                //    model1.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                                //    model1.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                                //    model1.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                                //    model1.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                                //}
                                //model1.LocalAuthorityCareID = data.LocalAuthorityCareID;
                                //model1.statisticBehavioursDetails = new Solaris.BLL.TeamDashboard.BehaviourStatisticsBLL().Get(null, null, data.ID).FirstOrDefault();

                                //var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/WeeklyReport/print.cshtml", model1);
                                //attachment = CommonExtensions.ConvertToPdf(html);
                                attachment.Add(new MultipleAttachment()
                                {
                                    AttachmentFile = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.WeeklyReport), weeklyReportDetails.LocalAuthorityCareID, weeklyReportDetails.NewID, UserID: UserSession.userDetails.ID),
                                    FileName = (weeklyReportDetails.FromDate.HasValue ? weeklyReportDetails.FromDate.Value.ToString("d") : "") + " - " + (weeklyReportDetails.ToDate.HasValue ? weeklyReportDetails.ToDate.Value.ToString("d") : "") + ".pdf"
                                });
                            }
                        }
                        if (body.Contains("{Dates}"))
                        {
                            body = body.Replace("{Dates}", MultipleContent);
                        }
                        subject = subject.Replace("{Dates}", MultipleDate);
                        var serverdetails = mailServerDetails.Get();
                        status = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, aliasName, _attachments: attachment);
                        new ActivityLogBLL().Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: ModelList.FirstOrDefault().LocalAuthorityCareID);
                    }
                }
            }
            catch (Exception ex)
            {
                status = false;
                errorMessage = ex.Message;
            }
            return Json(new { status = status, message = errorMessage }, JsonRequestBehavior.AllowGet);
            //return false;


        }

        public void setUserSession(LocalAuthorityCareListGet_Result data)
        {
            UserSession userSession = new UserSession();
            userSession.LocalAuthorityCareID = data.ID;
            userSession.LocalAuthorityID = data.LocalAuthorityID;
            userSession.Logo = data.Logo;
            userSession.Name = data.Name;
            userSession.Photo = data.Photo;
            userSession.DOB = data.DateOfBirth;
            userSession.NewID = data.NewID;
            Session["__LocalAuthority__"] = userSession;
        }

        [SessionAuthorize]
        public ActionResult DownloadFile(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();


                WeeklyReportModels model = new WeeklyReportModels();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {

                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        var details = weeklyReport.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID);
                        if (details != null && details.lstWeeklyReport != null && details.lstWeeklyReport.Count() > 0)
                        {
                            //model = weeklyReport.Get(data.ID, null);
                            model.weeklyReport = details.lstWeeklyReport.FirstOrDefault();
                            model.lstAppointmentAttendance = details.lstAppointment.Where(c => c.Type == 1).ToList();
                            model.lstEducationAttendance = details.lstAppointment.Where(c => c.Type == 2).ToList();
                            model.statisticBehavioursDetails = behaviourStatisticsBLL.Get(null, null, model.weeklyReport.ID).FirstOrDefault();

                        }
                        else
                        {
                            model.weeklyReport = new DAL.WeeklyReportsGet_Result();
                        }
                        //if (model.lstAppointmentAttendance == null || model.lstAppointmentAttendance.Count() == 0)
                        //{
                        //    model.lstAppointmentAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                        //    model.lstAppointmentAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });

                        //}
                        //if (model.lstEducationAttendance == null || model.lstEducationAttendance.Count() == 0)
                        //{
                        //    model.lstEducationAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                        //    model.lstEducationAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                        //}
                        model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value);
                        model.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID);
                        model.weeklyReport.ClientName = UserSession.Current.Name;
                        model.weeklyReport.DOB = UserSession.Current.DOB;

                    }

                }
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/WeeklyReport/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "WeeklyReport.pdf");
            }
        }

        [SessionAuthorize]
        public JsonResult GetAppointmentDetails(Guid LocalCareAuthorityID, DateTime StartDate, DateTime EndDate)
        {

            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                var AppointmentList = appointmentsBLL.Get(UserSession.userDetails.ID, null, LocalCareAuthorityID, StartDate: StartDate, EndDate: EndDate);
                string html = "";
                if (AppointmentList != null && AppointmentList.Any())
                    html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/WeeklyReport/_Appointments.cshtml", AppointmentList);
                return Json(new { data = html, }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult PrintPDF(Guid? ID, Guid? LocalAuthorityCareID, bool IsProfilePage = false)
        {
            //if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                var appointmentBLL = scope.Resolve<IAppointmentsBLL>();
                var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();




                if (1 == 1)
                {
                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (LocalAuthorityCareID.HasValue)
                    {
                        WeeklyReportModels model = new WeeklyReportModels();
                        var data = weeklyReport.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID).lstWeeklyReport.FirstOrDefault();
                        if (data != null && data.ID > 0)
                        {
                            model = weeklyReport.Get(UserSession.userDetails.ID, data.ID, null, NewID: null, IsShowActivity: false);
                            model.weeklyReport = model.lstWeeklyReport.FirstOrDefault();
                            model.lstWeeklyAttendanceScore = weeklyReport.WeeklyAttendanceScoreGet(LocalAuthorityCareID.Value, data.ID);
                            model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value, data.FromDate, data.ToDate);
                            model.statisticBehavioursDetails = behaviourStatisticsBLL.Get(null, null, data.ID).FirstOrDefault();
                            model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                            model.weeklyReport.ClientName = UserSession.Current.Name;
                            model.weeklyReport.DOB = UserSession.Current.DOB;
                            model.AppointmentList = appointmentBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID.Value, StartDate: data.FromDate, EndDate: data.ToDate, IsShowActivity: false);
                            DateTime now = DateTime.Now;
                            var startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-1);
                            var endDate = startDate.AddMonths(1).AddDays(-1);
                            bool IsMonthReport = false;
                            var MonthReportSetting = lstSettingDetails.Get(enumSettingKeys.IsMonthlyReport.ToString()).FirstOrDefault();
                            if (MonthReportSetting != null && MonthReportSetting.Value == "True")
                                IsMonthReport = true;
                            if (IsMonthReport == true)
                                model.IsWeeklyReportMonthlyView = monthlyReportsNewBLL.GetDetails(null, LocalAuthorityCareID, FromDate: startDate, ToDate: endDate).lstMonthlyReport.Count() >= 1 ? true : false;
                            else
                                model.IsWeeklyReportMonthlyView = weeklyReport.GetDetails(UserSession.userDetails.ID, null, LocalAuthorityCareID, FromDate: startDate, ToDate: endDate).lstWeeklyReport.Count() >= 4 ? true : false;

                            //model.IsWeeklyReportMonthlyView = true;
                            if (model.IsWeeklyReportMonthlyView == true)
                            {
                                model.weeklyReportMonthlyView = weeklyReport.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, startDate, endDate);
                                model.MonthlyViewStartDate = startDate;
                                model.MonthlyViewEndDate = endDate;
                            }
                            model.lstProgressionTargets = progressionTargets.Get(LocalAuthorityCareID.Value);
                            model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                            if (model.localAuthorityDetails != null)
                            {
                                UserSession.Current.IsEndedPlacement = model.localAuthorityDetails.IsEndedPlacement;
                            }
                            return View("view", model);
                        }


                        //else
                        //{
                        //    model.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                        //    model.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                        //    model.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                        //    model.lstAppointment.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                        //}

                    }
                    //else
                    //{
                    return RedirectToAction("Index", "Home", new { area = "" });
                    //}
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                    return RedirectToAction("Index", "Home", new { area = "" });
                }
            }
        }

        public ActionResult PrintAdd(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                Session["ClientLogo"] = logo;
                if (LocalAuthorityCareID.HasValue)
                {
                    WeeklyReportModels model = new WeeklyReportModels();
                    model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                    if (1 != 1)
                    {
                        model.weeklyReport = weeklyReport.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID).lstWeeklyReport.FirstOrDefault();
                    }
                    else
                    {
                        model.weeklyReport = new DAL.WeeklyReportsGet_Result();
                        model.lstAppointmentAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                        model.lstAppointmentAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 1 });
                        model.lstEducationAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                        model.lstEducationAttendance.Add(new DAL.AppointmentAttandanceDetailsGet_Result() { Type = 2 });
                    }

                    var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                    var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, ModuleID, LocalAuthorityCareID).FirstOrDefault(); //ChiragRathod
                    if (userDetails != null)
                    {
                        model.IsPublish = userDetails.IsPublish;
                    }
                    model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value);
                    var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                    if (localAuthorityDetails != null)
                    {
                        model.weeklyReport.ClientName = localAuthorityDetails.Name;
                        model.weeklyReport.DOB = localAuthorityDetails.DateOfBirth;
                    }
                    return View("Add", model);
                }
                else
                {
                    return RedirectToAction("Index", "Home", new { area = "" });
                }
            }

        }

    }
}