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
    public class LacNotesController : Controller
    {
        private int ModuleID = 7;
        // GET: TeamDashboard/LacNotes
        [SessionAuthorize]
        public ActionResult Add(Guid? LocalAuthorityCareID, string viewType = null, bool IsProfilePage = false)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lacNotesBll = scope.Resolve<ILacNotesBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                try
                {
                    if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                    {
                        if (LocalAuthorityCareID.HasValue)
                        {
                            var model = lacNotesBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID).FirstOrDefault();
                            if (model == null)
                            {
                                model = new LacNotesGet_Result();
                                model.ReportDate = DateTime.UtcNow;
                                model.LocalCareAuthorityID = LocalAuthorityCareID.Value;

                                var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, ModuleID).FirstOrDefault();
                                if (userDetails != null)
                                {
                                    ViewBag.IsPublish = userDetails.IsPublish;
                                }
                                else
                                {
                                    ViewBag.IsPublish = false;
                                }
                                ViewBag.viewType = "";
                                model.FullName = UserSession.userDetails.FullName;
                                model.CreatedDate = DateTime.Now;

                            }
                            else
                            {
                                ViewBag.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod
                                ViewBag.viewType = viewType;
                                if (string.IsNullOrEmpty(model.FullName))
                                    model.FullName = UserSession.userDetails.FullName;
                                if (!model.CreatedDate.HasValue)
                                    model.CreatedDate = DateTime.Now;
                            }

                            if (UserSession.userDetails.IsGuestUser == true && viewType == "view" && (model.IsPublish == null || model.IsPublish == false))
                            {
                                TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                if (IsProfilePage == true)
                                    return RedirectToAction("ViewProfile", "Home", new { area = "", localAuthorityCareID = LocalAuthorityCareID });
                                else
                                    return RedirectToAction("TeamDashboard", "Home", new { area = "", localAuthorityCareID = LocalAuthorityCareID });
                            }
                            else if (UserSession.FromProfilePage == true && viewType == "view" && (model.IsPublish == null || model.IsPublish == false))
                            {
                                TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                if (IsProfilePage == true)
                                    return RedirectToAction("ViewProfile", "Home", new { area = "", localAuthorityCareID = LocalAuthorityCareID });
                                else
                                    return RedirectToAction("TeamDashboard", "Home", new { area = "", localAuthorityCareID = LocalAuthorityCareID });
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
        public ActionResult Add(LacNotesGet_Result model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lacNotesBll = scope.Resolve<ILacNotesBLL>();
                bool status = false;
                string message = "";
                var result = 0;
                try
                {
                    result = lacNotesBll.AddUpdate(model, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        //return RedirectToAction("ViewReport", new { LocalAuthorityCareID = model.LocalCareAuthorityID });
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
            //return RedirectToAction("Add", new { LocalAuthorityCareID = model.LocalCareAuthorityID });
        }

        [SessionAuthorize]
        public ActionResult ViewReport(Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lacNotesBll = scope.Resolve<ILacNotesBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = lacNotesBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID).FirstOrDefault();
                        if (model == null)
                        {
                            model = new LacNotesGet_Result();
                            model.LocalCareAuthorityID = LocalAuthorityCareID.Value;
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
                var lacNotesBll = scope.Resolve<ILacNotesBLL>();
                var result = lacNotesBll.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
                }
                return Content(result.ToString());
            }
        }

        [SessionAuthorize]
        public ActionResult Print(Guid? LocalAuthorityCareID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lacNotesBll = scope.Resolve<ILacNotesBLL>();
                var model = new LacNotesGet_Result();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        model = lacNotesBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID).FirstOrDefault();
                        if (model == null)
                        {
                            model = new LacNotesGet_Result();
                            model.LocalCareAuthorityID = LocalAuthorityCareID.Value;
                        }
                        ViewBag.viewType = viewType;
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
        public async Task<bool> SendReport(EmailSendModel model)
        {
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var activityLog = scope.Resolve<IActivityLogBLL>();
                    var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                    var lacNotesBll = scope.Resolve<ILacNotesBLL>();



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
                            var details = lacNotesBll.Get(UserSession.userDetails.ID, null, UserSession.Current.NewID).FirstOrDefault();
                            details = details == null ? new LacNotesGet_Result() { LocalCareAuthorityID = model.LocalAuthorityCareID, ReportDate = DateTime.Now } : details;
                            LocalAuthorityCareID = details.LocalCareAuthorityID;
                            body = body.Replace("{ReportDate}", details.ReportDate.ToString("d"));
                            body = body.Replace("{StaffInvolved}", details.StaffInvolved);
                            body = body.Replace("{CareProfessionalInvolved}", details.CareProfessionalInvolved);
                            body = body.Replace("{DetailsOfLacReview}", details.DetailsOfLacReview);
                            body = body.Replace("{ReportDueDate}", details.ReportDueDate.HasValue ? details.ReportDueDate.Value.ToString("d") : "");
                            string url = "";
                            if (details.ID == 0)
                            {
                                subject = "Lac Notes Template";
                                url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", LocalAuthorityCareID = model.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.LacNotes) });
                            }
                            else
                                url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "LACNotes", new { area = "TeamDashboard", LocalAuthorityCareID = UserSession.Current.NewID, viewType = "view" });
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
                            subject = subject.Replace("{Dates}", details.ReportDate.ToString("d"));
                            attachment = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.LacNotes), details.LocalCareAuthorityID, NewID: details.ID, UserID: UserSession.userDetails.ID);
                        }
                        var serverdetails = mailServerDetails.Get();
                        var result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "LAC Notes", attachment: attachment);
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
        public ActionResult DownloadFile(Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lacNotesBll = scope.Resolve<ILacNotesBLL>();
                var model = new LacNotesGet_Result();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        model = lacNotesBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID).FirstOrDefault();
                        if (model == null)
                        {
                            model = new LacNotesGet_Result();
                            model.LocalCareAuthorityID = LocalAuthorityCareID.Value;
                        }
                    }
                }
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/LacNotes/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "LAcNotes.pdf");
            }

        }

        public ActionResult PrintPDF(Guid? LocalAuthorityCareID, string viewType = null, bool IsProfilePage = false)
        {
            try
            {
                //if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                if (1 == 1)
                {
                    using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                    {
                        var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                        var lacNotesBll = scope.Resolve<ILacNotesBLL>();
                        var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                        var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                        logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                        Session["ClientLogo"] = logo;
                        if (LocalAuthorityCareID.HasValue)
                        {
                            var model = lacNotesBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID).FirstOrDefault();
                            if (model == null)
                            {
                                model = new LacNotesGet_Result();
                                model.ReportDate = DateTime.UtcNow;
                                model.LocalCareAuthorityID = LocalAuthorityCareID.Value;

                                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                                var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, ModuleID).FirstOrDefault();
                                if (userDetails != null)
                                {
                                    ViewBag.IsPublish = userDetails.IsPublish;
                                }
                                else
                                {
                                    ViewBag.IsPublish = false;
                                }
                                ViewBag.viewType = "";
                            }
                            else
                            {
                                ViewBag.viewType = viewType;
                                //ViewBag.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod
                            }
                            var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                            if (localAuthorityDetails != null)
                            {
                                UserSession.Current.Name = localAuthorityDetails.Name;
                                if (localAuthorityDetails.IsEndedPlacement)
                                    UserSession.Current.IsEndedPlacement = true;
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