using Autofac;
using Solaris.BLL;
using Solaris.BLL.Account;
using Solaris.BLL.TeamDashboard;
using Solaris.Common;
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
    public class MonthlyReportController : Controller
    {
        private int ModuleID = 9;
        // GET: TeamDashboard/MonthlyReport
        [SessionAuthorize]
        public ActionResult Add(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var monthlyReportBLL = scope.Resolve<IMonthyReportBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                //if ((ID > 0 && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID))
                if ((ID != null && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        MonthlyReportViewModels model = new MonthlyReportViewModels();
                        //model.name = new LocalAuthorityCareListBLL().Get(null, null, null, LocalAuthorityCareID).FirstOrDefault().Name;
                        model.name = UserSession.Current.Name;
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        //if (ID > 0)
                        if (ID != null)
                        {
                            model.monthlyReportDetails = monthlyReportBLL.Get(ID, LocalAuthorityCareID).FirstOrDefault();
                            if (model.monthlyReportDetails == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }

                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, ModuleID).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }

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

        [HttpPost]
        //[SessionAuthorize]
        public ActionResult Add(MonthlyReportViewModels model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var monthlyReportBLL = scope.Resolve<IMonthyReportBLL>();
                try
                {
                    if (model.monthlyReportDetails.ID == null)
                    {
                        model.monthlyReportDetails.ID = Guid.NewGuid();
                    }
                    model.monthlyReportDetails.LocalAuthorityCareID = model.LocalAuthorityCareID;
                    var result = monthlyReportBLL.AddUpdate(model.monthlyReportDetails);
                    if (result > 0)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        return RedirectToAction("List", new { LocalAuthorityCareID = model.LocalAuthorityCareID });
                    }
                    else if (result == -401)
                    {
                        TempData["ErrorMsg"] = Resources.Resources.PreviousRecordNotCompleted;
                    }
                }
                catch (Exception ex)
                {

                }
                return RedirectToAction("Add", new { LocalAuthorityCareID = model.LocalAuthorityCareID });
            }
        }

        [SessionAuthorize]
        public ActionResult ViewReport(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var monthlyReportBLL = scope.Resolve<IMonthyReportBLL>();
                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))  //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue && ID.HasValue)
                    {
                        MonthlyReportViewModels model = new MonthlyReportViewModels();
                        model.monthlyReportDetails = monthlyReportBLL.Get(ID, LocalAuthorityCareID).FirstOrDefault();
                        if (model.monthlyReportDetails != null)
                        {
                            model.lstMonthlyProgression = monthlyReportBLL.GetMontlyProgressionDetails(LocalAuthorityCareID.Value, model.monthlyReportDetails.Month, model.monthlyReportDetails.Year).FirstOrDefault(); //ChiragRathod
                            model.lstMonthAttendanceProgression = monthlyReportBLL.GetMontlyAttendanceProgressionDetails(LocalAuthorityCareID.Value, model.monthlyReportDetails.Month, model.monthlyReportDetails.Year); //ChiragRathod
                            model.lstProgressionTarget = progressionTargets.Get(LocalAuthorityCareID.Value); //ChiragRathod
                            if (model.lstMonthAttendanceProgression == null || model.lstMonthAttendanceProgression.Count == 0)
                            {
                                model.lstMonthAttendanceProgression = new List<DAL.GetMonthlyAttendanceProgressionDetails_Result>();
                                model.lstMonthAttendanceProgression.Add(new DAL.GetMonthlyAttendanceProgressionDetails_Result { Score = 0, AttendanceType = 1 });
                                model.lstMonthAttendanceProgression.Add(new DAL.GetMonthlyAttendanceProgressionDetails_Result { Score = 0, AttendanceType = 2 });
                            }
                            else if (model.lstMonthAttendanceProgression.Count == 1)
                            {
                                int attendanceType = model.lstMonthAttendanceProgression.FirstOrDefault().AttendanceType == 1 ? 2 : 1;
                                model.lstMonthAttendanceProgression.Add(new DAL.GetMonthlyAttendanceProgressionDetails_Result { Score = 0, AttendanceType = attendanceType });
                            }

                        }
                        else
                        {
                            return RedirectToAction("Index", "Home", new { area = "" });
                        }

                        if (model.lstProgressionTarget == null || model.lstProgressionTarget.Count() == 0)
                        {
                            model.lstProgressionTarget = new List<DAL.ProgressionTargetsGet_Result>();
                            TempData["WarningMsg"] = "No progression target are available.Please insert progression target first";
                            return RedirectToAction("List", new { LocalAuthorityCareID = LocalAuthorityCareID });
                        }
                        if (model.lstMonthlyProgression == null)
                        {
                            TempData["WarningMsg"] = "No any weekly details found for this month";
                            model.lstMonthlyProgression = new DAL.GetMonthlyProgressionDetails_Result();
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        return View("view", model);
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
                var monthlyReportBLL = scope.Resolve<IMonthyReportBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))  //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        MonthlyReportViewModels model = new MonthlyReportViewModels();
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;

                        model.lstMonthlyReportDetails = monthlyReportBLL.Get(null, LocalAuthorityCareID);
                        model.type = viewtype;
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
        public ActionResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var monthlyReportBLL = scope.Resolve<IMonthyReportBLL>();
                var result = monthlyReportBLL.Delete(ID, UserSession.Current.LocalAuthorityCareID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = "Report deleted successfully!";
                }
                return Content(result.ToString());
            }
        }

        [SessionAuthorize]
        public ActionResult Print(Guid? ID, Guid? LocalAuthorityCareID,string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var monthlyReportBLL = scope.Resolve<IMonthyReportBLL>();
                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                MonthlyReportViewModels model = new MonthlyReportViewModels();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))  //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue && ID.HasValue)
                    {

                        model.monthlyReportDetails = monthlyReportBLL.Get(ID, LocalAuthorityCareID).FirstOrDefault();
                        if (model.monthlyReportDetails != null)
                        {
                            model.lstMonthlyProgression = monthlyReportBLL.GetMontlyProgressionDetails(LocalAuthorityCareID.Value, model.monthlyReportDetails.Month, model.monthlyReportDetails.Year).FirstOrDefault(); //ChiragRathod
                            model.lstMonthAttendanceProgression = monthlyReportBLL.GetMontlyAttendanceProgressionDetails(LocalAuthorityCareID.Value, model.monthlyReportDetails.Month, model.monthlyReportDetails.Year); //ChiragRathod
                            model.lstProgressionTarget = progressionTargets.Get(LocalAuthorityCareID.Value); //ChiragRathod
                            if (model.lstMonthAttendanceProgression == null || model.lstMonthAttendanceProgression.Count == 0)
                            {
                                model.lstMonthAttendanceProgression = new List<DAL.GetMonthlyAttendanceProgressionDetails_Result>();
                                model.lstMonthAttendanceProgression.Add(new DAL.GetMonthlyAttendanceProgressionDetails_Result { Score = 0, AttendanceType = 1 });
                                model.lstMonthAttendanceProgression.Add(new DAL.GetMonthlyAttendanceProgressionDetails_Result { Score = 0, AttendanceType = 2 });
                            }
                            else if (model.lstMonthAttendanceProgression.Count == 1)
                            {
                                int attendanceType = model.lstMonthAttendanceProgression.FirstOrDefault().AttendanceType == 1 ? 2 : 1;
                                model.lstMonthAttendanceProgression.Add(new DAL.GetMonthlyAttendanceProgressionDetails_Result { Score = 0, AttendanceType = attendanceType });
                            }

                        }
                        if (model.lstProgressionTarget == null || model.lstProgressionTarget.Count() == 0)
                        {
                            model.lstProgressionTarget = new List<DAL.ProgressionTargetsGet_Result>();
                        }
                        if (model.lstMonthlyProgression == null)
                        {
                            model.lstMonthlyProgression = new DAL.GetMonthlyProgressionDetails_Result();
                        }
                        model.type = viewType;
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                    }
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                }
                return View(model);
            }
        }

        [HttpPost]
        [SessionAuthorize]
        public bool SendReport(EmailSendModel model)
        {
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                    var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                    var monthlyReportBLL = scope.Resolve<IMonthyReportBLL>();
                    var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();

                    var emailtemple = emailTemplateBLL.Get(null, 14).FirstOrDefault();
                    if (emailtemple.Active == true)
                    {
                        var to = model.ToEmail;
                        var cc = emailtemple.To;
                        var body = emailtemple.Body;
                        byte[] attachment = null;
                        if (1 == 1)
                        {
                            var details = monthlyReportBLL.Get(model.NewID, null).FirstOrDefault();

                            body = body.Replace("{CreatedBy}", details.CreatedBy);
                            body = body.Replace("{Year}", details.Year.ToString());
                            body = body.Replace("{Month}", details.Month.ToString());
                            body = body.Replace("{Overview}", details.Overview);
                            body = body.Replace("{Achievements}", details.Achievements);
                            body = body.Replace("{SkillInNeedOfSupport}", details.SkillInNeedOfSupport);
                            body = body.Replace("{PlanedActionForImprovements}", details.PlanedActionForImprovements);
                            body = body.Replace("{ReportDueDate}", details.ReportDueDate.HasValue ? details.ReportDueDate.Value.ToString("d") : "");


                            string url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "MonthlyReport", new { area = "TeamDashboard", ID = details.ID, LocalAuthorityCareID = details.LocalAuthorityCareID });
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
                            body = body.Replace("{ChildName}", localAuthority.Name);

                            var model1 = new MonthlyReportViewModels();
                            if (model.ID > 0)
                            {
                                model1.monthlyReportDetails = details;
                            }
                            if (model1.monthlyReportDetails != null)
                            {
                                model1.lstMonthlyProgression = monthlyReportBLL.GetMontlyProgressionDetails(UserSession.Current.NewID, model1.monthlyReportDetails.Month, model1.monthlyReportDetails.Year).FirstOrDefault(); //ChiragRathod
                                model1.lstMonthAttendanceProgression = monthlyReportBLL.GetMontlyAttendanceProgressionDetails(UserSession.Current.NewID, model1.monthlyReportDetails.Month, model1.monthlyReportDetails.Year); //ChiragRathod
                                model1.lstProgressionTarget = progressionTargets.Get(UserSession.Current.NewID); //ChiragRathod
                                if (model1.lstMonthAttendanceProgression == null || model1.lstMonthAttendanceProgression.Count == 0)
                                {
                                    model1.lstMonthAttendanceProgression = new List<DAL.GetMonthlyAttendanceProgressionDetails_Result>();
                                    model1.lstMonthAttendanceProgression.Add(new DAL.GetMonthlyAttendanceProgressionDetails_Result { Score = 0, AttendanceType = 1 });
                                    model1.lstMonthAttendanceProgression.Add(new DAL.GetMonthlyAttendanceProgressionDetails_Result { Score = 0, AttendanceType = 2 });
                                }
                                else if (model1.lstMonthAttendanceProgression.Count == 1)
                                {
                                    int attendanceType = model1.lstMonthAttendanceProgression.FirstOrDefault().AttendanceType == 1 ? 2 : 1;
                                    model1.lstMonthAttendanceProgression.Add(new DAL.GetMonthlyAttendanceProgressionDetails_Result { Score = 0, AttendanceType = attendanceType });
                                }

                            }
                            if (model1.lstProgressionTarget == null || model1.lstProgressionTarget.Count() == 0)
                            {
                                model1.lstProgressionTarget = new List<DAL.ProgressionTargetsGet_Result>();
                            }
                            if (model1.lstMonthlyProgression == null)
                            {
                                model1.lstMonthlyProgression = new DAL.GetMonthlyProgressionDetails_Result();
                            }
                            var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/MonthlyReport/print.cshtml", model1);
                            attachment = CommonExtensions.ConvertToPdf(html);
                        }
                        var serverdetails = mailServerDetails.Get();
                        return common.SentMail(serverdetails.ReplyToAddress, to, cc, emailtemple.Subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, serverdetails.AliasName, attachment: attachment);
                    }
                }
            }
            catch (Exception ex)
            { }
            return false;
        }


        public ActionResult PrintPDF(Guid? ID, Guid? LocalAuthorityCareID)
        {
            //if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))  //ChiragRathod
            if(1==1)
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var monthlyReportBLL = scope.Resolve<IMonthyReportBLL>();
                    var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();

                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (LocalAuthorityCareID.HasValue && ID.HasValue)
                    {
                        MonthlyReportViewModels model = new MonthlyReportViewModels();
                        model.monthlyReportDetails = monthlyReportBLL.Get(ID, LocalAuthorityCareID).FirstOrDefault();
                        if (model.monthlyReportDetails != null)
                        {
                            model.lstMonthlyProgression = monthlyReportBLL.GetMontlyProgressionDetails(LocalAuthorityCareID.Value, model.monthlyReportDetails.Month, model.monthlyReportDetails.Year).FirstOrDefault(); //ChiragRathod
                            model.lstMonthAttendanceProgression = monthlyReportBLL.GetMontlyAttendanceProgressionDetails(LocalAuthorityCareID.Value, model.monthlyReportDetails.Month, model.monthlyReportDetails.Year); //ChiragRathod
                            model.lstProgressionTarget = progressionTargets.Get(LocalAuthorityCareID.Value); //ChiragRathod
                            if (model.lstMonthAttendanceProgression == null || model.lstMonthAttendanceProgression.Count == 0)
                            {
                                model.lstMonthAttendanceProgression = new List<DAL.GetMonthlyAttendanceProgressionDetails_Result>();
                                model.lstMonthAttendanceProgression.Add(new DAL.GetMonthlyAttendanceProgressionDetails_Result { Score = 0, AttendanceType = 1 });
                                model.lstMonthAttendanceProgression.Add(new DAL.GetMonthlyAttendanceProgressionDetails_Result { Score = 0, AttendanceType = 2 });
                            }
                            else if (model.lstMonthAttendanceProgression.Count == 1)
                            {
                                int attendanceType = model.lstMonthAttendanceProgression.FirstOrDefault().AttendanceType == 1 ? 2 : 1;
                                model.lstMonthAttendanceProgression.Add(new DAL.GetMonthlyAttendanceProgressionDetails_Result { Score = 0, AttendanceType = attendanceType });
                            }

                        }
                        else
                        {
                            return RedirectToAction("Index", "Home", new { area = "" });
                        }

                        if (model.lstProgressionTarget == null || model.lstProgressionTarget.Count() == 0)
                        {
                            model.lstProgressionTarget = new List<DAL.ProgressionTargetsGet_Result>();
                            TempData["WarningMsg"] = "No progression target are available.Please insert progression target first";
                            return RedirectToAction("List", new { LocalAuthorityCareID = LocalAuthorityCareID });
                        }
                        if (model.lstMonthlyProgression == null)
                        {
                            TempData["WarningMsg"] = "No any weekly details found for this month";
                            model.lstMonthlyProgression = new DAL.GetMonthlyProgressionDetails_Result();
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        return View("view", model);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home", new { area = "" });
                    }
                }
                   
            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }
    }
}