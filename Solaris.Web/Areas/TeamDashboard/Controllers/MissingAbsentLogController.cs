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
    public class MissingAbsentLogController : Controller
    {
        // GET: TeamDashboard/MissingAbsentLog
        private int ModuleID = 26;

        [SessionAuthorize]
        public ActionResult List(Guid LocalAuthorityCareID)
        {
            using(var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();

                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    MissingAbsentLogAddModel model = new MissingAbsentLogAddModel();
                    model.LocalAuthorityCareID = LocalAuthorityCareID;
                    model.LogList = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID);
                    model.lstYears = misssingAbsentLogBLL.YearDetailsGet(LocalAuthorityCareID);
                    if (model.lstYears == null || model.lstYears.Count() == 0)
                    {
                        model.lstYears = new List<int?>();
                        model.lstYears.Add(DateTime.UtcNow.Year);
                    }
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
        public ActionResult MonthList(Guid LocalAuthorityCareID, int Month, int Year, bool IsShowAll = false)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();
                var unitDatails = scope.Resolve<IUnitDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    MissingAbsentLogAddModel model = new MissingAbsentLogAddModel();
                    model.Year = Year;
                    model._Month = Month;
                    model.IsShowAll = IsShowAll;
                    model.Month = new DateTime(Year, Month, 1).ToString("MMMM", CultureInfo.InvariantCulture);
                    model.LocalAuthorityCareID = LocalAuthorityCareID;
                    if (IsShowAll)
                        model.LogList = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID);
                    else
                        model.LogList = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, Month, Year);
                    model.LocalAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                    if (model.LocalAuthorityDetails != null && model.LocalAuthorityDetails.LocationID.HasValue)
                        model.UnitDetails = unitDatails.Get(UserSession.userDetails.ID, model.LocalAuthorityDetails.LocationID).FirstOrDefault();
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
        public ActionResult YearList(Guid LocalAuthorityCareID, int Year, bool IsShowAll = false)
        {
            if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var unitDatails = scope.Resolve<IUnitDetailsBLL>();
                    var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                    MissingAbsentLogAddModel model = new MissingAbsentLogAddModel();
                    model.Year = Year;
                    model.IsShowAll = IsShowAll;
                    model.LocalAuthorityCareID = LocalAuthorityCareID;
                    if (IsShowAll)
                        model.LogList = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID);
                    else
                        model.LogList = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, null, Year);
                    model.LocalAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                    if (model.LocalAuthorityDetails != null && model.LocalAuthorityDetails.LocationID.HasValue)
                        model.UnitDetails = unitDatails.Get(UserSession.userDetails.ID, model.LocalAuthorityDetails.LocationID).FirstOrDefault();

                    model.LstMonths = new List<KeyValueClass>();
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
        public ActionResult Add(Guid? ID, Guid? LocalAuthorityCareID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                if ((ID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new Solaris.Modal.Models.MissingAbsentLogAddModel();
                        model.LocalAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        model.type = viewType;
                        if (ID.HasValue)
                        {
                            model.logDetails = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                            if (model.logDetails == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        else
                        {
                            model.logDetails = new MissingAbsentLogGet_Result();
                            model.logDetails.LogDate = DateTime.Now;
                            //model.logDetails.IsSleptAtUnit = false;
                            //model.logDetails.MissingType = 2;
                            model.logDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 14).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        if (UserSession.userDetails.IsGuestUser == true && viewType == "view" && model.logDetails.IsPublish == false)
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            return RedirectToAction("List", "PEPReportDetails", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
                        }
                        else if (UserSession.FromProfilePage == true && viewType == "view" && model.logDetails.IsPublish == false)
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            return RedirectToAction("List", "PEPReportDetails", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
                        }
                        else
                        {
                            return View(model);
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

        [HttpPost]
        //[SessionAuthorize]
        public JsonResult Add(MissingAbsentLogAddModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();

                int result = 0;
                bool IsAdd = false;
                string message = "";
                try
                {
                    var description = "";
                    if (model.logDetails.ID == Guid.Empty)
                    {
                        model.logDetails.ID = Guid.NewGuid();
                        description = "Created Missing/Absent Log with below details\n";
                        IsAdd = true;
                    }
                    else
                        description = "Edited Missing/Absent Log with below details\n";
                    description += "Log Date : " + model.logDetails.LogDate.ToString("d") + "\n";
                    if (model.logDetails.MissingType == 1)
                    {
                        description += "Log Type : Missing" + "\n";
                        description += "EDT Reference Number : " + model.logDetails.MissingReference + "\n";
                        description += "Police CAD Number : " + model.logDetails.MissingPoliceCADNumber + "\n";
                        description += "Slept at the unit : " + (model.logDetails.IsSleptAtUnit == true ? "Yes\n" : "No\n");
                    }
                    else if (model.logDetails.MissingType == 2)
                    {
                        description += "Log Type : Un-Authorised Absence " + "\n";
                        description += "EDT Reference Number : " + model.logDetails.UnAuthoriseAbsenceReference + "\n";
                        description += "Police CAD Number : " + model.logDetails.UnAuthoriseAbsencePoliceCAD + "\n";
                    }
                    else if (model.logDetails.MissingType == 3)
                    {
                        description += "Log Type : Authorised Absence" + "\n";
                        description += "Expected Return Date : " + (model.logDetails.ReturnDate.HasValue ? model.logDetails.ReturnDate.Value.ToString("d") : "") + "\n";
                        description += "Authorised By Who ? : " + model.logDetails.AuthorisedBy + "\n";
                    }
                    result = misssingAbsentLogBLL.AddUpdate(model.logDetails, UserSession.userDetails.ID, IsAdd);
                    if (result > 0)
                    {
                        DailyLogsGet_Result dailyLog = new DailyLogsGet_Result();
                        dailyLog.IsRelevent = true;
                        dailyLog.Description = description;
                        dailyLog.StaffOnDuty = "";
                        dailyLog.LogDate = DateTime.Now;
                        dailyLog.CreatedDate = DateTime.Now;
                        dailyLog.LocalAuthorityCareID = model.logDetails.LocalAuthorityCareID;
                        dailyLogBLL.AddUpdate(dailyLog, UserSession.userDetails.ID);
                        if (model.logDetails.IsPublish)
                            message = Resources.Resources.SavedSucessfully;
                        else
                            TempData["SuccessMsg"] = Resources.Resources.SavedSucessfully;
                    }
                    else if (result == -401)
                    {
                        message = Resources.Resources.AbsentLogAlreadyExist;
                    }
                }
                catch (Exception ex)
                {
                    result = -1;
                    message = ex.Message;
                }
                return Json(new { result = result, message = message, month = model.logDetails.LogDate.Month, year = model.logDetails.LogDate.Year, published = model.logDetails.IsPublish, id = model.logDetails.ID }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [SessionAuthorize]
        public async Task<bool> SendReport(EmailSendModel model, List<EmailSendModel> ModelList = null)
        {
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var activityLog = scope.Resolve<IActivityLogBLL>();
                    var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                    var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();


                    var result = false;
                    var emailtemple = emailTemplateBLL.Get(null, 17).FirstOrDefault();
                    if (emailtemple.Active == true)
                    {
                        if (model != null && model.LocalAuthorityCareID != Guid.Empty)
                        {
                            ModelList = new List<EmailSendModel>();
                            ModelList.Add(model);
                        }
                        string MultipleContent = "";
                        string MultipleDate = "";
                        var to = ModelList.FirstOrDefault().ToEmail;
                        var cc = emailtemple.To;
                        var body = emailtemple.Body;
                        var subject = emailtemple.Subject;
                        List<MultipleAttachment> attachment = new List<MultipleAttachment>();
                        foreach (var data in ModelList)
                        {

                            //byte[] attachment = null;
                            if (1 == 1)
                            {
                                var details = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, data.NewID, null).FirstOrDefault();
                                details = details == null ? new MissingAbsentLogGet_Result() { LocalAuthorityCareID = data.LocalAuthorityCareID, LogDate = DateTime.Now } : details;
                                body = body.Replace("{LogDate}", details.LogDate.ToString("d"));
                                body = body.Replace("{Status}", details.Status.ToString());
                                body = body.Replace("{IsMissing}", details.IsMissing.ToString());
                                body = body.Replace("{MissingReference}", details.MissingReference);
                                body = body.Replace("{MissingPoliceCADNumber}", details.MissingPoliceCADNumber);
                                body = body.Replace("{IsUnAuthoriseAbsence}", details.IsUnAuthoriseAbsence.ToString());
                                body = body.Replace("{UnAuthoriseAbsenceReference}", details.UnAuthoriseAbsenceReference);
                                body = body.Replace("{UnAuthoriseAbsencePoliceCAD}", details.UnAuthoriseAbsencePoliceCAD);
                                body = body.Replace("{IsAuthoriseAbsence}", details.IsAuthoriseAbsence.ToString());
                                body = body.Replace("{ReturnDate}", details.ReturnDate.HasValue ? details.ReturnDate.Value.ToString("d") : "");
                                body = body.Replace("{IsSleptAtUnit}", details.IsSleptAtUnit.ToString());
                                body = body.Replace("{IsPublish}", details.IsPublish.ToString());
                                string url = "";
                                if (details.ID == Guid.Empty)
                                {
                                    subject = "Missing/Absent Log Template";
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", ID = details.ID, LocalAuthorityCareID = details.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.MissingAbsentLog) });
                                }
                                else
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "MissingAbsentLog", new { area = "TeamDashboard", ID = details.ID, LocalAuthorityCareID = details.LocalAuthorityCareID });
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
                                    MultipleContent += "<b style='color:red'>Date : </b> " + details.LogDate.ToString("d") + "<br />";
                                    MultipleContent += url + "<br /><br />";
                                }
                                body = body.Replace("{ChildName}", localAuthority.Name);
                                body = body.Replace("{CompanyName}", UserSession.ClientName);
                                subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                                MultipleDate += details.LogDate.ToString("d") + ",";
                                attachment.Add(new MultipleAttachment()
                                {
                                    AttachmentFile = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.MissingAbsentLog), details.LocalAuthorityCareID, details.ID, UserID: UserSession.userDetails.ID),
                                    FileName = details.LogDate.ToString("d") + ".pdf"
                                });
                            }
                        }
                        var serverdetails = mailServerDetails.Get();
                        if (body.Contains("{Dates}"))
                        {
                            body = body.Replace("{Dates}", MultipleContent);
                        }
                        subject = subject.Replace("{Dates}", MultipleDate);
                        result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Missing/Absent Logs", _attachments: attachment);
                        activityLog.Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: ModelList.FirstOrDefault().LocalAuthorityCareID);
                        return result;
                    }
                }
            }
            catch (Exception ex)
            { }
            return false;
        }

        [SessionAuthorize]
        public ActionResult Delete(Guid ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();
                var result = misssingAbsentLogBLL.Delete(ID, UserSession.userDetails.ID, UserSession.Current.NewID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
                }
                return Content(result.ToString());
            }

        }

        [SessionAuthorize]
        public ActionResult print(Guid? ID, Guid? LocalAuthorityCareID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();


                if ((ID.HasValue && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new Solaris.Modal.Models.MissingAbsentLogAddModel();
                        model.type = viewType;
                        if (ID.HasValue)
                        {
                            model.logDetails = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                            if (model.logDetails == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        else
                        {
                            model.logDetails = new MissingAbsentLogGet_Result();
                            model.logDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 14).FirstOrDefault();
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

        [SessionAuthorize]
        public ActionResult DownloadFile(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();
                var model = new Solaris.Modal.Models.MissingAbsentLogAddModel();
                if (ID.HasValue)
                {
                    model.logDetails = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                    if (model.logDetails == null)
                    {
                        return RedirectToAction("Index", "Home", new { area = "" });
                    }
                }
                else
                {
                    model.logDetails = new MissingAbsentLogGet_Result();
                    model.logDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                }
                model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/MissingAbsentLog/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "MissingAbsentLog.pdf");
            }
        }

        public ActionResult PrintPDF(Guid? ID, Guid? LocalAuthorityCareID, string viewType)
        {
            //if ((ID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
            if(1==1)
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var misssingAbsentLogBLL = scope.Resolve<IMisssingAbsentLogBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new Solaris.Modal.Models.MissingAbsentLogAddModel();
                        model.LocalAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        if (model != null && model.LocalAuthorityDetails != null && model.LocalAuthorityDetails.IsEndedPlacement)
                            UserSession.Current.IsEndedPlacement = true;
                        model.type = viewType;
                        if (ID.HasValue)
                        {
                            model.logDetails = misssingAbsentLogBLL.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                            if (model.logDetails == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        else
                        {
                            model.logDetails = new MissingAbsentLogGet_Result();
                            model.logDetails.LogDate = DateTime.Now;
                            model.logDetails.IsSleptAtUnit = false;
                            model.logDetails.MissingType = 2;
                            model.logDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;

                        var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 14).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        if (UserSession.userDetails.IsGuestUser == true && viewType == "view" && model.logDetails.IsPublish == false)
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            return RedirectToAction("List", "PEPReportDetails", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
                        }
                        else if (UserSession.FromProfilePage == true && viewType == "view" && model.logDetails.IsPublish == false)
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            return RedirectToAction("List", "PEPReportDetails", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
                        }
                        else
                        {
                            return View("Add", model);
                        }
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