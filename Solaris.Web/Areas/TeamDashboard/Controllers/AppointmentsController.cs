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
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Solaris.Web.Areas.TeamDashboard.Controllers
{

    public class AppointmentsController : Controller
    {
        private int ModuleID = 27;
        // GET: TeamDashboard/Appointments
        public ActionResult List(Guid LocalAuthorityCareID, string viewType, bool ISAll = false)
        {
            AppointmentAddModel model = new AppointmentAddModel();
            model.LocalAuthorityCareID = LocalAuthorityCareID;
            model.type = viewType;
            model.IsAll = ISAll;
            return View(model);
        }

        public ActionResult YearList(Guid LocalAuthorityCareID, int Year)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                AppointmentAddModel model = new AppointmentAddModel();
                model.Year = Year;
                model.LocalAuthorityCareID = LocalAuthorityCareID;
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))
                {
                    model.AppointmentList = appointmentsBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, year: Year);
                    model.LstMonths.Add(new KeyValueClass { Key = "1", Value = "January" });
                    model.LstMonths.Add(new KeyValueClass { Key = "2", Value = "February" });
                    model.LstMonths.Add(new KeyValueClass { Key = "3", Value = "March" });
                    model.LstMonths.Add(new KeyValueClass { Key = "4", Value = "April" });
                    model.LstMonths.Add(new KeyValueClass { Key = "5", Value = "May" });
                    model.LstMonths.Add(new KeyValueClass { Key = "6", Value = "June" });
                    model.LstMonths.Add(new KeyValueClass { Key = "7", Value = "July" });
                    model.LstMonths.Add(new KeyValueClass { Key = "8", Value = "August" });
                    model.LstMonths.Add(new KeyValueClass { Key = "9", Value = "September" });
                    model.LstMonths.Add(new KeyValueClass { Key = "10", Value = "October" });
                    model.LstMonths.Add(new KeyValueClass { Key = "11", Value = "November" });
                    model.LstMonths.Add(new KeyValueClass { Key = "12", Value = "December" });
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                    return RedirectToAction("Index", "Home", new { area = "" });
                }
                return View(model);

            }
        }

        [HttpPost]
        [SessionAuthorize]
        public JsonResult Get(Guid? LocalAuthorityCareID, bool IsAll = false)
        {
            bool status = false;
            var message = "";
            List<AppointmentsGet_Result> AppointmentList = new List<AppointmentsGet_Result>();
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                    if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))
                    {
                        AppointmentList = appointmentsBLL.Get(UserSession.userDetails.ID, null, IsAll ? null : LocalAuthorityCareID);
                        if (AppointmentList != null && AppointmentList.Any())
                        {
                            AppointmentList.ForEach(c =>
                            {
                                c.AppointmentTime = c.Date.ToString("HH:mm");
                            });
                        }
                        status = true;
                    }
                    else
                    {
                        status = false;
                        message = Resources.Resources.AccessDenied;
                    }
                }

            }
            catch (Exception ex)
            {
                status = false;
                message = ex.Message;
            }
            return Json(new { status = status, message = message, data = AppointmentList }, JsonRequestBehavior.AllowGet);
        }

        [SessionAuthorize]
        public ActionResult Add(Guid? ID, Guid? LocalAuthorityCareID, string viewType, DateTime? appdate = null,bool IsAll=false)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                if ((ID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID))
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        if (IsAll)
                        {
                            var appointmentDetails = appointmentsBLL.Get(UserSession.userDetails.ID, ID, null).FirstOrDefault();
                            LocalAuthorityCareID = appointmentDetails != null ? appointmentDetails.LocalAuthorityCareID : LocalAuthorityCareID;
                        }
                        var model = new Solaris.Modal.Models.AppointmentAddModel();
                        model.IsAll = IsAll;
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        model.type = viewType;
                        if (ID.HasValue)
                        {
                            model.AppointmentDetails = appointmentsBLL.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                            if (model.AppointmentDetails == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                            else
                            {
                                model.AppointmentTime = model.AppointmentDetails.Date.TimeOfDay;

                            }
                            if (string.IsNullOrEmpty(model.AppointmentDetails.FullName))
                                model.AppointmentDetails.FullName = UserSession.userDetails.FullName;
                            if (!model.AppointmentDetails.CreatedDate.HasValue)
                                model.AppointmentDetails.CreatedDate = DateTime.Now;
                        }
                        else
                        {
                            model.AppointmentDetails = new AppointmentsGet_Result();
                            model.AppointmentDetails.FullName = UserSession.userDetails.FullName;
                            model.AppointmentDetails.CreatedDate = DateTime.Now;
                            model.AppointmentDetails.Date = appdate.HasValue ? appdate.Value.Date : DateTime.UtcNow.Date;
                            //model.AppointmentDetails.Date = DateTime.Now;
                            //model.AppointmentDetails.Type = 1;
                            model.AppointmentDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        model.Hour = Convert.ToInt32(string.Format("{0:hh}", model.AppointmentDetails.Date));
                        model.Hour = model.Hour == 12 ? 12 : model.Hour;
                        model.Minute = model.AppointmentDetails.Date.Minute;
                        model.HoursType = string.Format("{0:tt}", model.AppointmentDetails.Date);

                        for (int i = 1; i <= 12; i++)
                        {
                            model.HoursList.Add(i);
                        }
                        for (int i = 0; i <= 59; i++)
                        {
                            model.MinuteList.Add(i);
                        }
                        model.HoursTypeList.Add("AM");
                        model.HoursTypeList.Add("PM");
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
        public JsonResult Add(AppointmentAddModel model, bool IsManager = false)
        {
            int result = 0;
            string message = "";
            bool IsAdd = false;
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                    var dailyLogBLL = scope.Resolve<IDailyLogBLL>();

                    var description = "";
                    if (model.AppointmentDetails.ID == Guid.Empty)
                    {
                        model.AppointmentDetails.ID = Guid.NewGuid();
                        description = "Appointments - Auto Logged\n";
                        IsAdd = true;
                    }
                    else
                        description = "Edited Appointments - Auto Logged\n";
                    if (model.Hour == 12)
                        model.Hour = 0;
                    if (model.HoursType == "PM")
                        model.Hour = model.Hour + 12;
                    model.AppointmentDetails.Date = new DateTime(model.AppointmentDetails.Date.Year, model.AppointmentDetails.Date.Month, model.AppointmentDetails.Date.Day, model.Hour, model.Minute, 0);
                    result = appointmentsBLL.AddUpdate(model.AppointmentDetails, UserSession.userDetails.ID, IsAdd);
                    description += "Appointment Date : " + model.AppointmentDetails.Date.ToString() + "\n";
                    description += "Appointment Title : " + model.AppointmentDetails.Title + "\n";
                    description += "Appointment Status : " + model.AppointmentDetails.Type + "\n";
                    description += "Name of staff making entry : " + model.AppointmentDetails.StaffName + "\n";
                    description += "Appointment with who? : " + model.AppointmentDetails.AppointmentWithWho + "\n";


                    if (result > 0)
                    {
                        DailyLogsGet_Result dailyLog = new DailyLogsGet_Result();
                        dailyLog.IsRelevent = true;
                        dailyLog.Description = description;
                        dailyLog.StaffOnDuty = "";
                        dailyLog.LogDate = DateTime.Now;
                        dailyLog.CreatedDate = DateTime.Now;
                        dailyLog.LocalAuthorityCareID = model.AppointmentDetails.LocalAuthorityCareID;
                        dailyLogBLL.AddUpdate(dailyLog, UserSession.userDetails.ID);
                        if (IsManager)
                            message = Resources.Resources.SavedSucessfully;
                        else
                            TempData["SuccessMsg"] = Resources.Resources.SavedSucessfully;
                    }
                }
            }
            catch (Exception ex)
            {
                result = -1;
                message = ex.Message;
            }
            return Json(new { result = result, message = message, IsManager = IsManager, id = model.AppointmentDetails.ID }, JsonRequestBehavior.AllowGet);
        }

        [SessionAuthorize]
        public JsonResult Delete(Guid ID)
        {
            var status = false;
            string message = "";
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                    var result = appointmentsBLL.Delete(ID, UserSession.userDetails.ID, UserSession.Current.NewID);
                    if (result > 0)
                    {
                        status = true;
                        TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
                    }
                }
            }
            catch (Exception ex)
            {
                status = false;
                message = ex.Message;
            }
            return Json(new { status = status, message = message }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [SessionAuthorize]
        public async Task<bool> SendReport(EmailSendModel model)
        {
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var activityLog = scope.Resolve<IActivityLogBLL>();
                    var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                    var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();


                    var emailtemple = emailTemplateBLL.Get(null, 18).FirstOrDefault();
                    if (emailtemple.Active == true)
                    {
                        var to = model.ToEmail;
                        var cc = emailtemple.To;
                        var body = emailtemple.Body;
                        var subject = emailtemple.Subject;
                        byte[] attachment = null;
                        if (1 == 1)
                        {
                            var details = appointmentsBLL.Get(UserSession.userDetails.ID, model.NewID, null).FirstOrDefault();
                            details = details == null ? new AppointmentsGet_Result() { LocalAuthorityCareID = model.LocalAuthorityCareID, Date = DateTime.Now } : details;
                            body = body.Replace("{Date}", details.Date.ToString("d"));
                            body = body.Replace("{Time}", details.Date.ToString("HH:mm"));
                            body = body.Replace("{NameOfStaffMakingEntry}", details.StaffName);
                            body = body.Replace("{AppointmentWithWho}", details.AppointmentWithWho);
                            body = body.Replace("{Address}", details.Address);
                            body = body.Replace("{AccompaniedByWho}", details.AccompaniedByWho);
                            body = body.Replace("{Notes}", details.Notes);
                            body = body.Replace("{Type}", Convert.ToString(details.Type));
                            body = body.Replace("{Title}", details.Title);
                            string url = "";
                            if (details.ID == Guid.Empty)
                            {
                                subject = "Appointment Template";
                                url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", ID = details.ID, LocalAuthorityCareID = details.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.Appointments) });
                            }
                            else
                                url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "Appointments", new { area = "TeamDashboard", ID = details.ID, LocalAuthorityCareID = details.LocalAuthorityCareID });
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
                                string MultipleContent = "<b style='color:red'>Date : </b> " + details.Date.ToString("d") + " " + details.Date.ToString("HH:mm") + "<br />";
                                MultipleContent += url + "<br /><br />";
                                body = body.Replace("{Dates}", MultipleContent);
                            }
                            body = body.Replace("{ChildName}", localAuthority.Name);
                            body = body.Replace("{CompanyName}", UserSession.ClientName);
                            subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                            subject = subject.Replace("{Dates}", details.Date.ToString("d") + " " + details.Date.ToString("HH:mm"));
                            //var model1 = new Solaris.Modal.Models.AppointmentAddModel();
                            //if (model.NewID.HasValue)
                            //{
                            //    model1.AppointmentDetails = new AppointmentsBLL().Get(model.NewID, null).FirstOrDefault();
                            //}
                            //model1.LocalAuthorityCareID = model1.AppointmentDetails.LocalAuthorityCareID;
                            ////var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/MissingAbsentLog/_PrintPDF.cshtml", model1);
                            ////attachment = CommonExtensions.ConvertToPdfWithoutBase(html);
                            attachment = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.Appointments), details.LocalAuthorityCareID, details.ID, UserID: UserSession.userDetails.ID);
                        }

                        var serverdetails = mailServerDetails.Get();
                        var result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Appointments", attachment: attachment);
                        activityLog.Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: model.LocalAuthorityCareID);
                        return result;
                    }
                }
            }
            catch (Exception ex)
            { }
            return false;
        }

        [SessionAuthorize]
        public ActionResult Print(Guid? ID, Guid? LocalAuthorityCareID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                if ((ID.HasValue && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new AppointmentAddModel();
                        model.type = viewType;
                        if (ID.HasValue)
                        {
                            model.AppointmentDetails = appointmentsBLL.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                            if (model.AppointmentDetails == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        model.Hour = Convert.ToInt32(string.Format("{0:hh}", model.AppointmentDetails.Date));
                        model.Minute = model.AppointmentDetails.Date.Minute;
                        model.HoursType = string.Format("{0:tt}", model.AppointmentDetails.Date);

                        for (int i = 0; i <= 11; i++)
                        {
                            model.HoursList.Add(i);
                        }
                        for (int i = 0; i <= 59; i++)
                        {
                            model.MinuteList.Add(i);
                        }
                        model.HoursTypeList.Add("AM");
                        model.HoursTypeList.Add("PM");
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
        public ActionResult DownloadFile(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                var model = new AppointmentAddModel();
                if (ID.HasValue)
                {
                    model.AppointmentDetails = appointmentsBLL.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                    if (model.AppointmentDetails == null)
                    {
                        return RedirectToAction("Index", "Home", new { area = "" });
                    }
                }
                else
                {
                    model.AppointmentDetails = new AppointmentsGet_Result();
                    model.AppointmentDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                }
                model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/Appointments/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "Appointment.pdf");
            }
        }
        [HttpPost]
        [SessionAuthorize]
        public bool SendReportDaily(EmailSendModel model, int month, int year)
        {
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                    var activityLog = scope.Resolve<IActivityLogBLL>();
                    var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();


                    var emailtemple = emailTemplateBLL.Get(null, 19).FirstOrDefault();
                    if (emailtemple.Active == true)
                    {
                        var to = model.ToEmail;
                        var cc = emailtemple.To;
                        var body = emailtemple.Body;
                        var subject = emailtemple.Subject;
                        byte[] attachment = null;
                        if (1 == 1)
                        {
                            //var details = new AppointmentsBLL().Get(model.NewID, null).FirstOrDefault();                        
                            //string url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "", new { area = "TeamDashboard", ID = details.ID, LocalAuthorityCareID = details.LocalAuthorityCareID });
                            //body = body.Replace("{ReportLink}", url);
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
                            body = body.Replace("{ChildName}", localAuthority.Name);
                            body = body.Replace("{CompanyName}", UserSession.ClientName);
                            subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                            string monthName = new DateTime(year, month, 1).ToString("MMMM", CultureInfo.InvariantCulture);
                            body = body.Replace("{Month}", monthName);
                            body = body.Replace("{Year}", Convert.ToString(year));
                            var model1 = new Solaris.Modal.Models.AppointmentAddModel();
                            if (model.NewID.HasValue)
                            {
                                model1.AppointmentList = appointmentsBLL.Get(UserSession.userDetails.ID, null, model.NewID, month, year);
                            }
                            model1.LocalAuthorityCareID = model1.AppointmentDetails.LocalAuthorityCareID;
                            var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/Appointments/_List.cshtml", model1);
                            body = body.Replace("{AppointmentsDairyList}", html);
                            attachment = CommonExtensions.ConvertToPdfWithoutBase(html);
                            model.LocalAuthorityCareID = model1.LocalAuthorityCareID;
                        }
                        var serverdetails = mailServerDetails.Get();
                        var result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Appointment Dairy", attachment: attachment);
                        activityLog.Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: model.LocalAuthorityCareID);
                        return result;
                    }
                }
                    
            }
            catch (Exception ex)
            { }
            return false;
        }


        public ActionResult PrintPDF(Guid? ID, Guid? LocalAuthorityCareID, string viewType, DateTime? appdate = null)
        {
            //if ((ID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID))
            if (1 == 1)
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new Solaris.Modal.Models.AppointmentAddModel();
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        if (model != null && model.localAuthorityDetails != null && model.localAuthorityDetails.IsEndedPlacement)
                            UserSession.Current.IsEndedPlacement = true;
                        model.type = viewType;
                        if (ID.HasValue && ID != Guid.Empty)
                        {
                            model.AppointmentDetails = appointmentsBLL.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                            if (model.AppointmentDetails == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                            else
                            {
                                model.AppointmentTime = model.AppointmentDetails.Date.TimeOfDay;

                            }
                        }
                        else
                        {
                            model.AppointmentDetails = new AppointmentsGet_Result();
                            model.AppointmentDetails.Date = appdate.HasValue ? appdate.Value.Date : DateTime.UtcNow.Date;
                            //model.AppointmentDetails.Date = DateTime.Now;
                            //model.AppointmentDetails.Type = 1;
                            model.AppointmentDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                            model.type = "";
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        model.Hour = Convert.ToInt32(string.Format("{0:hh}", model.AppointmentDetails.Date));
                        model.Hour = model.Hour == 12 ? 12 : model.Hour;
                        model.Minute = model.AppointmentDetails.Date.Minute;
                        model.HoursType = string.Format("{0:tt}", model.AppointmentDetails.Date);
                        if (string.IsNullOrEmpty(model.AppointmentDetails.FullName))
                            model.AppointmentDetails.FullName = UserSession.userDetails.FullName;
                        if (!model.AppointmentDetails.CreatedDate.HasValue)
                            model.AppointmentDetails.CreatedDate = DateTime.Now;
                        for (int i = 1; i <= 12; i++)
                        {
                            model.HoursList.Add(i);
                        }
                        for (int i = 0; i <= 59; i++)
                        {
                            model.MinuteList.Add(i);
                        }
                        model.HoursTypeList.Add("AM");
                        model.HoursTypeList.Add("PM");
                        return View("Add", model);
                    }
                }
                    
            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
            }
            return RedirectToAction("Index", "Home", new { area = "" });
        }

    }
}