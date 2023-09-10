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
    public class KeyworkActivityPlannerController : Controller
    {
        private int ModuleID = 31;
        // GET: TeamDashboard/WeeklyReport
        [SessionAuthorize]

        // GET: TeamDashboard/KeyworkActivityPlanner
        public ActionResult List(Guid? LocalAuthorityCareID)
        {
            using(var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var keyworkActivityPlannerBLL = scope.Resolve<IKeyworkActivityPlannerBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        List<KeyworkActivityPlannerGet_Result> model = new List<KeyworkActivityPlannerGet_Result>();
                        model = keyworkActivityPlannerBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID);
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
        public ActionResult Add(Guid? ID, Guid? LocalAuthorityCareID, string viewType)
        {
            using(var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var keyworkActivityPlannerReviewBLL = scope.Resolve<IKeyworkActivityPlannerReviewBLL>();
                var keyworkActivityPlannerBLL = scope.Resolve<IKeyworkActivityPlannerBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var model = new KeyworkActivtiyPlannerAddModel();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (ID.HasValue)
                    {
                        model.KeyworkActivityPlanDetails = keyworkActivityPlannerBLL.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                        model.KeyworkActivityPlanReviewDetails = keyworkActivityPlannerReviewBLL.Get(UserSession.userDetails.ID, null, ID, LocalAuthorityCareID.Value).FirstOrDefault();
                    }
                    else
                    {
                        model.KeyworkActivityPlanDetails = new KeyworkActivityPlannerGet_Result();
                        model.KeyworkActivityPlanDetails.LocalAthorityCareID = LocalAuthorityCareID.Value;
                        model.KeyworkActivityPlanDetails.UserName = UserSession.userDetails.FullName;
                    }
                    model.type = viewType;
                    model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();

                    var lstKeyworkActivityPlanActivity = keyworkActivityPlannerBLL.GetActivityDetails(ID);
                    model.lstKeyworkActivityPlanActivity1 = lstKeyworkActivityPlanActivity.Where(c => c.KeyworkActivityID != 19 && c.KeyworkActivityID != 20).ToList();

                    model.lstKeyworkActivityPlanActivity2 = lstKeyworkActivityPlanActivity.Where(c => c.KeyworkActivityID == 19 || c.KeyworkActivityID == 20).ToList();


                    var lstKeyworkActivityPlanActivityDiscussion = keyworkActivityPlannerBLL.GetDiscussionDetails(ID);
                    model.lstKeyworkActivityPlanActivityDiscussion1 = lstKeyworkActivityPlanActivityDiscussion.Where(c => c.KeyworkActivityDiscussionID != 17 && c.KeyworkActivityDiscussionID != 18).ToList();

                    model.lstKeyworkActivityPlanActivityDiscussion2 = lstKeyworkActivityPlanActivityDiscussion.Where(c => c.KeyworkActivityDiscussionID == 17 || c.KeyworkActivityDiscussionID == 18).ToList();
                    model.lstSelectedDiscussionCount = keyworkActivityPlannerBLL.SelectedKeyworkActivities(LocalAuthorityCareID.Value, 1);
                    model.lstSelectedActivitiesCount = keyworkActivityPlannerBLL.SelectedKeyworkActivities(LocalAuthorityCareID.Value, 2);
                    model.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID);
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
        //[SessionAuthorize]
        public JsonResult AddUpdate(KeyworkActivtiyPlannerAddModel model)
        {
            int result = 0;
            Guid? ID = null;
            string message = "";
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var keyworkActivityPlannerBLL = scope.Resolve<IKeyworkActivityPlannerBLL>();
                    if (model.KeyworkActivityPlanDetails.ID == Guid.Empty)
                    {
                        model.KeyworkActivityPlanDetails.ID = Guid.NewGuid();
                        ID = model.KeyworkActivityPlanDetails.ID;
                    }
                    model.KeyworkActivityPlanDetails.CreatedUserID = UserSession.userDetails.ID;
                    result = keyworkActivityPlannerBLL.AddUpdate(model, UserSession.userDetails.ID);
                    if (result > 0)
                    {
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
            return Json(new { result = result, message = message,data=ID }, JsonRequestBehavior.AllowGet);
            //return RedirectToAction("Index", "Home", new { area = "" });
        }

        [SessionAuthorize]
        public ActionResult Delete(Guid ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var keyworkActivityPlannerBLL = scope.Resolve<IKeyworkActivityPlannerBLL>();
                var result = keyworkActivityPlannerBLL.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
                }
                return Content(result.ToString());
            }
        }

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
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                    var activityLog = scope.Resolve<IActivityLogBLL>();
                    var keyworkActivityPlannerBLL = scope.Resolve<IKeyworkActivityPlannerBLL>();
                    var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();


                    var emailtemple = emailTemplateBLL.Get(null, 22).FirstOrDefault();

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
                        var aliasName = "Keywork discussion and activity planner";
                        List<MultipleAttachment> attachment = new List<MultipleAttachment>();
                        string MultipleContent = "";
                        string MultipleDate = "";

                        foreach (var data in ModelList)
                        {
                            if (1 == 1)
                            {
                                var keyworkReportDetails = new KeyworkActivityPlannerGet_Result() { LocalAthorityCareID = data.LocalAuthorityCareID };
                                if (data.NewID != Guid.Empty)
                                {
                                    keyworkReportDetails = keyworkActivityPlannerBLL.Get(UserSession.userDetails.ID, data.NewID, data.LocalAuthorityCareID).FirstOrDefault();
                                }
                                keyworkReportDetails = keyworkReportDetails == null ? new KeyworkActivityPlannerGet_Result() { LocalAthorityCareID = data.LocalAuthorityCareID } : keyworkReportDetails;
                                body = body.Replace("{FromDate}", keyworkReportDetails.FromDate.HasValue ? keyworkReportDetails.FromDate.Value.ToString("d") : "");
                                body = body.Replace("{ToDate}", keyworkReportDetails.ToDate.HasValue ? keyworkReportDetails.ToDate.Value.ToString("d") : "");
                                body = body.Replace("{ClientName}", keyworkReportDetails.UserName);

                                string url = "";
                                if (keyworkReportDetails.ID == Guid.Empty)
                                {
                                    subject = "Keywork discussion and activity planner template";
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", ID = keyworkReportDetails.ID, LocalAuthorityCareID = keyworkReportDetails.LocalAthorityCareID, type = Convert.ToInt32(enumReportType.KeyworkReport) });
                                }
                                else
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Add", "KeyworkActivityPlanner", new { area = "TeamDashboard", ID = keyworkReportDetails.ID, LocalAuthorityCareID = keyworkReportDetails.LocalAthorityCareID, viewType = "view" });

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
                                    MultipleContent += "<b style='color:red'>Date : </b> " + (keyworkReportDetails.FromDate.HasValue ? keyworkReportDetails.FromDate.Value.ToString("d") : "-") + " to " + (keyworkReportDetails.ToDate.HasValue ? keyworkReportDetails.ToDate.Value.ToString("d") : "-") + "<br />";
                                    MultipleContent += url + "<br /><br />";
                                }
                                body = body.Replace("{ChildName}", localAuthority.Name);
                                body = body.Replace("{CompanyName}", UserSession.ClientName);
                                subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                                MultipleDate += (keyworkReportDetails.FromDate.HasValue ? keyworkReportDetails.FromDate.Value.ToString("d") : "") + " - " + (keyworkReportDetails.ToDate.HasValue ? keyworkReportDetails.ToDate.Value.ToString("d") : "") + ",";
                                //WeeklyReportModels model1 = new WeeklyReportModels();
                                //var data = keyworkReportDetails;
                                //if (data != null && data.ID > 0)
                                //{
                                //    model1 = new WeeklyReportBLL().Get(data.ID, null, NewID: null);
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
                                    AttachmentFile = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.KeyworkReport), keyworkReportDetails.LocalAthorityCareID, keyworkReportDetails.ID, UserID: UserSession.userDetails.ID),
                                    FileName = (keyworkReportDetails.FromDate.HasValue ? keyworkReportDetails.FromDate.Value.ToString("d") : "") + " - " + (keyworkReportDetails.ToDate.HasValue ? keyworkReportDetails.ToDate.Value.ToString("d") : "") + ".pdf"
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


        public ActionResult PrintPDF(Guid? ID, Guid? LocalAuthorityCareID, string viewType)
        {
            //if ((ID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
            if (1 == 1)
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var keyworkActivityPlannerBLL = scope.Resolve<IKeyworkActivityPlannerBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new KeyworkActivtiyPlannerAddModel();
                        model.type = viewType;
                        var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        if (localAuthorityDetails != null && localAuthorityDetails.IsEndedPlacement)
                            UserSession.Current.IsEndedPlacement = true;
                        if (ID.HasValue)
                        {
                            model.KeyworkActivityPlanDetails = keyworkActivityPlannerBLL.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                        }
                        else
                        {
                            model.KeyworkActivityPlanDetails = new KeyworkActivityPlannerGet_Result();
                            model.KeyworkActivityPlanDetails.LocalAthorityCareID = LocalAuthorityCareID.Value;
                        }
                        model.type = viewType;
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();

                        var lstKeyworkActivityPlanActivity = keyworkActivityPlannerBLL.GetActivityDetails(ID);
                        model.lstKeyworkActivityPlanActivity1 = lstKeyworkActivityPlanActivity.Where(c => c.KeyworkActivityID != 19 && c.KeyworkActivityID != 20).ToList();

                        model.lstKeyworkActivityPlanActivity2 = lstKeyworkActivityPlanActivity.Where(c => c.KeyworkActivityID == 19 || c.KeyworkActivityID == 20).ToList();


                        var lstKeyworkActivityPlanActivityDiscussion = keyworkActivityPlannerBLL.GetDiscussionDetails(ID);
                        model.lstKeyworkActivityPlanActivityDiscussion1 = lstKeyworkActivityPlanActivityDiscussion.Where(c => c.KeyworkActivityDiscussionID != 17 && c.KeyworkActivityDiscussionID != 18).ToList();

                        model.lstKeyworkActivityPlanActivityDiscussion2 = lstKeyworkActivityPlanActivityDiscussion.Where(c => c.KeyworkActivityDiscussionID == 17 || c.KeyworkActivityDiscussionID == 18).ToList();
                        model.lstSelectedDiscussionCount = keyworkActivityPlannerBLL.SelectedKeyworkActivities(LocalAuthorityCareID.Value, 1);
                        model.lstSelectedActivitiesCount = keyworkActivityPlannerBLL.SelectedKeyworkActivities(LocalAuthorityCareID.Value, 2);

                        return View("Add", model);

                    }
                    //else
                    //{
                    //    return RedirectToAction("Index", "Home", new { area = "" });
                    //}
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