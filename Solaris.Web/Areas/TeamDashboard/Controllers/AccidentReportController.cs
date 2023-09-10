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
    public class AccidentReportController : Controller
    {
        // GET: TeamDashboard/AccidentReport
        private int ModuleID = 28;
        // GET: TeamDashboard/IncidentReport
        [SessionAuthorize]
        public ActionResult Add(Guid? LocalAuthorityCareID, Guid? ID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var accidentReportBLL = scope.Resolve<IAccidentReportBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                try
                {
                    if ((ID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                    {
                        if (LocalAuthorityCareID.HasValue)
                        {
                            var model = new AccidentReportViewModels();
                            model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                            if (ID.HasValue)
                            {

                                model.accidentReportDetails = accidentReportBLL.Get(null, LocalAuthorityCareID, UserSession.userDetails.ID, ID).FirstOrDefault();
                                if (model.accidentReportDetails == null)
                                {
                                    return RedirectToAction("Index", "Home", new { area = "" });
                                }
                                if (string.IsNullOrEmpty(model.accidentReportDetails.FullName))
                                    model.accidentReportDetails.FullName = UserSession.userDetails.FullName;
                                if (!model.accidentReportDetails.CreatedDate.HasValue)
                                    model.accidentReportDetails.CreatedDate = DateTime.Now;

                            }
                            else
                            {
                                model.accidentReportDetails.DateOfIncident = DateTime.UtcNow;
                                model.accidentReportDetails.FullName = UserSession.userDetails.FullName;
                                model.accidentReportDetails.CreatedDate = DateTime.Now;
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
                                if (model.accidentReportDetails.IsPublish == false || model.accidentReportDetails.IsPublish == null)
                                {
                                    TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                    return RedirectToAction("List", "IncidentReport", new { LocalAuthorityCareID = LocalAuthorityCareID });
                                }
                            }
                            else if (UserSession.FromProfilePage == true && viewType == "view")
                            {
                                if (model.accidentReportDetails.IsPublish == false || model.accidentReportDetails.IsPublish == null)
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
        public ActionResult Add(AccidentReportViewModels model)
        {
            bool status = false;
            string message = "";
            var result = 0;
            try
            {
                model.accidentReportDetails.LocalAuthorityCareID = model.LocalAuthorityCareID;
                if (model.accidentReportDetails.IsPublish.HasValue && model.accidentReportDetails.IsPublish.Value == true)
                {
                    model.accidentReportDetails.PublishDate = DateTime.Now;
                }
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var accidentReportBLL = scope.Resolve<IAccidentReportBLL>();
                    result = accidentReportBLL.AddUpdate(model.accidentReportDetails, UserSession.userDetails.ID);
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
            }
            catch (Exception ex)
            {
                status = false;
                message = ex.Message;
            }
            //return RedirectToAction("Add", new { LocalAuthorityCareID = model.LocalAuthorityCareID });
            return Json(new { status = status, message = message, id = result }, JsonRequestBehavior.AllowGet);
        }

        [SessionAuthorize]
        public ActionResult ViewReport(Guid? LocalAuthorityCareID)
        {
            //if (LocalAuthorityCareID.HasValue)
            //{
            //    var model = new BLL.IncidentReportBLL().Get(null, LocalAuthorityCareID).FirstOrDefault();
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
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var accidentReportBLL = scope.Resolve<IAccidentReportBLL>();
                    if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                    {
                        AccidentReportViewModels model = new AccidentReportViewModels();
                        model.LocalAuthorityCareID = LocalAuthorityCareID;
                        model.lstAccidentReports = accidentReportBLL.Get(null, LocalAuthorityCareID, UserSession.userDetails.ID);
                        return View(model);
                    }
                    else
                    {
                        TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                    }
                }
            }
            catch (Exception ex)
            { }
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        [HttpPost]
        [SessionAuthorize]
        public async Task<bool> SendReport(AccidentReportViewModels model, List<EmailSendModel> ModelList = null)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                var accidentReportBLL = scope.Resolve<IAccidentReportBLL>();
                var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                var activityLog = scope.Resolve<IActivityLogBLL>();
                var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();

                var result = false;
                var emailtemple = emailTemplateBLL.Get(null, 20).FirstOrDefault();
                Guid? LocalAuthorityCareID = null;
                if (emailtemple.Active == true)
                {
                    if (model != null && model.accidentReportDetails != null && model.LocalAuthorityCareID != Guid.Empty)
                    {
                        ModelList = new List<EmailSendModel>();
                        ModelList.Add(new EmailSendModel() { ID = model.accidentReportDetails.ID, ToEmail = model.ToEmail, LocalAuthorityCareID = model.LocalAuthorityCareID });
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
                            var accidentDetais = accidentReportBLL.Get(data.ID, null, UserSession.userDetails.ID).FirstOrDefault();
                            accidentDetais = accidentDetais == null ? new AccidentReportDetailsGet_Result() { LocalAuthorityCareID = data.LocalAuthorityCareID, DateOfIncident = DateTime.Now } : accidentDetais;
                            LocalAuthorityCareID = accidentDetais.LocalAuthorityCareID;
                            body = body.Replace("{NameOfYoungPerson}", accidentDetais.NameOfYoungPerson);
                            body = body.Replace("{StaffOnDuty}", accidentDetais.StaffOnDuty);
                            body = body.Replace("{DateOfIncident}", accidentDetais.DateOfIncident.ToString("d"));
                            body = body.Replace("{NameOfOtherInvolved}", accidentDetais.NameOfOtherInvolved);
                            body = body.Replace("{UnitAddress}", accidentDetais.UnitAddress);
                            body = body.Replace("{LedUpToTheIncident}", accidentDetais.LedUpToTheIncident);
                            body = body.Replace("{NarrateIncident}", accidentDetais.NarrateIncident);
                            body = body.Replace("{UnitManager}", accidentDetais.UnitManager);
                            body = body.Replace("{UnitManegerName}", accidentDetais.UnitManegerName);
                            body = body.Replace("{UnitManegerDateTime}", accidentDetais.UnitManegerDateTime.HasValue ? accidentDetais.UnitManegerDateTime.Value.ToString("d") : "-");
                            body = body.Replace("{Police}", accidentDetais.Police);
                            body = body.Replace("{PoliceDateTime}", accidentDetais.PoliceDateTime.HasValue ? accidentDetais.PoliceDateTime.Value.ToString("d") : "-");
                            body = body.Replace("{SocialWorker}", accidentDetais.SocialWorker);
                            body = body.Replace("{SocialWorkerDateTime}", accidentDetais.SocialWorkerDateTime.HasValue ? accidentDetais.SocialWorkerDateTime.Value.ToString("d") : "-");
                            body = body.Replace("{YoungPersonName}", accidentDetais.YoungPersonName);
                            body = body.Replace("{YoungPersonRelationship}", accidentDetais.YoungPersonRelationship);
                            body = body.Replace("{YoungPersonDateTime}", accidentDetais.YoungPersonDateTime.HasValue ? accidentDetais.YoungPersonDateTime.Value.ToString("d") : "-");
                            body = body.Replace("{WitnessName}", accidentDetais.WitnessName);
                            body = body.Replace("{ManagerName}", accidentDetais.ManagerName);
                            body = body.Replace("{JobTitle}", accidentDetais.JobTitle);
                            body = body.Replace("{ManagerComment}", accidentDetais.ManagerComment);
                            body = body.Replace("{ManagerName1}", accidentDetais.ManagerName1);
                            body = body.Replace("{ManagerDate1}", accidentDetais.ManagerDate1.HasValue ? accidentDetais.ManagerDate1.Value.ToString("d") : "-");
                            body = body.Replace("{ManagerName2}", accidentDetais.ManagerName2);
                            body = body.Replace("{ManagerDate2}", accidentDetais.ManagerDate2.HasValue ? accidentDetais.ManagerDate2.Value.ToString("d") : "-");
                            body = body.Replace("{WitnessSignature1}", accidentDetais.WitnessSignature1);
                            body = body.Replace("{WitnessSignatureDate1}", accidentDetais.WitnessSignatureDate1.HasValue ? accidentDetais.WitnessSignatureDate1.Value.ToString("d") : "-");
                            body = body.Replace("{WitnessSignature2}", accidentDetais.WitnessSignature2);
                            body = body.Replace("{WitnessSignatureDate2}", accidentDetais.WitnessSignatureDate2.HasValue ? accidentDetais.WitnessSignatureDate2.Value.ToString("d") : "-");
                            body = body.Replace("{WitnessSignature3}", accidentDetais.WitnessSignature3);
                            body = body.Replace("{WitnessSignatureDate3}", accidentDetais.WitnessSignatureDate3.HasValue ? accidentDetais.WitnessSignatureDate3.Value.ToString("d") : "-");
                            body = body.Replace("{ReportDueDate}", accidentDetais.ReportDueDate.HasValue ? accidentDetais.ReportDueDate.Value.ToString("d") : "-");
                            string url = "";
                            if (accidentDetais.NewID == Guid.Empty)
                            {
                                subject = "Incident Report Template";
                                url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", @ID = accidentDetais.NewID, LocalAuthorityCareID = accidentDetais.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.InsidentReport) });
                            }
                            else
                                url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "AccidentReport", new { area = "TeamDashboard", ID = accidentDetais.NewID, LocalAuthorityCareID = accidentDetais.LocalAuthorityCareID });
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
                                MultipleContent += "<b style='color:red'>Date : </b> " + accidentDetais.DateOfIncident.ToString("d") + "<br />";
                                MultipleContent += url + "<br /><br />";
                            }
                            body = body.Replace("{ChildName}", localAuthority.Name);
                            body = body.Replace("{CompanyName}", UserSession.ClientName);
                            subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                            MultipleDate += accidentDetais.DateOfIncident.ToString("d") + ",";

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
                                AttachmentFile = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.AccidentReport), accidentDetais.LocalAuthorityCareID, accidentDetais.NewID, UserID: UserSession.userDetails.ID),
                                FileName = accidentDetais.DateOfIncident.ToString("d") + ".pdf"
                            });
                        }
                    }
                    if (body.Contains("{Dates}"))
                    {
                        body = body.Replace("{Dates}", MultipleContent);
                    }
                    subject = subject.Replace("{Dates}", MultipleDate);
                    var serverdetails = mailServerDetails.Get();
                    result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Accident Reports", _attachments: attachment);
                    activityLog.Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: LocalAuthorityCareID);
                }
                return result;
            }
        }

        [SessionAuthorize]
        public ActionResult Print(Guid? ID, Guid? LocalAuthorityCareID, string viewType = "")
        {
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                    var accidentReportBLL = scope.Resolve<IAccidentReportBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                    if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                    {
                        if (LocalAuthorityCareID.HasValue)
                        {
                            var localAuthority = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                            setUserSession(localAuthority);

                            var model = new AccidentReportViewModels();
                            if (ID.HasValue)
                            {
                                model.accidentReportDetails = accidentReportBLL.Get(null, LocalAuthorityCareID, UserSession.userDetails.ID, ID).FirstOrDefault();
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
            }

            catch (Exception ex)
            {

            }
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        [SessionAuthorize]
        public ActionResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var accidentReportBLL = scope.Resolve<IAccidentReportBLL>();
                var result = accidentReportBLL.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = "Report deleted successfully!";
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
                var accidentReportBLL = scope.Resolve<IAccidentReportBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var model = new AccidentReportViewModels();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    var localAuthority = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                    if (ID.HasValue)
                    {
                        model.accidentReportDetails = accidentReportBLL.Get(null, LocalAuthorityCareID, UserSession.userDetails.ID, ID).FirstOrDefault();
                    }
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                }
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/AccidentReport/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "AccidentReport.pdf");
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
                        var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                        var accidentReportBLL = scope.Resolve<IAccidentReportBLL>();
                        var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();



                        var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                        logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                        Session["ClientLogo"] = logo;
                        if (LocalAuthorityCareID.HasValue)
                        {
                            var model = new AccidentReportViewModels();
                            model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                            if (model != null && model.localAuthorityDetails != null && model.localAuthorityDetails.IsEndedPlacement)
                                UserSession.Current.IsEndedPlacement = true;
                            if (ID.HasValue)
                            {
                                model.accidentReportDetails = accidentReportBLL.Get(null, LocalAuthorityCareID, UserSession.userDetails.ID, ID).FirstOrDefault();
                                if (model.accidentReportDetails == null)
                                {
                                    return RedirectToAction("Index", "Home", new { area = "" });
                                }
                                model.viewType = viewType;
                            }
                            else
                            {
                                model.accidentReportDetails.DateOfIncident = DateTime.UtcNow;
                                model.viewType = "";
                            }
                            model.LocalAuthorityCareID = LocalAuthorityCareID.Value;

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