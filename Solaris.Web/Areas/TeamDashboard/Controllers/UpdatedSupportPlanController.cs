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
    public class UpdatedSupportPlanController : Controller
    {
        private int ModuleID = 30;
        // GET: TeamDashboard/UpdatedSupportPlan
        [SessionAuthorize]
        public ActionResult List(Guid LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var updatedSupportPlanBLL = scope.Resolve<IUpdatedSupportPlanBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))
                {
                    List<UpdatedSupportPlanDetailsGet_Result> model = new List<UpdatedSupportPlanDetailsGet_Result>();
                    ViewBag.LocalAuhorityCareID = LocalAuthorityCareID;
                    model = updatedSupportPlanBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID);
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
        public ActionResult Add(Guid? LocalAuthorityCareID, string viewType, int? ID, bool IsProfilePage = false)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var updatedSupportPlanBLL = scope.Resolve<IUpdatedSupportPlanBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();


                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new UpdatedSupportPlanAddModel();
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        var progressionTargetDetails = progressionTargets.Get(LocalAuthorityCareID.Value);
                        if (ID.HasValue)
                        {
                            model.UpdatedSupportPlanDetails = updatedSupportPlanBLL.Get(UserSession.userDetails.ID, ID.Value, LocalAuthorityCareID).FirstOrDefault();
                            if (string.IsNullOrEmpty(model.UpdatedSupportPlanDetails.FullName))
                                model.UpdatedSupportPlanDetails.FullName = UserSession.userDetails.FullName;
                            if ((viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) //ChiragRathod
                            {
                                model.lstTargetDetails = updatedSupportPlanBLL.GetTargetDetails(UserSession.userDetails.ID, model.UpdatedSupportPlanDetails.ID, LocalAuthorityCareID);
                                model.IsTargetExist = true;
                                model.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod
                            }
                            else
                            {
                                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        else
                        {
                            if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                            {
                                model.UpdatedSupportPlanDetails = new DAL.UpdatedSupportPlanDetailsGet_Result();
                                model.UpdatedSupportPlanDetails.FullName = UserSession.userDetails.FullName;
                                model.UpdatedSupportPlanDetails.CreatedDate = DateTime.Now;
                                //if (progressionTargetDetails.Count() > 0)
                                if (model == null)
                                {
                                    //var targetDetails = new Solaris.BLL.progressionTargets.ProgressionTargetTypesGet(LocalAuthorityCareID);
                                    progressionTargetDetails.ForEach(c =>
                                    {
                                        model.lstTargetDetails.Add(new DAL.UpdatedSupportPlanTargetDetailsGet_Result { ProgressionTargetTypeID = c.TypeID, Name = c.Name });
                                    });
                                    model.IsTargetExist = true;
                                }
                                else
                                {
                                    var targetDetails = progressionTargets.ProgressionTargetTypesGet(null);
                                    targetDetails.ForEach(c =>
                                    {
                                        model.lstTargetDetails.Add(new DAL.UpdatedSupportPlanTargetDetailsGet_Result { ProgressionTargetTypeID = c.ID, Name = c.Name });
                                    });
                                    model.IsTargetExist = true;
                                }

                            }
                            else
                            {
                                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        model.LocalAthorityCareID = LocalAuthorityCareID;
                        model.type = viewType;
                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 5).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }

                        model.weeklyReports = weeklyReport.LatestGet(LocalAuthorityCareID);
                        if (model.weeklyReports == null)
                        {
                            model.weeklyReports = new DAL.WeeklyReportsLatestCreatedGet_Result();
                        }
                        else if (model.weeklyReports.ID > 0)
                        {
                            model.lstWeeklyAttendanceScore = weeklyReport.WeeklyAttendanceScoreGet(LocalAuthorityCareID.Value, model.weeklyReports.ID);
                        }
                        var AppointmentList = appointmentsBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID.Value, IsShowActivity: false);
                        if (AppointmentList != null && AppointmentList.Any(c => c.Type == 2 || c.Type == 4))
                            model.AppointmentScore = Convert.ToDecimal(AppointmentList.Where(c => c.Type == 2).Count()) / Convert.ToDecimal(AppointmentList.Where(c => c.Type == 2 || c.Type == 4).Count()) * 10;

                        model.lstProgressionTargets = progressionTargets.Get(LocalAuthorityCareID.Value);
                        model.CSPSDetails = new CSPSViewModel();
                        model.CSPSDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        model.CSPSDetails.AppointmentScore = model.AppointmentScore;
                        model.CSPSDetails.lstProgressionTargets = model.lstProgressionTargets;
                        model.CSPSDetails.weeklyReports = model.weeklyReports;

                        if (UserSession.userDetails.IsGuestUser == true && viewType == "view" && (model.UpdatedSupportPlanDetails.IsPublish == false))
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            return RedirectToAction("List", "UpdatedSupportPlan", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
                        }
                        else if (UserSession.FromProfilePage == true && viewType == "view" && (model.UpdatedSupportPlanDetails.IsPublish == false))
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            return RedirectToAction("List", "UpdatedSupportPlan", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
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
        public ActionResult Add(UpdatedSupportPlanAddModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var updatedSupportPlanBLL = scope.Resolve<IUpdatedSupportPlanBLL>();
                string message = "";
                bool status = false;
                int result = 0;
                try
                {
                    model.UpdatedSupportPlanDetails.LocalAuthorityCareID = model.LocalAthorityCareID.Value;
                    result = updatedSupportPlanBLL.AddUpdate(model, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        status = true;
                    }
                }
                catch (Exception ex)
                {
                    status = false;
                    message = ex.Message;
                }
                return Json(new { status = status, message = message, id = result });
            }
        }


        [SessionAuthorize]
        public ActionResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var updatedSupportPlanBLL = scope.Resolve<IUpdatedSupportPlanBLL>();
                var result = updatedSupportPlanBLL.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = "Report deleted successfully!";
                }
                return Content(result.ToString());
            }
        }



        public ActionResult PrintPDF(Guid? LocalAuthorityCareID, string viewType, int? ID, bool IsProfilePage = false)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                var updatedSupportPlanBLL = scope.Resolve<IUpdatedSupportPlanBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();

                var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                Session["ClientLogo"] = logo;
                if (LocalAuthorityCareID.HasValue)
                {
                    var model = new UpdatedSupportPlanAddModel();
                    model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                    var progressionTargetDetails = progressionTargets.Get(LocalAuthorityCareID.Value);
                    if (ID.HasValue)
                    {
                        model.UpdatedSupportPlanDetails = updatedSupportPlanBLL.Get(UserSession.userDetails.ID, ID.Value, LocalAuthorityCareID).FirstOrDefault();
                        if (string.IsNullOrEmpty(model.UpdatedSupportPlanDetails.FullName))
                            model.UpdatedSupportPlanDetails.FullName = UserSession.userDetails.FullName;
                        if (viewType == "view") //ChiragRathod
                        {
                            model.lstTargetDetails = updatedSupportPlanBLL.GetTargetDetails(UserSession.userDetails.ID, model.UpdatedSupportPlanDetails.ID, LocalAuthorityCareID);
                            model.IsTargetExist = true;
                        }
                        else
                        {
                            TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                            return RedirectToAction("Index", "Home", new { area = "" });
                        }
                    }
                    else
                    {
                        if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                        {
                            model.UpdatedSupportPlanDetails = new DAL.UpdatedSupportPlanDetailsGet_Result();
                            model.UpdatedSupportPlanDetails.FullName = UserSession.userDetails.FullName;
                            model.UpdatedSupportPlanDetails.CreatedDate = DateTime.Now;
                            //if (progressionTargetDetails.Count() > 0)
                            if (model == null)
                            {
                                //var targetDetails = new Solaris.BLL.progressionTargets.ProgressionTargetTypesGet(LocalAuthorityCareID);
                                progressionTargetDetails.ForEach(c =>
                                {
                                    model.lstTargetDetails.Add(new DAL.UpdatedSupportPlanTargetDetailsGet_Result { ProgressionTargetTypeID = c.TypeID, Name = c.Name });
                                });
                                model.IsTargetExist = true;
                            }
                            else
                            {
                                var targetDetails = progressionTargets.ProgressionTargetTypesGet(null);
                                targetDetails.ForEach(c =>
                                {
                                    model.lstTargetDetails.Add(new DAL.UpdatedSupportPlanTargetDetailsGet_Result { ProgressionTargetTypeID = c.ID, Name = c.Name });
                                });
                                model.IsTargetExist = true;
                            }

                        }
                        else
                        {
                            TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                            return RedirectToAction("Index", "Home", new { area = "" });
                        }
                    }
                    model.LocalAthorityCareID = LocalAuthorityCareID;
                    model.type = viewType;

                    var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                    var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 5).FirstOrDefault();
                    if (userDetails != null)
                    {
                        model.IsPublish = userDetails.IsPublish;
                    }

                    model.weeklyReports = weeklyReport.LatestGet(LocalAuthorityCareID);
                    if (model.weeklyReports == null)
                    {
                        model.weeklyReports = new DAL.WeeklyReportsLatestCreatedGet_Result();
                    }
                    else if (model.weeklyReports.ID > 0)
                    {
                        model.lstWeeklyAttendanceScore = weeklyReport.WeeklyAttendanceScoreGet(LocalAuthorityCareID.Value, model.weeklyReports.ID);
                    }
                    model.lstProgressionTargets = progressionTargets.Get(LocalAuthorityCareID.Value);
                    return View("Add", model);
                }
                return RedirectToAction("Index", "Home", new { area = "" });
            }
                
        }

        [SessionAuthorize]
        public ActionResult print(Guid? LocalAuthorityCareID, string viewType, int? ID, bool IsProfilePage = false)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var updatedSupportPlanBLL = scope.Resolve<IUpdatedSupportPlanBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();

                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var data = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                        new CareSupportPlanController().setUserSession(data);
                        var model = new UpdatedSupportPlanAddModel();
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        var progressionTargetDetails = progressionTargets.Get(LocalAuthorityCareID.Value);
                        if (ID.HasValue)
                        {
                            model.UpdatedSupportPlanDetails = updatedSupportPlanBLL.Get(UserSession.userDetails.ID, ID.Value, LocalAuthorityCareID).FirstOrDefault();
                            if (string.IsNullOrEmpty(model.UpdatedSupportPlanDetails.FullName))
                                model.UpdatedSupportPlanDetails.FullName = UserSession.userDetails.FullName;
                            if ((viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) //ChiragRathod
                            {
                                model.lstTargetDetails = updatedSupportPlanBLL.GetTargetDetails(UserSession.userDetails.ID, model.UpdatedSupportPlanDetails.ID, LocalAuthorityCareID);
                                model.IsTargetExist = true;
                                model.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod
                            }
                            else
                            {
                                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        model.LocalAthorityCareID = LocalAuthorityCareID;
                        model.type = viewType;

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 5).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }

                        model.weeklyReports = weeklyReport.LatestGet(LocalAuthorityCareID);
                        if (model.weeklyReports == null)
                        {
                            model.weeklyReports = new DAL.WeeklyReportsLatestCreatedGet_Result();
                        }
                        else if (model.weeklyReports.ID > 0)
                        {
                            model.lstWeeklyAttendanceScore = weeklyReport.WeeklyAttendanceScoreGet(LocalAuthorityCareID.Value, model.weeklyReports.ID);
                        }
                        model.lstProgressionTargets = progressionTargets.Get(LocalAuthorityCareID.Value);
                        return View("Add", model);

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
                    var updatedSupportPlanBLL = scope.Resolve<IUpdatedSupportPlanBLL>();



                    Guid? LocalAuthortyCareID = null;
                    var result = false;
                    var emailtemple = emailTemplateBLL.Get(null, 21).FirstOrDefault();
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
                        List<MultipleAttachment> attachment = new List<MultipleAttachment>();
                        string MultipleContent = "";
                        string MultipleDate = "";
                        foreach (var data in ModelList)
                        {
                            //byte[] attachment = null;

                            if (1 == 1)
                            {
                                var UpdatedSupportPlanDetails = updatedSupportPlanBLL.Get(UserSession.userDetails.ID, data.ID, null).FirstOrDefault();
                                if (UpdatedSupportPlanDetails == null)
                                    UpdatedSupportPlanDetails = new DAL.UpdatedSupportPlanDetailsGet_Result() { LocalAuthorityCareID = data.LocalAuthorityCareID };



                                string url = "";
                                if (UpdatedSupportPlanDetails.ID == 0)
                                {
                                    subject = "Updated Support Template";
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", @ID = UpdatedSupportPlanDetails.ID, LocalAuthorityCareID = UpdatedSupportPlanDetails.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.UpdatedSupportPlan) });
                                }
                                else
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "UpdatedSupportPlan", new { area = "TeamDashboard", LocalAuthorityCareID = UpdatedSupportPlanDetails.LocalAuthorityCareID, viewType = "view", ID = UpdatedSupportPlanDetails.ID });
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
                                    MultipleContent += "<b style='color:red'>Date : </b> " + UpdatedSupportPlanDetails.CreatedDate.ToString("d") + "<br />";
                                    MultipleContent += url + "<br /><br />";
                                }
                                body = body.Replace("{ChildName}", localAuthority.Name);
                                body = body.Replace("{CompanyName}", UserSession.ClientName);
                                subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                                MultipleDate += UpdatedSupportPlanDetails.CreatedDate.ToString("d") + ",";
                                LocalAuthortyCareID = localAuthority.NewID;
                                attachment.Add(new MultipleAttachment()
                                {
                                    AttachmentFile = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.CareSupportPlan), UpdatedSupportPlanDetails.LocalAuthorityCareID, NewID: UpdatedSupportPlanDetails.ID, UserID: UserSession.userDetails.ID),
                                    FileName = UpdatedSupportPlanDetails.CreatedDate.ToString("d") + ".pdf"
                                });
                                LocalAuthortyCareID = UpdatedSupportPlanDetails.LocalAuthorityCareID;
                            }

                        }
                        if (body.Contains("{Dates}"))
                        {
                            body = body.Replace("{Dates}", MultipleContent);
                        }
                        subject = subject.Replace("{Dates}", MultipleDate);
                        var serverdetails = mailServerDetails.Get();
                        result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Updated Support Plans", _attachments: attachment);
                        activityLog.Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: LocalAuthortyCareID);
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {

            }
                return false;
            
                
        }


        [SessionAuthorize]
        public ActionResult CombinedSkillScore(Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new UpdatedSupportPlanAddModel();
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        model.UpdatedSupportPlanDetails = new DAL.UpdatedSupportPlanDetailsGet_Result();
                        model.UpdatedSupportPlanDetails.FullName = UserSession.userDetails.FullName;
                        model.UpdatedSupportPlanDetails.CreatedDate = DateTime.Now;
                        model.LocalAthorityCareID = LocalAuthorityCareID;
                        model.weeklyReports = weeklyReport.LatestGet(LocalAuthorityCareID);
                        if (model.weeklyReports == null)
                        {
                            model.weeklyReports = new DAL.WeeklyReportsLatestCreatedGet_Result();
                        }
                        else if (model.weeklyReports.ID > 0)
                        {
                            model.lstWeeklyAttendanceScore = weeklyReport.WeeklyAttendanceScoreGet(LocalAuthorityCareID.Value, model.weeklyReports.ID);
                        }
                        model.lstProgressionTargets = progressionTargets.Get(LocalAuthorityCareID.Value);
                        var AppointmentList = appointmentsBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID.Value, IsShowActivity: false);
                        if (AppointmentList != null && AppointmentList.Any(c => c.Type == 2 || c.Type == 4))
                            model.AppointmentScore = Convert.ToDecimal(AppointmentList.Where(c => c.Type == 2).Count()) / Convert.ToDecimal(AppointmentList.Where(c => c.Type == 2 || c.Type == 4).Count()) * 10;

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
    }
}