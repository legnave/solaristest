
using Solaris.BLL.TeamDashboard;
using Solaris.DAL;
using Solaris.Modal.Models;
using Solaris.Web.Extension;
using Solaris.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Rotativa;
using System.Threading.Tasks;
using Solaris.BLL.Admin;
using Solaris.BLL;
using Solaris.Common;
using Solaris.BLL.Account;
using Autofac;

namespace Solaris.Web.Areas.TeamDashboard.Controllers
{
    public class PEPReportDetailsController : Controller
    {
        // GET: TeamDashboard/PEPReportDetails
        private int ModuleID = 14;
        [SessionAuthorize]
        public ActionResult List(Guid LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var pepReportDetailsBLL = scope.Resolve<IPEPReportDetailsBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    List<PEPReportDetailsGet_Result> model = new List<PEPReportDetailsGet_Result>();
                    ViewBag.LocalAuhorityCareID = LocalAuthorityCareID;
                    model = pepReportDetailsBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID);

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
        public ActionResult Add(Guid? ID, Guid? LocalAuthorityCareID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var pepReportDetailsBLL = scope.Resolve<IPEPReportDetailsBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                if ((ID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new Solaris.Modal.Models.PEPReportAddModel();
                        model.type = viewType;
                        if (ID.HasValue)
                        {
                            model.pepReportDetails = pepReportDetailsBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID).FirstOrDefault();
                            if (model.pepReportDetails == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                            if (string.IsNullOrEmpty(model.pepReportDetails.UserName))
                                model.pepReportDetails.UserName = UserSession.userDetails.FullName;
                            if (!model.pepReportDetails.CreatedDate.HasValue)
                                model.pepReportDetails.CreatedDate = DateTime.Now;
                        }
                        else
                        {
                            model.pepReportDetails = new PEPReportDetailsGet_Result();
                            model.pepReportDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                            model.pepReportDetails.UserName = UserSession.userDetails.FullName;
                            model.pepReportDetails.CreatedDate = DateTime.Now;
                        }

                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 14).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        if (UserSession.userDetails.IsGuestUser == true && viewType == "view" && (model.pepReportDetails.IsPublish == null || model.pepReportDetails.IsPublish == false))
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            return RedirectToAction("List", "PEPReportDetails", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
                        }
                        else if (UserSession.FromProfilePage == true && viewType == "view" && (model.pepReportDetails.IsPublish == null || model.pepReportDetails.IsPublish == false))
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            return RedirectToAction("List", "PEPReportDetails", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
                        }
                        else
                        {
                            return View(model);
                        }

                    }
                    //else
                    //{
                    //    return RedirectToAction("Index", "Home", new { area = "" });
                    //}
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
        public ActionResult Add(PEPReportAddModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var pepReportDetailsBLL = scope.Resolve<IPEPReportDetailsBLL>();
                bool status = false;
                string message = "";
                var result = 0;
                try
                {
                    model.pepReportDetails.LocalAuthorityCareID = model.LocalAuthorityCareID;
                    result = pepReportDetailsBLL.AddUpdate(model.pepReportDetails, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        if (TempData["ImageDetails"] != null)
                        {
                            var lstImageDetails = (List<PEPReportImagesGET_Result>)TempData["ImageDetails"];
                            if (lstImageDetails != null && lstImageDetails.Count() > 0)
                            {
                                foreach (var imageDetails in lstImageDetails)
                                {
                                    imageDetails.PepReportID = result;
                                    int result1 = pepReportDetailsBLL.ImageInsert(imageDetails);
                                }
                            }
                        }
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        status = true;
                        //return RedirectToAction("List", new { LocalAuthorityCareID = model.pepReportDetails.LocalAuthorityCareID });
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
                return Json(new { status = status, message = message, id = result }, JsonRequestBehavior.AllowGet);
                //return RedirectToAction("Add", new { LocalAuthorityCareID = model.pepReportDetails.LocalAuthorityCareID });
            }
        }

        [SessionAuthorize]
        public ActionResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var pepReportDetailsBLL = scope.Resolve<IPEPReportDetailsBLL>();
                var result = pepReportDetailsBLL.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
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
                var pepReportDetailsBLL = scope.Resolve<IPEPReportDetailsBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                if ((ID.HasValue && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new Solaris.Modal.Models.PEPReportAddModel();
                        model.type = viewType;
                        if (ID.HasValue)
                        {
                            model.pepReportDetails = pepReportDetailsBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID).FirstOrDefault();
                            if (model.pepReportDetails == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        else
                        {
                            model.pepReportDetails = new PEPReportDetailsGet_Result();
                            model.pepReportDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                            var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 14).FirstOrDefault();
                            if (userDetails != null)
                            {
                                model.IsPublish = userDetails.IsPublish;
                            }
                            return View(model);
                        //var report = new ActionAsPdf("Print", model);
                        //return report;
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
                    var pepReportDetailsBLL = scope.Resolve<IPEPReportDetailsBLL>();


                    Guid? LocalAuthorityCareID = null;
                    var emailtemple = emailTemplateBLL.Get(null, 9).FirstOrDefault();
                    bool result = false;
                    if (emailtemple.Active == true)
                    {
                        if (model != null && model.LocalAuthorityCareID != Guid.Empty)
                        {
                            ModelList = new List<EmailSendModel>();
                            ModelList.Add(model);
                        }
                        //if (ModelList == null || !ModelList.Any())
                        //{
                        //    ModelList = new List<EmailSendModel>();
                        //    ModelList.Add(new EmailSendModel());
                        //}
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
                                var details = pepReportDetailsBLL.Get(UserSession.userDetails.ID, data.ID, null).FirstOrDefault();
                                details = details == null ? new PEPReportDetailsGet_Result() { LocalAuthorityCareID = data.LocalAuthorityCareID } : details;
                                LocalAuthorityCareID = details.LocalAuthorityCareID;
                                body = body.Replace("{NameOfDocument}", details.NameOfDocument);
                                body = body.Replace("{DateOfCreation}", details.DateOfCreation.HasValue ? details.DateOfCreation.Value.ToString("d") : "");
                                body = body.Replace("{DateOfPlan}", details.DateOfPlan.HasValue ? details.DateOfPlan.Value.ToString("d") : "");
                                body = body.Replace("{CreatedBy}", details.CreatedBy);
                                body = body.Replace("{ReportDetails}", details.OtherDetails);
                                string url = "";
                                if (details.NewID == Guid.Empty)
                                {
                                    subject = "PEP Report Template";
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", @ID = details.NewID, LocalAuthorityCareID = details.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.PEPReport) });
                                }
                                else
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "PEPReportDetails", new { area = "TeamDashboard", ID = details.NewID, LocalAuthorityCareID = details.LocalAuthorityCareID });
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
                                    MultipleContent += "<b style='color:red'>Date : </b> " + (details.DateOfCreation.HasValue ? details.DateOfCreation.Value.ToString("d") : "-") + "<br />";
                                    MultipleContent += url + "<br /><br />";
                                }
                                body = body.Replace("{ChildName}", localAuthority.Name);
                                body = body.Replace("{CompanyName}", UserSession.ClientName);
                                subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                                MultipleDate += (details.DateOfCreation.HasValue ? details.DateOfCreation.Value.ToString("d") : "") + ",";
                                //var model1 = new Solaris.Modal.Models.PEPReportAddModel();
                                //if (model.ID > 0)
                                //{
                                //    model1.pepReportDetails = pepReportDetailsBLL.Get(model.ID, null).FirstOrDefault();
                                //}
                                //model1.LocalAuthorityCareID = model1.pepReportDetails.LocalAuthorityCareID;

                                //var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/PEPReportDetails/print.cshtml", model1);
                                //attachment = CommonExtensions.ConvertToPdf(html);
                                attachment.Add(new MultipleAttachment()
                                {
                                    AttachmentFile = await Models.PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.PEPReport), details.LocalAuthorityCareID, details.NewID, UserID: UserSession.userDetails.ID),
                                    FileName = (details.DateOfCreation.HasValue ? details.DateOfCreation.Value.ToString("d") : DateTime.Now.ToString("d")) + ".pdf"
                                });
                            }
                        }
                        if (body.Contains("{Dates}"))
                        {
                            body = body.Replace("{Dates}", MultipleContent);
                        }
                        subject = subject.Replace("{Dates}", MultipleDate);
                        var serverdetails = mailServerDetails.Get();
                        result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "PEP Reports", _attachments: attachment);
                        activityLog.Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: LocalAuthorityCareID);
                    }
                    return result;
                }
            }
            catch (Exception ex)
            { }
            return false;

        }

        [SessionAuthorize]
        public ActionResult DownloadFile(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var pepReportDetailsBLL = scope.Resolve<IPEPReportDetailsBLL>();
                var model = new Solaris.Modal.Models.PEPReportAddModel();
                if (ID.HasValue)
                {
                    model.pepReportDetails = pepReportDetailsBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID).FirstOrDefault();
                    if (model.pepReportDetails == null)
                    {
                        return RedirectToAction("Index", "Home", new { area = "" });
                    }
                }
                else
                {
                    model.pepReportDetails = new PEPReportDetailsGet_Result();
                    model.pepReportDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                }
                model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/PEPReportDetails/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "PEPReport.pdf");
            }
        }

        public ActionResult PrintPDF(Guid? ID, Guid? LocalAuthorityCareID, string viewType)
        {
            //if ((ID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
            if (1 == 1)
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var pepReportDetailsBLL = scope.Resolve<IPEPReportDetailsBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new Solaris.Modal.Models.PEPReportAddModel();
                        model.type = viewType;
                        var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        if (localAuthorityDetails != null && localAuthorityDetails.IsEndedPlacement)
                            UserSession.Current.IsEndedPlacement = true;
                        if (ID.HasValue)
                        {
                            model.pepReportDetails = pepReportDetailsBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID).FirstOrDefault();
                            if (model.pepReportDetails == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        else
                        {
                            model.pepReportDetails = new PEPReportDetailsGet_Result();
                            model.pepReportDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                            model.type = "";
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;

                        var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 14).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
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