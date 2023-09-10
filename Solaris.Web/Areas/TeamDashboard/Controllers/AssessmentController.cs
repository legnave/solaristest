using Autofac;
using Newtonsoft.Json;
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
    public class AssessmentController : Controller
    {
        private int ModuleID = 23;
        // GET: TeamDashboard/Assessment
        [SessionAuthorize]
        public ActionResult Index(Guid? LocalAuthorityCareID, Guid? UserID = null, int Mode = 1, string viewType = "", bool IsProfilePage = false)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var assessmentBLL = scope.Resolve<IAssessment>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var assessmentUserBLL = scope.Resolve<IAssessmentUserBLL>();


                if ((UserID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        AssessmentModel objAM = new AssessmentModel();
                        objAM.LstQuestionCategory = assessmentBLL.GetQuestionCategory();
                        objAM.LstQuestionType = assessmentBLL.GetQuestionType();
                        objAM.LstAnswerRequired = assessmentBLL.GetAnswerRequired();
                        objAM.LstAnswer = assessmentBLL.GetAnswer(0);
                        objAM.LstSubAnswer = assessmentBLL.GetSubAnswer(0);
                        objAM.AnsModel = new AnswerModel();
                        objAM.AnsModel.LstUserAnswer = new List<UserAnswer>();
                        objAM.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        objAM.AssmetUser = new AssessmentUser();
                        var objAU = assessmentUserBLL.GetAssessmentUser(UserSession.userDetails.ID, null, null, LocalAuthorityCareID);
                        if (objAU != null)
                        {
                            objAM.AssmetUser = JsonConvert.DeserializeObject<AssessmentUser>(JsonConvert.SerializeObject(objAU));
                            var objUAR = assessmentBLL.GetUserAnswer(objAU.UID);
                            objAM.AnsModel.LstUserAnswer = JsonConvert.DeserializeObject<List<UserAnswer>>(JsonConvert.SerializeObject(objUAR));
                            if (string.IsNullOrEmpty(objAU.FullName))
                                objAM.FullName = objAU.FullName;
                            else
                                objAM.FullName = UserSession.userDetails.FullName;
                            if (!objAU.CreatedDate.HasValue)
                                objAM.AssmetUser.CreatedDate = DateTime.Now;
                        }
                        else
                        {
                            objAM.FullName = UserSession.userDetails.FullName;
                            objAM.AssmetUser.CreatedDate = DateTime.Now;
                        }
                        //if (UserID.HasValue)
                        //{
                        //    var objAU = assessmentUserBLL.GetAssessmentUser(null, UserID);
                        //    if (objAU != null)
                        //    {
                        //        objAM.AssmetUser = JsonConvert.DeserializeObject<AssessmentUser>(JsonConvert.SerializeObject(objAU));
                        //        var objUAR = assessmentBLL.GetUserAnswer(objAU.UID);
                        //        objAM.AnsModel.LstUserAnswer = JsonConvert.DeserializeObject<List<UserAnswer>>(JsonConvert.SerializeObject(objUAR));
                        //    }
                        //    else {
                        //        return RedirectToAction("Index", "Home", new { area = "" });
                        //    }
                        //}

                        ViewBag.Mode = Mode;

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 23).FirstOrDefault();
                        if (userDetails != null)
                        {
                            objAM.IsPublish = userDetails.IsPublish;
                        }
                        objAM.AssmetUser.Name = UserSession.Current.Name;
                        objAM.AssmetUser.DOB = UserSession.Current.DOB;
                        if (UserSession.userDetails.IsGuestUser == true && viewType == "view" && (objAM.AssmetUser.IsPublish == null || objAM.AssmetUser.IsPublish == false))
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            if (IsProfilePage == true)
                                return RedirectToAction("ViewProfile", "Home", new { area = "", localAuthorityCareID = LocalAuthorityCareID });
                            else
                                return RedirectToAction("TeamDashboard", "Home", new { area = "", localAuthorityCareID = LocalAuthorityCareID });
                        }
                        else if (UserSession.FromProfilePage == true && viewType == "view" && (objAM.AssmetUser.IsPublish == null || objAM.AssmetUser.IsPublish == false))
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            if (IsProfilePage == true)
                                return RedirectToAction("ViewProfile", "Home", new { area = "", localAuthorityCareID = LocalAuthorityCareID });
                            else
                                return RedirectToAction("TeamDashboard", "Home", new { area = "", localAuthorityCareID = LocalAuthorityCareID });
                        }
                        return View("Index", objAM);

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
        public ActionResult SaveAssessment(AssessmentUser AssmetUser, List<UserAnswer> LstUserAnswer, List<SubAnswer> LstSubAnswer, Guid LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var assessmentBLL = scope.Resolve<IAssessment>();
                var assessmentUserBLL = scope.Resolve<IAssessmentUserBLL>();

                bool status = false;
                string message = "";
                int UID = 0;
                try
                {
                    AssmetUser.LocalAuthorityCareID = LocalAuthorityCareID;
                    UID = assessmentUserBLL.AddUpdate(AssmetUser, UserSession.userDetails.ID);
                    assessmentBLL.DeleteUserAnswer(UID);
                    foreach (UserAnswer objUA in LstUserAnswer)
                    {
                        if (objUA.AID != 0)
                        {
                            objUA.UserID = UID;
                            if (LstSubAnswer.Where(c => c.AID == objUA.AID).Count() > 0)
                            {
                                foreach (SubAnswer objSA in LstSubAnswer)
                                {
                                    if (objSA.AID == objUA.AID && objSA.SAID != 0)
                                    {
                                        objUA.SAID = objSA.SAID;
                                        var result = assessmentBLL.AddUpdate(objUA);
                                    }
                                }
                            }
                            else
                            {
                                var result = assessmentBLL.AddUpdate(objUA);
                                status = true;
                                TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    status = false;
                    message = ex.Message;
                }
                return Json(new { status = status, message = message, id = UID }, JsonRequestBehavior.AllowGet);
                //return RedirectToAction("Index", new { LocalAuthorityCareID = LocalAuthorityCareID });
            }
        }

        [SessionAuthorize]
        public ActionResult ViewAssessment(Guid UserID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var assessmentBLL = scope.Resolve<IAssessment>();
                var assessmentUserBLL = scope.Resolve<IAssessmentUserBLL>();

                AssessmentModel objAM = new AssessmentModel();
                var objAU = assessmentUserBLL.GetAssessmentUser(UserSession.userDetails.ID, null, UserID);

                if (objAU != null)
                {
                    objAM.AssmetUser.Name = UserSession.Current.Name;
                    objAM.AssmetUser.DOB = UserSession.Current.DOB;
                    objAM.AssmetUser = JsonConvert.DeserializeObject<AssessmentUser>(JsonConvert.SerializeObject(objAU));
                    objAM.LstQuestionCategory = assessmentBLL.GetQuestionCategory();
                    objAM.LstQuestionType = assessmentBLL.GetQuestionType();
                    objAM.LstAnswerRequired = assessmentBLL.GetAnswerRequired();
                    objAM.LstAnswer = assessmentBLL.GetAnswer(0);
                    objAM.LstSubAnswer = assessmentBLL.GetSubAnswer(0);
                    objAM.AnsModel = new AnswerModel();
                    objAM.AnsModel.LstUserAnswer = new List<UserAnswer>();
                    var objUAR = assessmentBLL.GetUserAnswer(objAU.UID);
                    objAM.AnsModel.LstUserAnswer = JsonConvert.DeserializeObject<List<UserAnswer>>(JsonConvert.SerializeObject(objUAR));

                    return View("Index", objAM);
                }
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        [SessionAuthorize]
        public ActionResult AssessmentList(Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var assessmentUserBLL = scope.Resolve<IAssessmentUserBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))  //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new AssessmentModel();
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        model.lstAU = assessmentUserBLL.GetAssessmentUserList(LocalAuthorityCareID);
                        return View("AssessmentList", model);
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
        public ActionResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var assessmentUserBLL = scope.Resolve<IAssessmentUserBLL>();
                var result = assessmentUserBLL.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
                }
                return Content(result.ToString());
            }
        }

        [SessionAuthorize]
        public ActionResult DownloadFile(Guid? LocalAuthorityCareID, Guid? UserID = null, int Mode = 1, string viewType = "")
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var assessmentBLL = scope.Resolve<IAssessment>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>(); 
                var assessmentUserBLL = scope.Resolve<IAssessmentUserBLL>();


                AssessmentModel objAM = new AssessmentModel();
                if ((UserID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {

                        objAM.LstQuestionCategory = assessmentBLL.GetQuestionCategory();
                        objAM.LstQuestionType = assessmentBLL.GetQuestionType();
                        objAM.LstAnswerRequired = assessmentBLL.GetAnswerRequired();
                        objAM.LstAnswer = assessmentBLL.GetAnswer(0);
                        objAM.LstSubAnswer = assessmentBLL.GetSubAnswer(0);
                        objAM.AnsModel = new AnswerModel();
                        objAM.AnsModel.LstUserAnswer = new List<UserAnswer>();
                        objAM.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        objAM.AssmetUser = new AssessmentUser();
                        var objAU = assessmentUserBLL.GetAssessmentUser(UserSession.userDetails.ID, null, null, LocalAuthorityCareID);
                        if (objAU != null)
                        {
                            objAM.AssmetUser = JsonConvert.DeserializeObject<AssessmentUser>(JsonConvert.SerializeObject(objAU));
                            var objUAR = assessmentBLL.GetUserAnswer(objAU.UID);
                            objAM.AnsModel.LstUserAnswer = JsonConvert.DeserializeObject<List<UserAnswer>>(JsonConvert.SerializeObject(objUAR));
                        }

                        ViewBag.Mode = Mode;

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 23).FirstOrDefault();
                        if (userDetails != null)
                        {
                            objAM.IsPublish = userDetails.IsPublish;
                        }
                        objAM.AssmetUser.Name = UserSession.Current.Name;
                        objAM.AssmetUser.DOB = UserSession.Current.DOB;

                    }
                }
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/Assessment/_PrintPDF.cshtml", objAM);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "AssessmentReport.pdf");
            }
        }

        public ActionResult PrintPDF(Guid? LocalAuthorityCareID, Guid? UserID = null, int Mode = 1, string viewType = "", bool IsProfilePage = false)
        {
            //if ((UserID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
            if(1==1)
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                    var assessmentBLL = scope.Resolve<IAssessment>();
                    var assessmentUserBLL = scope.Resolve<IAssessmentUserBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();



                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (LocalAuthorityCareID.HasValue)
                    {
                        AssessmentModel objAM = new AssessmentModel();
                        objAM.LstQuestionCategory = assessmentBLL.GetQuestionCategory();
                        objAM.LstQuestionType = assessmentBLL.GetQuestionType();
                        objAM.LstAnswerRequired = assessmentBLL.GetAnswerRequired();
                        objAM.LstAnswer = assessmentBLL.GetAnswer(0);
                        objAM.LstSubAnswer = assessmentBLL.GetSubAnswer(0);
                        objAM.AnsModel = new AnswerModel();
                        objAM.AnsModel.LstUserAnswer = new List<UserAnswer>();
                        objAM.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        objAM.AssmetUser = new AssessmentUser();
                        var objAU = assessmentUserBLL.GetAssessmentUser(UserSession.userDetails.ID, null, null, LocalAuthorityCareID);
                        if (objAU != null)
                        {
                            objAM.AssmetUser = JsonConvert.DeserializeObject<AssessmentUser>(JsonConvert.SerializeObject(objAU));
                            var objUAR = assessmentBLL.GetUserAnswer(objAU.UID);
                            objAM.AnsModel.LstUserAnswer = JsonConvert.DeserializeObject<List<UserAnswer>>(JsonConvert.SerializeObject(objUAR));
                        }

                        ViewBag.Mode = Mode;
                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 23).FirstOrDefault();
                        if (userDetails != null)
                        {
                            objAM.IsPublish = userDetails.IsPublish;
                        }
                        var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        if (localAuthorityDetails != null && localAuthorityDetails.IsEndedPlacement)
                            UserSession.Current.IsEndedPlacement = true;
                        //objAM.AssmetUser.Name = UserSession.Current.Name;
                        //objAM.AssmetUser.DOB = UserSession.Current.DOB;                    
                        return View("Index", objAM);
                    }
                }
                    
            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
            }
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        [HttpPost]
        [SessionAuthorize]
        public async Task<bool> SendReport(EmailSendModel model)
        {
            try
            {

                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                    var activityLog = scope.Resolve<IActivityLogBLL>();
                    var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                    var assessmentUserBLL = scope.Resolve<IAssessmentUserBLL>();


                    Guid? LocalAuthorityCareID = null;
                    var emailtemple = emailTemplateBLL.Get(null, 12).FirstOrDefault();
                    if (emailtemple.Active == true)
                    {
                        var to = model.ToEmail;
                        var cc = emailtemple.To;
                        var body = emailtemple.Body;
                        var subject = emailtemple.Subject;
                        byte[] attachment = null;
                        if (1 == 1)
                        {
                            var details = assessmentUserBLL.GetAssessmentUser(UserSession.userDetails.ID, null, UserSession.Current.NewID);
                            details = details == null ? new AssessmentUserGet_Result() : details;
                            LocalAuthorityCareID = details.LocalAuthorityCareID;
                            body = body.Replace("{DateOfAssessment}", details.DateOfAssessment.HasValue ? details.DateOfAssessment.Value.ToString("d") : DateTime.Now.ToString("d"));
                            string url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "LACNotes", new { area = "TeamDashboard", LocalAuthorityCareID = UserSession.Current.NewID, viewType = "view" });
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
                            body = body.Replace("{ChildName}", localAuthority.Name);
                            body = body.Replace("{CompanyName}", UserSession.ClientName);
                            subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                            subject = subject.Replace("{Dates}", details.DateOfAssessment.HasValue ? details.DateOfAssessment.Value.ToString("d") : DateTime.Now.ToString("d"));
                            attachment = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.IndependentLivingSkillAssessment), details.LocalAuthorityCareID, NewID: details.UID, UserID: UserSession.userDetails.ID);
                        }
                        var serverdetails = mailServerDetails.Get();
                        var result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "INDEPENDENT LIVING SKILLS ASSESSMENT", attachment: attachment);
                        activityLog.Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: LocalAuthorityCareID);
                        return result;
                    }
                }
            }
            catch (Exception ex)
            { }
            return false;
        }
    }
}