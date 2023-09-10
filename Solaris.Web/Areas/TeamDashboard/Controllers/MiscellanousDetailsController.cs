using Solaris.DAL;
using Solaris.BLL.TeamDashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.BLL.TeamDashboard;
using Solaris.Web.Extension;
using Solaris.Modal.Models;
using Solaris.Web.Helpers;
using Solaris.Web.Models;
using System.Threading.Tasks;
using Solaris.BLL;
using Solaris.BLL.Admin;
using Solaris.Common;
using Autofac;
using Solaris.BLL.Account;

namespace Solaris.Web.Areas.TeamDashboard.Controllers
{
    public class MiscellanousDetailsController : Controller
    {
        private int ModuleID = 13;
        // GET: TeamDashboard/MiscellanousDetails
        [SessionAuthorize]
        public ActionResult List(Guid LocalAuthorityCareID)
        {
            using(var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var miscellanousDetailsBLL = scope.Resolve<IMiscellanousDetailsBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    List<MiscellanousDetailsGet_Result> model = new List<MiscellanousDetailsGet_Result>();
                    model = miscellanousDetailsBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID);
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
                var miscellanousDetailsBLL = scope.Resolve<IMiscellanousDetailsBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                if ((ID.HasValue && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new Solaris.Modal.Models.MisceliniourReportAddModel();

                        if (ID.HasValue)
                        {
                            model = miscellanousDetailsBLL.GetByID(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID);
                            if (model.MiscellanousDetail == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                            if (string.IsNullOrEmpty(model.MiscellanousDetail.FullName))
                                model.MiscellanousDetail.FullName = UserSession.userDetails.FullName;
                            if (!model.MiscellanousDetail.CreatedDate.HasValue)
                                model.MiscellanousDetail.CreatedDate = DateTime.Now;
                        }
                        else
                        {
                            model.MiscellanousDetail.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                            model.MiscellanousDetail.FullName = UserSession.userDetails.FullName;
                            model.MiscellanousDetail.CreatedDate = DateTime.Now;
                        }

                        model.type = viewType;
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 13).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        if (UserSession.userDetails.IsGuestUser == true && viewType == "view")
                        {
                            if (model.MiscellanousDetail.IsPublish == null || model.MiscellanousDetail.IsPublish == false)
                            {
                                TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                return RedirectToAction("List", "MiscellanousDetails", new { LocalAuthorityCareID = LocalAuthorityCareID });
                            }
                        }
                        else if (UserSession.FromProfilePage == true && viewType == "view")
                        {
                            if (model.MiscellanousDetail.IsPublish == null || model.MiscellanousDetail.IsPublish == false)
                            {
                                TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                return RedirectToAction("List", "MiscellanousDetails", new { LocalAuthorityCareID = LocalAuthorityCareID });
                            }
                        }
                        return View(model);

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
            }
            return RedirectToAction("Index", "Home", new { area = "" });
        }




        [HttpPost]
        //[SessionAuthorize]
        public ActionResult Add(MisceliniourReportAddModel model)
        {
            bool status = false;
            string message = "";
            var result = 0;
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var miscellanousDetailsBLL = scope.Resolve<IMiscellanousDetailsBLL>();
                    model.MiscellanousDetail.LocalAuthorityCareID = model.LocalAuthorityCareID;
                    result = miscellanousDetailsBLL.AddUpdateNew(model, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        //return RedirectToAction("List", new { LocalAuthorityCareID = model.MiscellanousDetail.LocalAuthorityCareID });
                        status = true;
                    }
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                status = false;

            }
            return Json(new { status = status, message = message,id=result }, JsonRequestBehavior.AllowGet);
            //return RedirectToAction("Add", new { LocalAuthorityCareID = model.MiscellanousDetail.LocalAuthorityCareID });
        }

        [SessionAuthorize]
        public ActionResult Delete(int ID)
        {
            var result = new Solaris.BLL.TeamDashboard.MiscellanousDetailsBLL().Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
            if (result > 0)
            {
                TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
            }
            return Content(result.ToString());
        }

        [SessionAuthorize]
        public ActionResult print(Guid? ID, Guid? LocalAuthorityCareID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var miscellanousDetailsBLL = scope.Resolve<IMiscellanousDetailsBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString())) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new Solaris.Modal.Models.MisceliniourReportAddModel();
                        model.type = viewType;
                        if (ID.HasValue)
                        {
                            model = miscellanousDetailsBLL.GetByID(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID);
                            if (model.MiscellanousDetail == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        return View(model);
                    }
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                }
            }
            return RedirectToAction("Index", "Home", new { area = "" });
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
                    var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                    var miscellanousDetailsBLL = scope.Resolve<IMiscellanousDetailsBLL>();

                    Guid? LocalAuthorityCareID = null;
                    var emailtemple = emailTemplateBLL.Get(null, 8).FirstOrDefault();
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
                                var details = miscellanousDetailsBLL.GetByID(UserSession.userDetails.ID, data.ID, null);
                                details.MiscellanousDetail = details.MiscellanousDetail == null ? new MiscellanousDetailsGet_Result() { LocalAuthorityCareID = data.LocalAuthorityCareID } : details.MiscellanousDetail;

                                LocalAuthorityCareID = details.MiscellanousDetail.LocalAuthorityCareID;
                                body = body.Replace("{NameOfDocument}", details.MiscellanousDetail.NameOfDocument);
                                body = body.Replace("{ReportDate}", details.MiscellanousDetail.DateOfCreation.HasValue ? details.MiscellanousDetail.DateOfCreation.Value.ToString("d") : "");
                                body = body.Replace("{CreatedBy}", details.MiscellanousDetail.CreatedBy);
                                body = body.Replace("{ReportContent}", details.MiscellanousDetail.Description);

                                string url = "";
                                if (details.MiscellanousDetail.ID == 0 && (details.MiscellanousDetail.NewID == null || details.MiscellanousDetail.NewID == Guid.Empty))
                                {
                                    subject = "Miscellanous Report Template";
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", @ID = details.MiscellanousDetail.NewID, LocalAuthorityCareID = details.MiscellanousDetail.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.MiscelliniousReports) });
                                }
                                else
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "MiscellanousDetails", new { area = "TeamDashboard", ID = details.MiscellanousDetail.NewID, LocalAuthorityCareID = details.MiscellanousDetail.LocalAuthorityCareID });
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
                                    MultipleContent += "<b style='color:red'>Date : </b> " + (details.MiscellanousDetail.DateOfCreation.HasValue ? details.MiscellanousDetail.DateOfCreation.Value.ToString("d") : "-") + "<br />";
                                    MultipleContent += url + "<br /><br />";
                                }
                                body = body.Replace("{ChildName}", localAuthority.Name);
                                body = body.Replace("{CompanyName}", UserSession.ClientName);
                                subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                                MultipleDate += (details.MiscellanousDetail.DateOfCreation.HasValue ? details.MiscellanousDetail.DateOfCreation.Value.ToString("d") : "") + ",";

                                //var model1 = new Solaris.Modal.Models.MisceliniourReportAddModel();
                                //if (model.ID > 0)
                                //{
                                //    model1 = miscellanousDetailsBLL.GetByID(model.ID, null);
                                //}
                                //model1.LocalAuthorityCareID = model1.MiscellanousDetail.LocalAuthorityCareID;

                                //var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/MiscellanousDetails/print.cshtml", model1);
                                //attachment = CommonExtensions.ConvertToPdf(html);
                                attachment.Add(new MultipleAttachment()
                                {
                                    AttachmentFile = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.MiscelliniousReports), details.MiscellanousDetail.LocalAuthorityCareID, details.MiscellanousDetail.NewID, UserID: UserSession.userDetails.ID),
                                    FileName = (details.MiscellanousDetail.DateOfCreation.HasValue ? details.MiscellanousDetail.DateOfCreation.Value.ToString("d") : "") + ".pdf"
                                });
                            }
                        }
                        if (body.Contains("{Dates}"))
                        {
                            body = body.Replace("{Dates}", MultipleContent);
                        }
                        subject = subject.Replace("{Dates}", MultipleDate);
                        var serverdetails = mailServerDetails.Get();
                        var result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Miscellaneous Reports", _attachments: attachment);
                        new ActivityLogBLL().Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject);
                        return result;
                    }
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
                var miscellanousDetailsBLL = scope.Resolve<IMiscellanousDetailsBLL>();
                var model = new Solaris.Modal.Models.MisceliniourReportAddModel();
                model = miscellanousDetailsBLL.GetByID(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID);
                model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/MiscellanousDetails/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "MiscelliniousReport.pdf");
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
                    var miscellanousDetailsBLL = scope.Resolve<IMiscellanousDetailsBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new Solaris.Modal.Models.MisceliniourReportAddModel();

                        if (ID.HasValue)
                        {
                            model = miscellanousDetailsBLL.GetByID(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID);
                            if (model.MiscellanousDetail == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                            model.type = viewType;
                        }
                        else
                        {
                            model.MiscellanousDetail.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                            model.type = "";
                        }


                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;

                        var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 13).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }

                        var localAuthority = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                        if (localAuthority != null)
                        {
                            UserSession.Current.Name = localAuthority.Name;
                            UserSession.Current.IsEndedPlacement = localAuthority.IsEndedPlacement;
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
