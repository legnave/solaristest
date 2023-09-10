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

    public class MonthlyReportNewController : Controller
    {
        private int ModuleID = 9;
        // GET: TeamDashboard/MonthlyReportNew
        [SessionAuthorize]
        public ActionResult List(Guid? LocalAuthorityCareID, string viewtype)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        MonthlyReportsNewViewModel model = new MonthlyReportsNewViewModel();
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        model.lstYears = monthlyReportsNewBLL.YearDetailsGet(LocalAuthorityCareID);
                        if (model.lstYears == null || model.lstYears.Count == 0)
                        {
                            model.lstYears = new List<int?>();
                            model.lstYears.Add(DateTime.UtcNow.Year);
                        }
                        model.lstMonthlyReport = monthlyReportsNewBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: null).lstMonthlyReport;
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
        public ActionResult Add(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        MonthlyReporsNewModel model = new MonthlyReporsNewModel();
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        if (1 != 1)
                        {
                            model.monthlyReport = monthlyReportsNewBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID).lstMonthlyReport.FirstOrDefault();
                        }
                        else
                        {
                            model.monthlyReport = new DAL.MonthlyReportsNewGet_Result();
                            model.lstAppointmentAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstAppointmentAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstEducationAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 2 });
                            model.lstEducationAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 2 });
                            model.monthlyReport.CreatedBy = UserSession.userDetails.FullName;
                        }

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, ModuleID, LocalAuthorityCareID).FirstOrDefault(); //ChiragRathod
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        //model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value);
                        model.monthlyReport.ClientName = UserSession.Current.Name;
                        model.monthlyReport.DOB = UserSession.Current.DOB;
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
                var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        MonthlyReporsNewModel model = new MonthlyReporsNewModel();
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        var details = monthlyReportsNewBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID);
                        if (details != null && details.lstMonthlyReport != null && details.lstMonthlyReport.Count() > 0)
                        {
                            //model = new WeeklyReportBLL().Get(data.ID, null);
                            model.monthlyReport = details.lstMonthlyReport.FirstOrDefault();
                            model.lstAppointmentAttendance = details.lstAppointment.Where(c => c.Type == 1).ToList();
                            model.lstEducationAttendance = details.lstAppointment.Where(c => c.Type == 2).ToList();
                            model.statisticBehavioursDetails = behaviourStatisticsBLL.Get(null, null, model.monthlyReport.ID).FirstOrDefault();

                        }
                        else
                        {
                            model.monthlyReport = new DAL.MonthlyReportsNewGet_Result();
                            model.lstAppointmentAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstAppointmentAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstEducationAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 2 });
                            model.lstEducationAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 2 });
                        }
                        if (model.lstAppointmentAttendance == null || model.lstAppointmentAttendance.Count() == 0)
                        {
                            model.lstAppointmentAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstAppointmentAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 1 });

                        }
                        if (model.lstEducationAttendance == null || model.lstEducationAttendance.Count() == 0)
                        {
                            model.lstEducationAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 2 });
                            model.lstEducationAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 2 });
                        }
                        //model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value);
                        model.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID);
                        model.monthlyReport.ClientName = UserSession.Current.Name;
                        model.monthlyReport.DOB = UserSession.Current.DOB;
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value, model.monthlyReport.FromDate, model.monthlyReport.ToDate);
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
        public JsonResult AddUpdate(MonthlyReporsNewModel model)
        {
            int result = 0;
            string message = "";
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                    var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                    model.monthlyReport.LocalAuthorityCareID = model.LocalAuthorityCareID;
                    model.lstAppointment = model.lstAppointmentAttendance.Concat(model.lstEducationAttendance).ToList();
                    if (model.monthlyReport.ID == 0 && model.monthlyReport.NewID == Guid.Empty)
                    {
                        model.monthlyReport.NewID = Guid.NewGuid();
                    }
                    result = monthlyReportsNewBLL.AddUpdate(model, UserSession.userDetails.ID);
                    if (result == -401)
                    {
                        message = "Monthly report already created with this date.please select other dates";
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
        public ActionResult ViewReport(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                var progressionTarget = scope.Resolve<IProgressionTargetsBLL>();
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();



                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {

                    if (LocalAuthorityCareID.HasValue)
                    {
                        MonthlyReporsNewModel model = new MonthlyReporsNewModel();
                        var data = monthlyReportsNewBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID).lstMonthlyReport.FirstOrDefault();
                        if (data != null && data.ID > 0)
                        {
                            model = monthlyReportsNewBLL.Get(UserSession.userDetails.ID, data.ID, null, NewID: null, IsShowActivity: false);
                            model.monthlyReport = model.lstMonthlyReport.FirstOrDefault();
                            model.lstMonthlyAttendanceScore = monthlyReportsNewBLL.MonthlyAttendanceScoreGet(LocalAuthorityCareID.Value, data.ID);
                            model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value, data.FromDate, data.ToDate);
                            model.statisticBehavioursDetails = behaviourStatisticsBLL.Get(null, null, data.ID).FirstOrDefault();
                            model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                            model.monthlyReport.ClientName = UserSession.Current.Name;
                            model.monthlyReport.DOB = UserSession.Current.DOB;
                            model.lstProgressionTargets = progressionTarget.Get(LocalAuthorityCareID.Value);
                            if (UserSession.userDetails.IsGuestUser == true && (model.monthlyReport.IsPublish == null || model.monthlyReport.IsPublish == false))
                            {
                                TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                return RedirectToAction("List", "MonthlyReportNew", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID, viewtype = "view" });
                            }
                            else if (UserSession.FromProfilePage == true && (model.monthlyReport.IsPublish == null || model.monthlyReport.IsPublish == false))
                            {
                                TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                return RedirectToAction("List", "MonthlyReportNew", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID, viewtype = "view" });
                            }
                            else
                            {
                                model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                                return View("view", model);
                            }
                            //return View("view", model);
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
                var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString()))
                {

                    if (LocalAuthorityCareID.HasValue)
                    {
                        var localAuthority = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                        setUserSession(localAuthority);

                        MonthlyReporsNewModel model = new MonthlyReporsNewModel();
                        var data = monthlyReportsNewBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID).lstMonthlyReport.FirstOrDefault();
                        if (data != null && data.ID > 0)
                        {

                            model = monthlyReportsNewBLL.Get(UserSession.userDetails.ID, data.ID, null, NewID: null, IsShowActivity: false);
                            model.monthlyReport = model.lstMonthlyReport.FirstOrDefault();
                            model.lstMonthlyAttendanceScore = monthlyReportsNewBLL.MonthlyAttendanceScoreGet(LocalAuthorityCareID.Value, data.ID);
                            //model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value, data.FromDate, data.ToDate);
                        }
                        else
                        {
                            model.lstAppointment.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstAppointment.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 1 });
                            model.lstAppointment.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 2 });
                            model.lstAppointment.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 2 });
                        }
                        model.monthlyReport.ClientName = UserSession.Current.Name;
                        model.monthlyReport.DOB = UserSession.Current.DOB;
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

        [HttpPost]
        [SessionAuthorize]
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
                    var activityLog = scope.Resolve<IActivityLogBLL>();
                    var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                    var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();


                    var emailtemple = emailTemplatesBLL.Get(null, 14).FirstOrDefault();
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
                        var aliasName = "Monthly Reports";
                        List<MultipleAttachment> attachment = new List<MultipleAttachment>();
                        string MultipleContent = "";
                        string MultipleDate = "";
                        foreach (var data in ModelList)
                        {
                            if (1 == 1)
                            {
                                var weeklyReportDetails = new MonthlyReportsNewGet_Result() { LocalAuthorityCareID = data.LocalAuthorityCareID };
                                if (data.ID > 0)
                                {
                                    var details = monthlyReportsNewBLL.Get(UserSession.userDetails.ID, data.ID, null, NewID: null);
                                    weeklyReportDetails = details.lstMonthlyReport.FirstOrDefault();
                                }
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

                                body = body.Replace("{BullyingOnce}", statisticBehavioursDetails.BullyingOnce.ToString());
                                body = body.Replace("{BullyingMultiple}", statisticBehavioursDetails.BullyingMultiple.ToString());
                                body = body.Replace("{FireSettingOnce}", statisticBehavioursDetails.FireSettingOnce.ToString());
                                body = body.Replace("{FireSettingMutiple}", statisticBehavioursDetails.FireSettingMutiple.ToString());
                                body = body.Replace("{CriminalOnce}", statisticBehavioursDetails.CriminalOnce.ToString());
                                body = body.Replace("{CriminalMultiple}", statisticBehavioursDetails.CriminalMultiple.ToString());
                                body = body.Replace("{PropertyOnce}", statisticBehavioursDetails.PropertyOnce.ToString());
                                body = body.Replace("{PropertyMultiple}", statisticBehavioursDetails.PropertyMultiple.ToString());
                                body = body.Replace("{IndoreOnce}", statisticBehavioursDetails.IndoreOnce.ToString());
                                body = body.Replace("{IndoreMultiple}", statisticBehavioursDetails.IndoreMultiple.ToString());
                                body = body.Replace("{GrugDealingOnce}", statisticBehavioursDetails.GrugDealingOnce.ToString());
                                body = body.Replace("{GrugDealingMultiple}", statisticBehavioursDetails.GrugDealingMultiple.ToString());
                                body = body.Replace("{RacialAbuseonce}", statisticBehavioursDetails.RacialAbuseonce.ToString());
                                body = body.Replace("{RacialAbuseMultiple}", statisticBehavioursDetails.RacialAbuseMultiple.ToString());
                                body = body.Replace("{VerbalAbuseOnce}", statisticBehavioursDetails.VerbalAbuseOnce.ToString());
                                body = body.Replace("{VerbalAbuseMultiple}", statisticBehavioursDetails.VerbalAbuseMultiple.ToString());
                                body = body.Replace("{ArgumentOnce}", statisticBehavioursDetails.ArgumentOnce.ToString());
                                body = body.Replace("{ArgumentMultiple}", statisticBehavioursDetails.ArgumentMultiple.ToString());
                                body = body.Replace("{AssaultOnce}", statisticBehavioursDetails.AssaultOnce.ToString());
                                body = body.Replace("{AssaultMutiple}", statisticBehavioursDetails.AssaultMutiple.ToString());
                                body = body.Replace("{NonCoOperationOnce}", statisticBehavioursDetails.NonCoOperationOnce.ToString());
                                body = body.Replace("{NonCoOperationMutiple}", statisticBehavioursDetails.NonCoOperationMutiple.ToString());
                                body = body.Replace("{UnAthorisedAbsenceOnce}", statisticBehavioursDetails.UnAthorisedAbsenceOnce.ToString());
                                body = body.Replace("{UnAthorisedAbsenceMultiple}", statisticBehavioursDetails.UnAthorisedAbsenceMultiple.ToString());
                                body = body.Replace("{SexulisedOnce}", statisticBehavioursDetails.SexulisedOnce.ToString());
                                body = body.Replace("{SexulisedMultiple}", statisticBehavioursDetails.SexulisedMultiple.ToString());
                                body = body.Replace("{IncitingTerroristOnce}", statisticBehavioursDetails.IncitingTerroristOnce.ToString());
                                body = body.Replace("{IncitingTerroristMultiple}", statisticBehavioursDetails.IncitingTerroristMultiple.ToString());
                                body = body.Replace("{SelfHarmOnce}", statisticBehavioursDetails.SelfHarmOnce.ToString());
                                body = body.Replace("{SelfHarmMultiple}", statisticBehavioursDetails.SelfHarmMultiple.ToString());
                                body = body.Replace("{SuicidalOnce}", statisticBehavioursDetails.SuicidalOnce.ToString());
                                body = body.Replace("{SuicidalMultiple}", statisticBehavioursDetails.SuicidalMultiple.ToString());
                                body = body.Replace("{TheftOnce}", statisticBehavioursDetails.TheftOnce.ToString());
                                body = body.Replace("{TheftMultiple}", statisticBehavioursDetails.TheftMultiple.ToString());
                                body = body.Replace("{DrugSubstanceUseOnce}", statisticBehavioursDetails.DrugSubstanceUseOnce.ToString());
                                body = body.Replace("{DrugSubstanceUseMultiple}", statisticBehavioursDetails.DrugSubstanceUseMultiple.ToString());
                                string url = "";
                                if (weeklyReportDetails.NewID == Guid.Empty)
                                {
                                    subject = "Monthly Report Template";
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", ID = weeklyReportDetails.NewID, LocalAuthorityCareID = weeklyReportDetails.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.MonthlyReport) });
                                }
                                else
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "MonthlyReportNew", new { area = "TeamDashboard", ID = weeklyReportDetails.NewID, LocalAuthorityCareID = weeklyReportDetails.LocalAuthorityCareID });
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
                                    MultipleContent += "<b style='color:red'>Date : </b> " + (weeklyReportDetails.FromDate.HasValue ? weeklyReportDetails.FromDate.Value.ToString("d") : "") + " to " + (weeklyReportDetails.ToDate.HasValue ? weeklyReportDetails.ToDate.Value.ToString("d") : "") + "<br />";
                                    MultipleContent += url + "<br /><br />";
                                }
                                body = body.Replace("{CompanyName}", UserSession.ClientName);
                                subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                                MultipleDate += (weeklyReportDetails.FromDate.HasValue ? weeklyReportDetails.FromDate.Value.ToString("d") : "") + " - " + (weeklyReportDetails.ToDate.HasValue ? weeklyReportDetails.ToDate.Value.ToString("d") : "") + ",";
                                body = body.Replace("{ChildName}", localAuthority.Name);
                                attachment.Add(new MultipleAttachment()
                                {
                                    AttachmentFile = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.MonthlyReport), weeklyReportDetails.LocalAuthorityCareID, weeklyReportDetails.NewID, UserID: UserSession.userDetails.ID),
                                    FileName = (weeklyReportDetails.FromDate.HasValue ? weeklyReportDetails.FromDate.Value.ToString("d") : "") + " - " + (weeklyReportDetails.ToDate.HasValue ? weeklyReportDetails.ToDate.Value.ToString("d") : "") + ".pdf"
                                });
                                //MonthlyReporsNewModel model1 = new MonthlyReporsNewModel();
                                //var data = weeklyReportDetails;
                                //if (data != null && data.ID > 0)
                                //{
                                //    model1 = monthlyReportsNewBLL.Get(data.ID, null, NewID: null);
                                //    model1.monthlyReport = model1.lstMonthlyReport.FirstOrDefault();
                                //    model1.lstMonthlyAttendanceScore = monthlyReportsNewBLL.MonthlyAttendanceScoreGet(data.LocalAuthorityCareID, data.ID);
                                //    //model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value, data.FromDate, data.ToDate);
                                //}
                                //else
                                //{
                                //    model1.lstAppointment.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 1 });
                                //    model1.lstAppointment.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 1 });
                                //    model1.lstAppointment.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 2 });
                                //    model1.lstAppointment.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 2 });
                                //}
                                //model1.LocalAuthorityCareID = data.LocalAuthorityCareID;
                                //model1.statisticBehavioursDetails = new Solaris.BLL.TeamDashboard.BehaviourStatisticsBLL().Get(null, null, data.ID).FirstOrDefault();

                                //var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/MonthlyReportNew/print.cshtml", model1);
                                //attachment = CommonExtensions.ConvertToPdf(html);

                            }

                        }
                        if (body.Contains("{Dates}"))
                        {
                            body = body.Replace("{Dates}", MultipleContent);
                        }
                        subject = subject.Replace("{Dates}", MultipleDate);
                        var serverdetails = mailServerDetails.Get();
                        status = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, aliasName, _attachments: attachment);
                        activityLog.Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: ModelList.FirstOrDefault().LocalAuthorityCareID);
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

        [SessionAuthorize]
        public ActionResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                var result = monthlyReportsNewBLL.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
                }
                return Content(result.ToString());
            }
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
                var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();

                MonthlyReporsNewModel model = new MonthlyReporsNewModel();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        var details = monthlyReportsNewBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID);
                        if (details != null && details.lstMonthlyReport != null && details.lstMonthlyReport.Count() > 0)
                        {
                            //model = new WeeklyReportBLL().Get(data.ID, null);
                            model.monthlyReport = details.lstMonthlyReport.FirstOrDefault();
                            model.lstAppointmentAttendance = details.lstAppointment.Where(c => c.Type == 1).ToList();
                            model.lstEducationAttendance = details.lstAppointment.Where(c => c.Type == 2).ToList();
                            model.statisticBehavioursDetails = behaviourStatisticsBLL.Get(null, null, model.monthlyReport.ID).FirstOrDefault();

                        }
                        model.monthlyReport.ClientName = UserSession.Current.Name;
                        model.monthlyReport.DOB = UserSession.Current.DOB;

                    }
                }
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/MonthlyReportNew/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "MonthlyReport.pdf");
            }
        }

        public ActionResult PrintPDF(Guid? ID, Guid? LocalAuthorityCareID)
        {
            //if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
            if (1 == 1)
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                    var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                    var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                    var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();




                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (LocalAuthorityCareID.HasValue)
                    {
                        MonthlyReporsNewModel model = new MonthlyReporsNewModel();
                        var data = monthlyReportsNewBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID).lstMonthlyReport.FirstOrDefault();
                        if (data != null && data.ID > 0)
                        {
                            model = monthlyReportsNewBLL.Get(UserSession.userDetails.ID, data.ID, null, NewID: null, IsShowActivity: false);
                            model.monthlyReport = model.lstMonthlyReport.FirstOrDefault();
                            model.lstMonthlyAttendanceScore = monthlyReportsNewBLL.MonthlyAttendanceScoreGet(LocalAuthorityCareID.Value, data.ID);
                            model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value, data.FromDate, data.ToDate);
                            model.statisticBehavioursDetails = behaviourStatisticsBLL.Get(null, null, data.ID).FirstOrDefault();
                            model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                            model.monthlyReport.ClientName = UserSession.Current.Name;
                            model.monthlyReport.DOB = UserSession.Current.DOB;
                            model.lstProgressionTargets = progressionTargets.Get(LocalAuthorityCareID.Value);
                            model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                            if (model != null && model.localAuthorityDetails != null && model.localAuthorityDetails.IsEndedPlacement)
                                UserSession.Current.IsEndedPlacement = true;
                            return View("view", model);

                            //return View("view", model);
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

            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }


        public ActionResult PrintAdd(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                Session["ClientLogo"] = logo;

                if (LocalAuthorityCareID.HasValue)
                {
                    MonthlyReporsNewModel model = new MonthlyReporsNewModel();
                    model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                    if (1 != 1)
                    {
                        model.monthlyReport = monthlyReportsNewBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, NewID: ID).lstMonthlyReport.FirstOrDefault();
                    }
                    else
                    {
                        model.monthlyReport = new DAL.MonthlyReportsNewGet_Result();
                        model.lstAppointmentAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 1 });
                        model.lstAppointmentAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 1 });
                        model.lstEducationAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 2 });
                        model.lstEducationAttendance.Add(new DAL.MonthlyReportsNewAttandanceDetailsGet_Result() { Type = 2 });
                    }

                    var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                    var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, ModuleID, LocalAuthorityCareID).FirstOrDefault(); //ChiragRathod
                    if (userDetails != null)
                    {
                        model.IsPublish = userDetails.IsPublish;
                    }
                    //model.lstRelaventDailyLogs = dailyLogBLL.GetReleventToWeeklyReport(LocalAuthorityCareID.Value);
                    var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                    if (localAuthorityDetails != null)
                    {
                        model.monthlyReport.ClientName = localAuthorityDetails.Name;
                        model.monthlyReport.DOB = localAuthorityDetails.DateOfBirth;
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