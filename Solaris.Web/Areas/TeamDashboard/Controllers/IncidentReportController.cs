using Solaris.BLL.TeamDashboard;
using Solaris.DAL;
using Solaris.Web.Extension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.Modal.Models;
using Solaris.Web.Helpers;
using Solaris.BLL;
using Solaris.Web.Models;
using System.Threading.Tasks;
using Solaris.BLL.Admin;
using Solaris.Common;
using Solaris.BLL.Account;
using Autofac;

namespace Solaris.Web.Areas.TeamDashboard.Controllers
{
    public class IncidentReportController : Controller
    {
        private int ModuleID = 10;
        // GET: TeamDashboard/IncidentReport
        [SessionAuthorize]
        public ActionResult Add(Guid? LocalAuthorityCareID, Guid? ID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var incidentReportBll = scope.Resolve<IIncidentReportBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                try
                {
                    if ((ID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                    {
                        if (LocalAuthorityCareID.HasValue)
                        {
                            var model = new IncidentReportViewModels();
                            model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                            if (ID.HasValue)
                            {
                                model.incidentReportDetails = incidentReportBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID).FirstOrDefault();
                                if (model.incidentReportDetails == null)
                                {
                                    return RedirectToAction("Index", "Home", new { area = "" });
                                }
                                if (string.IsNullOrEmpty(model.incidentReportDetails.FullName))
                                    model.incidentReportDetails.FullName = UserSession.userDetails.FullName;
                                if (!model.incidentReportDetails.CreatedDate.HasValue)
                                    model.incidentReportDetails.CreatedDate = DateTime.Now;
                            }
                            else
                            {
                                model.incidentReportDetails.DateOfIncident = DateTime.UtcNow;
                                model.incidentReportDetails.FullName = UserSession.userDetails.FullName;
                                model.incidentReportDetails.CreatedDate = DateTime.Now;
                            }
                            model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                            model.viewType = viewType;



                            var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 10).FirstOrDefault();
                            if (userDetails != null)
                            {
                                model.IsPublish = userDetails.IsPublish;
                            }
                            if (UserSession.userDetails.IsGuestUser == true && viewType == "view")
                            {
                                if (model.incidentReportDetails.IsPublish == false || model.incidentReportDetails.IsPublish == null)
                                {
                                    TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                    return RedirectToAction("List", "IncidentReport", new { LocalAuthorityCareID = LocalAuthorityCareID });
                                }
                            }
                            else if (UserSession.FromProfilePage == true && viewType == "view")
                            {
                                if (model.incidentReportDetails.IsPublish == false || model.incidentReportDetails.IsPublish == null)
                                {
                                    TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                    return RedirectToAction("List", "IncidentReport", new { LocalAuthorityCareID = LocalAuthorityCareID });
                                }
                            }
                            return View(model);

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
        public ActionResult Add(IncidentReportViewModels model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var incidentReportBll = scope.Resolve<IIncidentReportBLL>();
                bool status = false;
                string message = "";
                var result = 0;
                try
                {
                    model.incidentReportDetails.LocalAuthorityCareID = model.LocalAuthorityCareID;
                    if (model.incidentReportDetails.IsPublish.HasValue && model.incidentReportDetails.IsPublish.Value == true)
                    {
                        model.incidentReportDetails.PublishDate = DateTime.Now;
                    }
                    result = incidentReportBll.AddUpdate(model.incidentReportDetails, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        status = true;
                        //if (model.actionType == "New")
                        //{
                        //    return RedirectToAction("Add", new { LocalAuthorityCareID = model.LocalAuthorityCareID });
                        //}
                        //else
                        //{
                        //    return RedirectToAction("List", new { LocalAuthorityCareID = model.LocalAuthorityCareID });
                        //}

                    }
                    else if (result == -401)
                    {
                        message = Resources.Resources.PreviousRecordNotCompleted;
                    }
                }
                catch (Exception ex)
                {
                    status = false;
                    message = ex.Message;
                }
                //return RedirectToAction("Add", new { LocalAuthorityCareID = model.LocalAuthorityCareID });
                return Json(new { status = status, message = message, id = result }, JsonRequestBehavior.AllowGet);
            }
        }

        [SessionAuthorize]
        public ActionResult ViewReport(Guid? LocalAuthorityCareID)
        {
            //if (LocalAuthorityCareID.HasValue)
            //{
            //    var model = incidentReportBll.Get(null, LocalAuthorityCareID).FirstOrDefault();
            //    if (model == null)
            //    {
            //        model = new IncidentReportDetailsGet_Result();
            //        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
            //    }
            //    return View(model);
            //}
            //return RedirectToAction("Index", "Home", new { area = "" });
            return View();
        }

        [SessionAuthorize]
        public ActionResult List(Guid LocalAuthorityCareID)
        {
            try
            {
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    IncidentReportViewModels model = new IncidentReportViewModels();
                    model.LocalAuthorityCareID = LocalAuthorityCareID;
                    model.lstIncidentReports = new Solaris.BLL.IncidentReportBLL().Get(UserSession.userDetails.ID, null, LocalAuthorityCareID);
                    return View(model);
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                }
            }
            catch (Exception ex)
            { }
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        [HttpPost]
        [SessionAuthorize]
        public async Task<bool> SendReport(IncidentReportViewModels model, List<EmailSendModel> ModelList = null)
        {
            var result = false;
            Guid? LocalAuthorityCareID = null;
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                var activityLog = scope.Resolve<IActivityLogBLL>();
                var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                var incidentReportBll = scope.Resolve<IIncidentReportBLL>();


                var emailtemple = emailTemplateBLL.Get(null, 4).FirstOrDefault();

                if (emailtemple.Active == true)
                {
                    if (model != null && model.incidentReportDetails != null && model.LocalAuthorityCareID != Guid.Empty)
                    {
                        ModelList = new List<EmailSendModel>();
                        ModelList.Add(new EmailSendModel() { ID = model.incidentReportDetails.ID, ToEmail = model.ToEmail, LocalAuthorityCareID = model.LocalAuthorityCareID });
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
                            var incidentDetais = incidentReportBll.Get(UserSession.userDetails.ID, data.ID, null).FirstOrDefault();
                            incidentDetais = incidentDetais == null ? new IncidentReportDetailsGet_Result() { LocalAuthorityCareID = data.LocalAuthorityCareID, DateOfIncident = DateTime.Now } : incidentDetais;
                            LocalAuthorityCareID = incidentDetais.LocalAuthorityCareID;
                            body = body.Replace("{NameOfYoungPerson}", incidentDetais.NameOfYoungPerson);
                            body = body.Replace("{StaffOnDuty}", incidentDetais.StaffOnDuty);
                            body = body.Replace("{DateOfIncident}", incidentDetais.DateOfIncident.ToString("d"));
                            body = body.Replace("{NameOfOtherInvolved}", incidentDetais.NameOfOtherInvolved);
                            body = body.Replace("{UnitAddress}", incidentDetais.UnitAddress);
                            body = body.Replace("{LedUpToTheIncident}", incidentDetais.LedUpToTheIncident);
                            body = body.Replace("{NarrateIncident}", incidentDetais.NarrateIncident);
                            body = body.Replace("{UnitManager}", incidentDetais.UnitManager);
                            body = body.Replace("{UnitManegerName}", incidentDetais.UnitManegerName);
                            body = body.Replace("{UnitManegerDateTime}", incidentDetais.UnitManegerDateTime.HasValue ? incidentDetais.UnitManegerDateTime.Value.ToString("d") : "-");
                            body = body.Replace("{Police}", incidentDetais.Police);
                            body = body.Replace("{PoliceDateTime}", incidentDetais.PoliceDateTime.HasValue ? incidentDetais.PoliceDateTime.Value.ToString("d") : "-");
                            body = body.Replace("{SocialWorker}", incidentDetais.SocialWorker);
                            body = body.Replace("{SocialWorkerDateTime}", incidentDetais.SocialWorkerDateTime.HasValue ? incidentDetais.SocialWorkerDateTime.Value.ToString("d") : "-");
                            body = body.Replace("{YoungPersonName}", incidentDetais.YoungPersonName);
                            body = body.Replace("{YoungPersonRelationship}", incidentDetais.YoungPersonRelationship);
                            body = body.Replace("{YoungPersonDateTime}", incidentDetais.YoungPersonDateTime.HasValue ? incidentDetais.YoungPersonDateTime.Value.ToString("d") : "-");
                            body = body.Replace("{WitnessName}", incidentDetais.WitnessName);
                            body = body.Replace("{ManagerName}", incidentDetais.ManagerName);
                            body = body.Replace("{JobTitle}", incidentDetais.JobTitle);
                            body = body.Replace("{ManagerComment}", incidentDetais.ManagerComment);
                            body = body.Replace("{ManagerName1}", incidentDetais.ManagerName1);
                            body = body.Replace("{ManagerDate1}", incidentDetais.ManagerDate1.HasValue ? incidentDetais.ManagerDate1.Value.ToString("d") : "-");
                            body = body.Replace("{ManagerName2}", incidentDetais.ManagerName2);
                            body = body.Replace("{ManagerDate2}", incidentDetais.ManagerDate2.HasValue ? incidentDetais.ManagerDate2.Value.ToString("d") : "-");
                            body = body.Replace("{WitnessSignature1}", incidentDetais.WitnessSignature1);
                            body = body.Replace("{WitnessSignatureDate1}", incidentDetais.WitnessSignatureDate1.HasValue ? incidentDetais.WitnessSignatureDate1.Value.ToString("d") : "-");
                            body = body.Replace("{WitnessSignature2}", incidentDetais.WitnessSignature2);
                            body = body.Replace("{WitnessSignatureDate2}", incidentDetais.WitnessSignatureDate2.HasValue ? incidentDetais.WitnessSignatureDate2.Value.ToString("d") : "-");
                            body = body.Replace("{WitnessSignature3}", incidentDetais.WitnessSignature3);
                            body = body.Replace("{WitnessSignatureDate3}", incidentDetais.WitnessSignatureDate3.HasValue ? incidentDetais.WitnessSignatureDate3.Value.ToString("d") : "-");
                            body = body.Replace("{ReportDueDate}", incidentDetais.ReportDueDate.HasValue ? incidentDetais.ReportDueDate.Value.ToString("d") : "-");
                            string url = "";
                            if (incidentDetais.NewID == Guid.Empty)
                            {
                                subject = "Incident Report Template";
                                url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", @ID = incidentDetais.NewID, LocalAuthorityCareID = incidentDetais.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.InsidentReport) });
                            }
                            else
                                url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "IncidentReport", new { area = "TeamDashboard", ID = incidentDetais.NewID, LocalAuthorityCareID = incidentDetais.LocalAuthorityCareID });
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
                                MultipleContent += "<b style='color:red'>Date : </b> " + incidentDetais.DateOfIncident.ToString("d") + "<br />";
                                MultipleContent += url + "<br /><br />";
                            }
                            body = body.Replace("{ChildName}", localAuthority.Name);
                            body = body.Replace("{CompanyName}", UserSession.ClientName);
                            subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                            MultipleDate += incidentDetais.DateOfIncident.ToString("d") + ",";

                            //var model1 = new IncidentReportViewModels();

                            //model1.incidentReportDetails = incidentDetais;

                            //model.LocalAuthorityCareID = model1.incidentReportDetails.LocalAuthorityCareID;
                            //var userDetails = new Solaris.BLL.Account.UserDetailsBLL().UsersPermissionGet(UserSession.userDetails.ID, 10).FirstOrDefault();
                            //if (userDetails != null)
                            //{
                            //    model.IsPublish = userDetails.IsPublish;
                            //}
                            //var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/IncidentReport/Print.cshtml", model1);
                            //attachment = CommonExtensions.ConvertToPdf(html);
                            attachment.Add(new MultipleAttachment()
                            {
                                AttachmentFile = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.InsidentReport), incidentDetais.LocalAuthorityCareID, incidentDetais.NewID, UserID: UserSession.userDetails.ID),
                                FileName = incidentDetais.DateOfIncident.ToString("d") + ".pdf"
                            });
                        }
                    }
                    if (body.Contains("{Dates}"))
                    {
                        body = body.Replace("{Dates}", MultipleContent);
                    }
                    subject = subject.Replace("{Dates}", MultipleDate);
                    var serverdetails = mailServerDetails.Get();
                    result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Incident Reports", _attachments: attachment);
                    activityLog.Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: LocalAuthorityCareID);
                }
                return result;
            }
        }

        [SessionAuthorize]
        public ActionResult Print(Guid? ID, Guid? LocalAuthorityCareID, string viewType = "")
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var incidentReportBll = scope.Resolve<IIncidentReportBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                try
                {
                    if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                    {
                        if (LocalAuthorityCareID.HasValue)
                        {
                            var localAuthority = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                            setUserSession(localAuthority);

                            var model = new IncidentReportViewModels();
                            if (ID.HasValue)
                            {
                                model.incidentReportDetails = incidentReportBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID).FirstOrDefault();
                            }
                            model.LocalAuthorityCareID = LocalAuthorityCareID.Value;

                            var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 10).FirstOrDefault();
                            if (userDetails != null)
                            {
                                model.IsPublish = userDetails.IsPublish;
                            }
                            model.viewType = viewType;
                            return View(model);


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

        [SessionAuthorize]
        public ActionResult Delete(int ID)
        {
            var result = new Solaris.BLL.IncidentReportBLL().Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
            if (result > 0)
            {
                TempData["SuccessMsg"] = "Report deleted successfully!";
            }
            return Content(result.ToString());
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
                var incidentReportBll = scope.Resolve<IIncidentReportBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var model = new IncidentReportViewModels();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    var localAuthority = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                    if (ID.HasValue)
                    {
                        model.incidentReportDetails = incidentReportBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID).FirstOrDefault();
                    }
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                }
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/IncidentReport/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "IncidentReport.pdf");
            }
        }

        public ActionResult PrintPDF(Guid? LocalAuthorityCareID, Guid? ID, string viewType)
        {
            try
            {
                //if ((ID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                if (1 == 1)
                {
                    using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                    {
                        var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                        var incidentReportBll = scope.Resolve<IIncidentReportBLL>();
                        var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                        var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                        logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                        Session["ClientLogo"] = logo;
                        if (LocalAuthorityCareID.HasValue)
                        {
                            var model = new IncidentReportViewModels();
                            model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                            if (model != null && model.localAuthorityDetails != null && model.localAuthorityDetails.IsEndedPlacement)
                                UserSession.Current.IsEndedPlacement = true;
                            if (ID.HasValue)
                            {
                                model.incidentReportDetails = incidentReportBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID).FirstOrDefault();
                                if (model.incidentReportDetails == null)
                                {
                                    return RedirectToAction("Index", "Home", new { area = "" });
                                }
                                model.viewType = viewType;
                            }
                            else
                            {
                                model.incidentReportDetails.DateOfIncident = DateTime.UtcNow;
                                model.viewType = "";
                            }
                            model.LocalAuthorityCareID = LocalAuthorityCareID.Value;

                            var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                            var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 10).FirstOrDefault();
                            if (userDetails != null)
                            {
                                model.IsPublish = userDetails.IsPublish;
                            }
                            return View("Add", model);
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
}
