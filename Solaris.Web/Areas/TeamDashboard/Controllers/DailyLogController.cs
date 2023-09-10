using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.Modal.Models;
using Solaris.BLL;
using Solaris.Web.Helpers;
using Solaris.Web.Extension;
using System.Drawing;
using System.IO;
using Solaris.BLL.TeamDashboard;
using Solaris.Web.Models;
using System.Threading.Tasks;
using Solaris.BLL.Admin;
using Solaris.Common;
using Solaris.BLL.Account;
using Autofac;

namespace Solaris.Web.Areas.TeamDashboard.Controllers
{
    public class DailyLogController : Controller
    {
        private int ModuleID = 2;
        // GET: TeamDashboard/DailyLog
        [SessionAuthorize]
        public ActionResult Add(Guid? LocalAuthorityCareID, int? ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                if (LocalAuthorityCareID.HasValue)
                {
                    var model = new DailyLogAddModel();
                    var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                    model.Logo = localAuthorityDetails.Logo;
                    model.Photo = localAuthorityDetails.Photo;
                    model.Name = localAuthorityDetails.Name;
                    if (ID.HasValue)
                        model.dailyLog = dailyLogBLL.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID, DateTime.UtcNow).FirstOrDefault();
                    else
                        model.dailyLog.LocalAuthorityCareID = LocalAuthorityCareID.Value;

                    var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 2).FirstOrDefault();
                    if (userDetails != null)
                    {
                        model.IsPublish = userDetails.IsPublish;
                    }
                    return View(model);

                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }
        }

        [HttpPost]
        //[SessionAuthorize]
        public ActionResult Add(DailyLogAddModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                try
                {
                    model.dailyLog.LogDate = DateTime.Now;
                    var result = dailyLogBLL.AddUpdate(model.dailyLog, UserSession.userDetails.ID);
                }
                catch (Exception ex)
                {

                }
                return RedirectToAction("ViewLog", new { LocalAuthorityCareID = model.dailyLog.LocalAuthorityCareID });
            }
        }

        [HttpPost]
        [SessionAuthorize]
        public JsonResult Update(DailyLogAddModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();

                bool status = false;
                var html = "";
                var result = 0;
                try
                {
                    model.dailyLog.LogDate = DateTime.Now;
                    result = dailyLogBLL.AddUpdate(model.dailyLog, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        status = true;
                        DailyLogAddModel ViewModel = new DailyLogAddModel();
                        ViewModel.lstDailyLog = dailyLogBLL.Get(UserSession.userDetails.ID, null, model.dailyLog.LocalAuthorityCareID, model.searchDate);
                        ViewModel.LocalAuthorityCareID = model.dailyLog.LocalAuthorityCareID;
                        var appointments = appointmentsBLL.Get(UserSession.userDetails.ID, null, model.dailyLog.LocalAuthorityCareID, date: model.dailyLog.LogDate, IsShowActivity: false);
                        if (appointments != null && appointments.Where(c => c.Type == 1).Count() > 0)
                        {
                            ViewModel.IsCurrentAppointments = true;
                            ViewModel.AppintmentID = appointments.FirstOrDefault().ID;
                        }
                        var logs = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, null, ViewModel.LocalAuthorityCareID, date: DateTime.Now.Date, IsShowActivity: false);
                        if (logs != null && logs.Any())
                        {
                            ViewModel.IsCurrentMissingLog = true;
                            ViewModel.MissingLogID = logs.FirstOrDefault().ID;
                        }
                        html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/DailyLog/_View.cshtml", ViewModel);
                    }

                }
                catch (Exception ex)
                {

                }
                return Json(new { status = status, html = html, ID = result }, JsonRequestBehavior.AllowGet);
            }
        }

        [SessionAuthorize]
        public ActionResult ViewLog(Guid? LocalAuthorityCareID, string LogDate = null)
        {
            DateTime? date = string.IsNullOrEmpty(LogDate) ? DateTime.UtcNow : DateTime.Parse(LogDate);
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var incidentReportBll = scope.Resolve<IIncidentReportBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();



                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        DailyLogAddModel model = new DailyLogAddModel();
                        var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        if (localAuthorityDetails != null)
                        {
                            model.Logo = localAuthorityDetails.Logo;
                            model.Photo = localAuthorityDetails.Photo;
                            model.Name = localAuthorityDetails.Name;
                            model.UnitName = localAuthorityDetails.UnitName;
                            var incidentDetails = incidentReportBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, IsShowActivity: false).FirstOrDefault(); //ChiragRathod
                            if (incidentDetails != null)
                                model.StaffOnDuty = incidentDetails.StaffOnDuty;
                            else
                                model.StaffOnDuty = "-";
                            model.lstDailyLog = dailyLogBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, date);
                            //if (model.lstDailyLog == null || !model.lstDailyLog.Any())
                            //{
                            //    model.lstDailyLog = new List<DAL.DailyLogsGet_Result>();
                            //    model.lstDailyLog.Add(new DAL.DailyLogsGet_Result()
                            //    {
                            //        ID = -1,
                            //        CreatedDate = DateTime.Now,
                            //        Description = "Auto generated log",
                            //        LogDate = DateTime.Now,
                            //        LogName = "Auto generated log"

                            //    });
                            //}
                            model.LocalAuthorityCareID = LocalAuthorityCareID;
                            model.logDate = date.Value.ToString("d");
                            var appointments = appointmentsBLL.GetForAlerts(UserSession.userDetails.ID, null, LocalAuthorityCareID, AppType: 1, StartDate: date.Value.AddHours(-12), EndDate: date.Value.AddHours(24));
                            if (appointments != null && appointments.Any())
                            {
                                model.IsCurrentAppointments = true;
                                model.AppintmentID = appointments.FirstOrDefault().ID;
                            }
                            var logs = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, date: (date.HasValue ? date.Value.Date : date.Value.Date), IsShowActivity: false);
                            if (logs != null && logs.Any())
                            {
                                model.IsCurrentMissingLog = true;
                                model.MissingLogID = logs.FirstOrDefault().ID;
                            }
                            model.LocalAuthorityDetails = localAuthorityDetails;
                            return View("View", model);
                        }
                    }
                    return RedirectToAction("Index", "Home", new { area = "" });
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                    return RedirectToAction("Index", "Home", new { area = "" });
                }
            }
        }

        [SessionAuthorize]
        public ActionResult GetLogs(Guid localAuthorityCareID, string logDate)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();

                var dailyLogDate = Convert.ToDateTime(logDate);
                DailyLogAddModel ViewModel = new DailyLogAddModel();
                ViewModel.lstDailyLog = dailyLogBLL.Get(UserSession.userDetails.ID, null, localAuthorityCareID, dailyLogDate);
                //if (ViewModel.lstDailyLog == null || !ViewModel.lstDailyLog.Any())
                //{
                //    ViewModel.lstDailyLog = new List<DAL.DailyLogsGet_Result>();
                //    ViewModel.lstDailyLog.Add(new DAL.DailyLogsGet_Result()
                //    {
                //        ID = -1,
                //        CreatedDate = DateTime.Now,
                //        Description = "Auto generated log",
                //        LogDate = DateTime.Now,
                //        LogName = "Auto generated log"

                //    });
                //}
                ViewModel.LocalAuthorityCareID = localAuthorityCareID;
                var sdate = dailyLogDate.Add(DateTime.UtcNow.TimeOfDay);
                var appointments = appointmentsBLL.GetForAlerts(UserSession.userDetails.ID, null, localAuthorityCareID, AppType: 1, StartDate: sdate.AddHours(-12), EndDate: sdate.AddHours(2));
                if (appointments != null && appointments.Any())
                {
                    ViewModel.AppintmentID = appointments.FirstOrDefault().ID;
                    ViewModel.IsCurrentAppointments = true;
                }
                var logs = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, null, localAuthorityCareID, date: dailyLogDate);
                if (logs != null && logs.Any())
                {
                    ViewModel.IsCurrentMissingLog = true;
                    ViewModel.MissingLogID = logs.FirstOrDefault().ID;
                }
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/DailyLog/_View.cshtml", ViewModel);
                return Json(new { status = true, html = html }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        [SessionAuthorize]
        public async Task<bool> SendLog(DailyLogAddModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();



                var emailtemple = emailTemplateBLL.Get(null, 2).FirstOrDefault();
                if (emailtemple.Active == true)
                {
                    var to = model.ToEmail;
                    var cc = emailtemple.To;
                    var body = emailtemple.Body;
                    var subject = emailtemple.Subject;
                    var localAuthority = UserSession.Current;
                    List<MultipleAttachment> attachment = new List<MultipleAttachment>();
                    string MultipleContent = "";
                    string MultipleDate = "";
                    if (!model.IsDaySearch || 1 == 1)
                    {

                        var logs = dailyLogBLL.Get(UserSession.userDetails.ID, null, model.LocalAuthorityCareID, (string.IsNullOrEmpty(model.logDate) ? (DateTime?)DateTime.Now : Convert.ToDateTime(model.logDate))).FirstOrDefault(); //model.ID
                        var localAuthorityName = localAuthorityCareListBll.Get(null, null, null, model.LocalAuthorityCareID).FirstOrDefault().Name;
                        body = body.Replace("{Name}", localAuthorityName);
                        body = body.Replace("{ChildName}", localAuthorityName);
                        body = body.Replace("{StaffOnDuty}", logs.StaffOnDuty);
                        body = body.Replace("{TimeStamp}", logs.LogDate.Value.ToString("HH:mm"));
                        body = body.Replace("{LogDate}", logs.LogDate.Value.ToString("d"));
                        body = body.Replace("{IsRelevent}", Convert.ToString(logs.IsRelevent));
                        body = body.Replace("{Description}", logs.Description);
                        string url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("ViewLog", "DailyLog", new { area = "TeamDashboard", localAuthorityCareID = model.LocalAuthorityCareID, LogDate = (string.IsNullOrEmpty(model.logDate) ? DateTime.Now.ToString("d") : model.logDate) });
                        body = body.Replace("{ReportLink}", url);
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
                            var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                            var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                            logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                            var strUrl = System.Configuration.ConfigurationManager.AppSettings["Url"] + "/Content/Images/ClientLogo/" + logo;
                            //strUrl += "/content/images/LocalAuthorityPhoto/wayneta.jpg";
                            body = body.Replace("{CompanyLogo}", "<img src='" + strUrl + "' style ='height:75px;' alt='' />");

                        }
                        if (body.Contains("{Dates}"))
                        {
                            MultipleContent += "<b style='color:red'>Date : </b> " + (logs.LogDate.HasValue ? logs.LogDate.Value.ToString("d") : "") + "<br />";
                            MultipleContent += url + "<br /><br />";
                        }
                        body = body.Replace("{ChildName}", localAuthority.Name);
                        body = body.Replace("{CompanyName}", UserSession.ClientName);
                        subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                        MultipleDate += (logs.LogDate.HasValue ? logs.LogDate.Value.ToString("d") : "");
                        attachment.Add(new MultipleAttachment()
                        {
                            AttachmentFile = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.DailyLog), model.LocalAuthorityCareID.Value, LogDate: logs.LogDate, UserID: UserSession.userDetails.ID),
                            FileName = (logs.LogDate.HasValue ? logs.LogDate.Value.ToString("d") : "") + ".pdf"
                        });
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(model.logDate))
                        {
                            model.logDate = DateTime.UtcNow.ToString();
                        }
                        var logs = dailyLogBLL.Get(UserSession.userDetails.ID, null, model.LocalAuthorityCareID, Convert.ToDateTime(model.logDate));
                        var emailBody = "";
                        if (logs != null && logs.Count() > 0)
                        {
                            var localAuthorityName = localAuthorityCareListBll.Get(null, null, null, model.LocalAuthorityCareID).FirstOrDefault().Name;
                            foreach (var log in logs)
                            {
                                string ebody = body;
                                ebody = ebody.Replace("{Name}", localAuthorityName);
                                ebody = ebody.Replace("{ChildName}", localAuthorityName);
                                ebody = ebody.Replace("{StaffOnDuty}", log.StaffOnDuty);
                                ebody = ebody.Replace("{TimeStamp}", log.LogDate.Value.ToString("HH:mm"));
                                ebody = ebody.Replace("{LogDate}", log.LogDate.Value.ToString("d"));
                                ebody = ebody.Replace("{IsRelevent}", Convert.ToString(log.IsRelevent));
                                ebody = ebody.Replace("{Description}", log.Description);
                                string url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("ViewLog", "DailyLog", new { area = "TeamDashboard", localAuthorityCareID = model.LocalAuthorityCareID });
                                ebody = ebody.Replace("{ReportLink}", url);
                                if (ebody.Contains("{Photo}"))
                                {
                                    var strUrl = System.Configuration.ConfigurationManager.AppSettings["Url"];
                                    strUrl += "/content/images/LocalAuthorityPhoto/" + localAuthority.Photo;
                                    //strUrl += "/content/images/LocalAuthorityPhoto/wayneta.jpg";
                                    ebody = ebody.Replace("{Photo}", "<div style='width:150px;height:150px;;border:solid black 1px;'><img src='" + strUrl + "' style ='height:100%;width:100%;' alt=''></div>");
                                }
                                if (ebody.Contains("{Logo}"))
                                {
                                    var strUrl = System.Configuration.ConfigurationManager.AppSettings["Url"];
                                    strUrl += "/content/images/LocalAuthorityLogo/" + localAuthority.Logo;
                                    //strUrl += "/content/images/LocalAuthorityPhoto/wayneta.jpg";
                                    ebody = ebody.Replace("{Logo}", "<img src='" + strUrl + "' style ='height:75px;' alt='' />");
                                }
                                emailBody += ebody;
                            }
                            body = emailBody;
                        }
                    }
                    if (body.Contains("{Dates}"))
                    {
                        body = body.Replace("{Dates}", MultipleContent);
                    }
                    var activityLog = scope.Resolve<IActivityLogBLL>();
                    subject = subject.Replace("{Dates}", MultipleDate);
                    var serverdetails = mailServerDetails.Get();
                    var result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Daily Logs", _attachments: attachment);
                    activityLog.Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: model.LocalAuthorityCareID);
                    return result;
                }
                return false;
            }
        }

        [SessionAuthorize]
        public ActionResult PrintLog(Guid LocalAuthorityCareID, string logDate)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    DateTime date = DateTime.Parse(logDate);
                    DailyLogAddModel ViewModel = new DailyLogAddModel();
                    var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                    ViewModel.Logo = localAuthorityDetails.Logo;
                    ViewModel.Photo = localAuthorityDetails.Photo;
                    ViewModel.Name = localAuthorityDetails.Name;
                    ViewModel.UnitName = localAuthorityDetails.UnitName;
                    ViewModel.lstDailyLog = dailyLogBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, date);
                    ViewModel.LocalAuthorityCareID = LocalAuthorityCareID;
                    ViewModel.IsPrint = true;
                    ViewModel.logDate = logDate;
                    return View(ViewModel);
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                    return RedirectToAction("Index", "Home", new { area = "" });
                }
            }
            //var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/DailyLog/_View.cshtml", ViewModel);

            //return PartialView("~/Areas/TeamDashboard/Views/DailyLog/_View.cshtml", ViewModel);
        }

        [SessionAuthorize]
        public ActionResult DownloadFile(Guid LocalAuthorityCareID, string logDate)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                DailyLogAddModel ViewModel = new DailyLogAddModel();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    DateTime date = DateTime.Parse(logDate);

                    var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                    ViewModel.Logo = localAuthorityDetails.Logo;
                    ViewModel.Photo = localAuthorityDetails.Photo;
                    ViewModel.Name = localAuthorityDetails.Name;
                    ViewModel.UnitName = localAuthorityDetails.UnitName;
                    ViewModel.lstDailyLog = dailyLogBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, date);
                    ViewModel.LocalAuthorityCareID = LocalAuthorityCareID;
                    ViewModel.IsPrint = true;
                    ViewModel.logDate = logDate;
                }
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/DailyLog/_PrintPDF.cshtml", ViewModel);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "DailyLog.pdf");
            }
        }

        [HttpPost]
        [SessionAuthorize]
        public JsonResult UpdateContent(DailyLogAddModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                bool status = false;
                string message = "";
                try
                {
                    var result = dailyLogBLL.AddReturnContent(model.dailyLog.ID, model.dailyLog.LocalAuthorityCareID, model.dailyLog.ReturnContent);
                    if (result > 0)
                    {
                        status = true;
                        message = Resources.Resources.SavedSucessfully;
                    }
                }
                catch (Exception ex)
                {
                    status = false;
                    message = ex.Message;
                }
                return Json(new { status = status, message = message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult PrintPDF(Guid? LocalAuthorityCareID, DateTime? LogDate)
        {
            //if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
            if (1 == 1)
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var appointmentBLL = scope.Resolve<IAppointmentsBLL>();
                    var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();
                    var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                    var incidentReportBll = scope.Resolve<IIncidentReportBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();




                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (LocalAuthorityCareID.HasValue)
                    {
                        DailyLogAddModel model = new DailyLogAddModel();
                        var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        if (localAuthorityDetails != null)
                        {
                            if (localAuthorityDetails.IsEndedPlacement)
                                UserSession.Current.IsEndedPlacement = true;
                            model.Logo = localAuthorityDetails.Logo;
                            model.Photo = localAuthorityDetails.Photo;
                            model.Name = localAuthorityDetails.Name;
                            model.UnitName = localAuthorityDetails.UnitName;
                            var incidentDetails = incidentReportBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID).FirstOrDefault(); //ChiragRathod
                            if (incidentDetails != null)
                                model.StaffOnDuty = incidentDetails.StaffOnDuty;
                            else
                                model.StaffOnDuty = "-";
                            model.lstDailyLog = dailyLogBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, (LogDate.HasValue ? LogDate.Value : DateTime.Now));
                            //if (model.lstDailyLog == null || !model.lstDailyLog.Any())
                            //{
                            //    model.lstDailyLog = new List<DAL.DailyLogsGet_Result>();
                            //    model.lstDailyLog.Add(new DAL.DailyLogsGet_Result()
                            //    {
                            //        ID = -1,
                            //        CreatedDate = DateTime.Now,
                            //        Description = "Auto generated log",
                            //        LogDate = DateTime.Now,
                            //        LogName = "Auto generated log"

                            //    });
                            //}
                            model.LocalAuthorityCareID = LocalAuthorityCareID;
                            model.logDate = LogDate.HasValue ? LogDate.Value.ToString("d") : DateTime.Now.ToString("d");
                            var appointments = appointmentBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, date: DateTime.Now);
                            if (appointments != null && appointments.Where(c => c.Type == 1).Count() > 0)
                            {
                                model.IsCurrentAppointments = true;
                                model.AppintmentID = appointments.FirstOrDefault().ID;
                            }
                            var logs = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, date: DateTime.Now.Date);
                            if (logs != null && logs.Any())
                            {
                                model.IsCurrentMissingLog = true;
                                model.MissingLogID = logs.FirstOrDefault().ID;
                            }
                            return View("View", model);
                        }
                    }
                    return RedirectToAction("Index", "Home", new { area = "" });
                }

            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        public JsonResult UpdatePrimaryOutcomes(Guid LocalAuthorityCareID, string UpdateTypes, int UpdatedValue)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                bool status = false; string message = "";
                var html = "";
                var result = 0;
                try
                {
                    result = localAuthorityCareListBll.UpdatePrimaryOutcomes(LocalAuthorityCareID, UpdateTypes, UpdatedValue);
                    if (result > 0)
                    {
                        status = true;
                        message = "Primary outcomes updated successfull!";
                    }
                }
                catch (Exception ex)
                {
                    status = false;
                    message = ex.Message;
                }
                return Json(new { status = status, message = message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}