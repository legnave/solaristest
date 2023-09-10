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
    public class SafetyPlanController : Controller
    {
        // GET: TeamDashboard/SafetyPlan
        private int ModuleID = 12;
        [SessionAuthorize]
        public ActionResult List(Guid LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var safetyPlan = scope.Resolve<ISafetyPlanBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))
                {
                    List<SafetyPlanGet_Result> model = new List<SafetyPlanGet_Result>();
                    ViewBag.LocalAuhorityCareID = LocalAuthorityCareID;
                    model = safetyPlan.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID);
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
        public ActionResult Add(Guid? LocalAuthorityCareID, int? ID = null, string viewType = null)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var safetyPlan = scope.Resolve<ISafetyPlanBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                try
                {
                    if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                    {
                        if (LocalAuthorityCareID.HasValue)
                        {
                            var model = new SafetyPlanGet_Result();
                            if (ID.HasValue)
                            {
                                model = safetyPlan.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                                if (string.IsNullOrEmpty(model.FullName))
                                    model.FullName = UserSession.userDetails.FullName;
                                if (!model.CreatedDate.HasValue)
                                    model.CreatedDate = DateTime.Now;
                            }
                            else
                            {
                                model = new SafetyPlanGet_Result();
                                model.FullName = UserSession.userDetails.FullName;
                                model.CreatedDate = DateTime.Now;
                            }
                            model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                            ViewBag.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod

                           
                                var userDetail = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, ModuleID, LocalAuthorityCareID).FirstOrDefault(); //ChiragRathod
                                if (userDetail != null)
                                {
                                    ViewBag.IsPublish = userDetail.IsPublish;
                                }
                                else
                                {
                                    ViewBag.IsPublish = false;
                                }
                                ViewBag.viewType = viewType;
                                if (UserSession.userDetails.IsGuestUser == true && viewType == "view" && (model.IsPublish == null || model.IsPublish == false))
                                {
                                    TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                    return RedirectToAction("List", "SafetyPlan", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
                                }
                                else if (UserSession.FromProfilePage == true && viewType == "view" && (model.IsPublish == null || model.IsPublish == false))
                                {
                                    TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                    return RedirectToAction("List", "SafetyPlan", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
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
                }
                catch (Exception ex)
                {

                }
                return RedirectToAction("Index", "Home", new { area = "" });
            }
             
        }

        [HttpPost]
        //[SessionAuthorize]
        public ActionResult Add(SafetyPlanGet_Result model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var safetyPlan = scope.Resolve<ISafetyPlanBLL>();
                string message = "";
                bool status = false;
                int result = 0;
                try
                {
                    result = safetyPlan.AddUpdate(model, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        status = true;
                        //return RedirectToAction("List", new { LocalAuthorityCareID = model.LocalAuthorityCareID });                    
                    }
                }
                catch (Exception ex)
                {
                    status = false;
                    message = ex.Message;
                }
                return Json(new { status = status, message = message, id = result }, JsonRequestBehavior.AllowGet);
                //return RedirectToAction("Add", new { LocalAuthorityCareID = model.LocalAuthorityCareID });
            }

        }

        [SessionAuthorize]
        public ActionResult ViewReport(Guid? LocalAuthorityCareID, int? ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var safetyPlan = scope.Resolve<ISafetyPlanBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = safetyPlan.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                        if (model == null)
                        {
                            model = new SafetyPlanGet_Result();
                            model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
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
        public ActionResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var safetyPlan = scope.Resolve<ISafetyPlanBLL>();
                var result = safetyPlan.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
                }
                return Content(result.ToString());
            }                
        }

        [SessionAuthorize]
        public ActionResult Print(Guid? LocalAuthorityCareID, int? ID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var safetyPlan = scope.Resolve<ISafetyPlanBLL>();
                var model = new SafetyPlanGet_Result();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        model = safetyPlan.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                        if (model == null)
                        {
                            model = new SafetyPlanGet_Result();
                            model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        }
                    }
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                }
                ViewBag.viewType = viewType;
                return View(model);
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
                    var safetyPlan = scope.Resolve<ISafetyPlanBLL>();


                    var result = false; Guid? LocalAuthorityCareID = null;
                    var emailtemple = emailTemplateBLL.Get(null, 15).FirstOrDefault();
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

                            if (1 == 1)
                            {
                                var details = safetyPlan.Get(UserSession.userDetails.ID, data.ID, null).FirstOrDefault();
                                details = details == null ? new SafetyPlanGet_Result() { LocalAuthorityCareID = data.LocalAuthorityCareID } : details;
                                LocalAuthorityCareID = details.LocalAuthorityCareID;
                                body = body.Replace("{CurrentLevelOfPhysical}", details.CurrentLevelOfPhysical);
                                body = body.Replace("{DateOfReview}", details.DateOfReview);
                                body = body.Replace("{EmotionalRiskWithoutIntervention}", details.EmotionalRiskWithoutIntervention);
                                body = body.Replace("{SafetyPlanForWhatRisk}", details.SafetyPlanForWhatRisk);
                                body = body.Replace("{KeyWorker}", details.KeyWorker);
                                body = body.Replace("{KeyWorkerEmail}", details.KeyWorkerEmail);
                                body = body.Replace("{SocialWorker}", details.SocialWorker);
                                body = body.Replace("{SocialWorkerEmail}", details.SocialWorkerEmail);
                                body = body.Replace("{SolicitorsContact}", details.SolicitorsContact);
                                body = body.Replace("{SolicitorsContactEmail}", details.SolicitorsContactEmail);
                                body = body.Replace("{GP}", details.GP);
                                body = body.Replace("{GpEmail}", details.GpEmail);
                                body = body.Replace("{PoliceContact}", details.PoliceContact);
                                body = body.Replace("{PoliceContactEmail}", details.PoliceContactEmail);
                                body = body.Replace("{SolicitorsContact}", details.SolicitorsContact);
                                body = body.Replace("{SolicitorsContactEmail}", details.SolicitorsContactEmail);
                                body = body.Replace("{MisperUnit}", details.MisperUnit);
                                body = body.Replace("{MisperUnitEmail}", details.MisperUnitEmail);
                                body = body.Replace("{Yos}", details.Yos);
                                body = body.Replace("{PoliceContactEmail}", details.PoliceContactEmail);
                                body = body.Replace("{YosEmail}", details.YosEmail);
                                body = body.Replace("{CurrentEmotionalRisk}", details.CurrentEmotionalRisk);
                                body = body.Replace("{CurrentRiskBahaviour}", details.CurrentRiskBahaviour);
                                body = body.Replace("{PeopleResourcesToRisk}", details.PeopleResourcesToRisk);
                                body = body.Replace("{MeasuresTakenToManageRisk}", details.MeasuresTakenToManageRisk);
                                body = body.Replace("{TimeFrameToActionRisk}", details.TimeFrameToActionRisk);
                                body = body.Replace("{ReportDueDate}", details.ReportDueDate.HasValue ? details.ReportDueDate.Value.ToString("d") : "");
                                string url = "";
                                if (data.ID == 0 && (data.NewID == null || data.NewID == Guid.Empty))
                                {
                                    subject = "Safety Plan Template";
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", NewID = details.ID, LocalAuthorityCareID = details.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.SafetyPlan) });
                                }
                                else
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "SafetyPlan", new { area = "TeamDashboard", ID = details.ID, LocalAuthorityCareID = details.LocalAuthorityCareID, viewType = "view" });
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
                                    MultipleContent += "<b style='color:red'>Date : </b> " + details.DateOfReview + "<br />";
                                    MultipleContent += url + "<br /><br />";
                                }
                                body = body.Replace("{ChildName}", localAuthority.Name);
                                body = body.Replace("{CompanyName}", UserSession.ClientName);
                                subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                                MultipleDate += details.DateOfReview + ",";
                                attachment.Add(new MultipleAttachment()
                                {
                                    AttachmentFile = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.SafetyPlan), details.LocalAuthorityCareID, NewID: details.ID, UserID: UserSession.userDetails.ID),
                                    FileName = details.DateOfReview + ".pdf"
                                });
                            }
                        }
                        if (body.Contains("{Dates}"))
                        {
                            body = body.Replace("{Dates}", MultipleContent);
                        }
                        subject = subject.Replace("{Dates}", MultipleDate);
                        var serverdetails = mailServerDetails.Get();
                        result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Safely Plans", _attachments: attachment);
                        activityLog.Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: LocalAuthorityCareID);
                        return result;
                    }
                }

            }
            catch (Exception ex)
            { }
                return false;
            
                
        }

        [SessionAuthorize]
        public ActionResult DownloadFile(Guid? LocalAuthorityCareID, int? ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var safetyPlan = scope.Resolve<ISafetyPlanBLL>();
                var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var model = new SafetyPlanGet_Result();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                        var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                        logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                        Session["ClientLogo"] = logo;
                        if (LocalAuthorityCareID.HasValue)
                        {
                            if (ID.HasValue)
                            {
                                model = new BLL.SafetyPlanBLL().Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                                ViewBag.viewType = enumPermissionType.View.ToString();
                            }
                            if (model == null)
                            {
                                model = new SafetyPlanGet_Result();
                                model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                                ViewBag.viewType = "";
                            }
                            //ViewBag.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod

                            var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                            var userDetail = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, ModuleID, LocalAuthorityCareID).FirstOrDefault(); //ChiragRathod
                            if (userDetail != null)
                            {
                                ViewBag.IsPublish = userDetail.IsPublish;
                            }
                            else
                            {
                                ViewBag.IsPublish = false;
                            }
                            var localAuthority = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                            if (localAuthority != null)
                            {
                                UserSession.Current.Name = localAuthority.Name;
                                UserSession.Current.IsEndedPlacement = localAuthority.IsEndedPlacement;
                            }
                            return View("Add", model);
                        }
                    
                        
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                }
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/SafetyPlan/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "SafetyPlanReport.pdf");
            }
              
        }

        public ActionResult PrintPDF(Guid? LocalAuthorityCareID, int? ID = null, string viewType = null)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var safetyPlan = scope.Resolve<ISafetyPlanBLL>();
                try
                {
                    //if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                    if (1 == 1)
                    {

                            var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                            var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                            logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                            Session["ClientLogo"] = logo;
                            if (LocalAuthorityCareID.HasValue)
                            {
                                var model = new SafetyPlanGet_Result();
                                if (ID.HasValue)
                                {
                                    model = safetyPlan.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                                    ViewBag.viewType = viewType;
                                }
                                if (model == null)
                                {
                                    model = new SafetyPlanGet_Result();
                                    model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                                    ViewBag.viewType = "";
                                }
                                //ViewBag.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod

                                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                                var userDetail = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, ModuleID, LocalAuthorityCareID).FirstOrDefault(); //ChiragRathod
                                if (userDetail != null)
                                {
                                    ViewBag.IsPublish = userDetail.IsPublish;
                                }
                                else
                                {
                                    ViewBag.IsPublish = false;
                                }
                                var localAuthority = new LocalAuthorityCareListBLL().Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                                if (localAuthority != null)
                                {
                                    UserSession.Current.Name = localAuthority.Name;
                                    UserSession.Current.IsEndedPlacement = localAuthority.IsEndedPlacement;
                                }
                                return View("Add", model);
                            }
                        

                    }
                    else
                    {
                        TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                    }
                }
                catch (Exception ex)
                {

                }
                return RedirectToAction("Index", "Home", new { area = "" });
            }
               
        }
    }
}
