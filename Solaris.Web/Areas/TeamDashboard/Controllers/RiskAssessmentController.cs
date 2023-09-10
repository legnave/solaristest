using Solaris.BLL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.DAL;
using Solaris.Web.Extension;
using Solaris.Web.Helpers;
using Solaris.Web.Models;
using System.Threading.Tasks;
using Solaris.BLL.Admin;
using Solaris.Common;
using Solaris.BLL.Account;
using Autofac;
using Solaris.BLL.TeamDashboard;

namespace Solaris.Web.Areas.TeamDashboard.Controllers
{
    public class RiskAssessmentController : Controller
    {
        private int ModuleID = 8;
        // GET: TeamDashboard/RiskAssessment
        [SessionAuthorize]
        public ActionResult List(Guid LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var riskAssessment = scope.Resolve<IRiskAssessmentBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))
                {
                    List<RiskAssessmentDetailsGet_Result> model = new List<RiskAssessmentDetailsGet_Result>();
                    ViewBag.LocalAuhorityCareID = LocalAuthorityCareID;
                    model = riskAssessment.GetDetails(UserSession.userDetails.ID, null, LocalAuthorityCareID);
                    return View(model);
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                    return RedirectToAction("Index", "Home", new { area = "" });
                }
            }
               

        }
        //[SessionAuthorize]
        //public ActionResult Add(int? ID, Guid? LocalAuthorityCareID, string viewType = null)
        //{
        //    ViewBag.viewType = viewType;
        //    try
        //    {
        //        if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
        //        {
        //            if (LocalAuthorityCareID.HasValue)
        //            {
        //                var model = new RiskAssessmentGet_Result();
        //                if (ID.HasValue)
        //                {
        //                    model = new BLL.riskAssessment.Get(UserSession.userDetails.ID, ID.Value, LocalAuthorityCareID).FirstOrDefault();
        //                    ViewBag.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod
        //                    if (string.IsNullOrEmpty(model.FullName))
        //                        model.FullName = UserSession.userDetails.FullName; 
        //                }
        //                else
        //                {
        //                    model.CreatedDate = DateTime.UtcNow;
        //                    model.FullName = UserSession.userDetails.FullName;
        //                    model.LocalCareAuthorityID = LocalAuthorityCareID.Value;
        //                }
        //                var userDetails = new Solaris.BLL.Account.UserDetailsBLL().UsersPermissionGet(UserSession.userDetails.ID, ModuleID, LocalAuthorityCareID).FirstOrDefault(); //ChiragRathod
        //                if (userDetails != null)
        //                {
        //                    ViewBag.IsPublish = userDetails.IsPublish;
        //                }
        //                else
        //                {
        //                    ViewBag.IsPublish = false;
        //                }
        //                if (UserSession.userDetails.IsGuestUser == true && viewType == "view" && (model.IsPublish == null || model.IsPublish == false))
        //                {
        //                    TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
        //                    return RedirectToAction("List", "RiskAssessment", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
        //                }
        //                else if (UserSession.FromProfilePage == true && viewType == "view" && (model.IsPublish == null || model.IsPublish == false))
        //                {
        //                    TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
        //                    return RedirectToAction("List", "RiskAssessment", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
        //                }
        //                else
        //                {
        //                    return View(model);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }

        //    return RedirectToAction("Index", "Home", new { area = "" });
        //}


        [SessionAuthorize]
        public ActionResult Add(Guid? ID, Guid? LocalAuthorityCareID, string viewType = null)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var riskAssessment = scope.Resolve<IRiskAssessmentBLL>();

                ViewBag.viewType = viewType;
                try
                {
                    if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                    {
                        if (LocalAuthorityCareID.HasValue)
                        {
                            var model = new RiskAssessmentViewModel();
                            model.type = viewType;
                            model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();

                            if (ID.HasValue)
                            {
                                model.RiskAssessmentDetails = riskAssessment.GetDetails(UserSession.userDetails.ID, ID.Value, LocalAuthorityCareID).FirstOrDefault();
                                ViewBag.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod
                            }
                            else
                            {
                                model.RiskAssessmentDetails = new RiskAssessmentDetailsGet_Result();
                                model.RiskAssessmentDetails.CreatedDate = DateTime.UtcNow;
                                model.RiskAssessmentDetails.UserFullName = UserSession.userDetails.FullName;
                                model.RiskAssessmentDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;

                                model.LocalAthorityCareID = LocalAuthorityCareID.Value;
                                model.RiskAssessmentDetails.CreatedUserID = UserSession.userDetails.ID;
                            }
                            model.lstRiskAccomodation = riskAssessment.GetAccomodationDetails(null, ID, LocalAuthorityCareID);
                            model.lstRiskToSelf = model.lstRiskAccomodation.Where(c => c.Type == 1 && ((viewType == "view" && c.IsSelected == true) || viewType != "view")).ToList();
                            if (viewType != "view" && model.lstRiskToSelf != null && !model.lstRiskToSelf.Any(c => c.RiskAccomodationID == 0 || c.RiskAccomodationID == null))
                            {
                                model.lstRiskToSelf.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 1, RiskAccomodationID = 0 });
                                model.lstRiskToSelf.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 1, RiskAccomodationID = 0 });
                            }
                            model.lstRiskToOthers = model.lstRiskAccomodation.Where(c => c.Type == 2 && ((viewType == "view" && c.IsSelected == true) || viewType != "view")).ToList();
                            if (viewType != "view" && model.lstRiskToOthers != null && !model.lstRiskToOthers.Any(c => c.RiskAccomodationID == 0 || c.RiskAccomodationID == null))
                            {
                                model.lstRiskToOthers.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 2, RiskAccomodationID = 0 });
                                model.lstRiskToOthers.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 2, RiskAccomodationID = 0 });
                            }

                            model.lstRiskFormOthers = model.lstRiskAccomodation.Where(c => c.Type == 3 && ((viewType == "view" && c.IsSelected == true) || viewType != "view")).ToList();
                            if (viewType != "view" && model.lstRiskFormOthers != null && !model.lstRiskFormOthers.Any(c => c.RiskAccomodationID == 0 || c.RiskAccomodationID == null))
                            {
                                model.lstRiskFormOthers.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 3, RiskAccomodationID = 0 });
                                model.lstRiskFormOthers.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 3, RiskAccomodationID = 0 });
                            }

                            model.lstRiskFormOthers1 = model.lstRiskAccomodation.Where(c => c.Type == 4 && ((viewType == "view" && c.IsSelected == true) || viewType != "view")).ToList();
                            if (viewType != "view" && model.lstRiskFormOthers1 != null && !model.lstRiskFormOthers1.Any(c => c.RiskAccomodationID == 0 || c.RiskAccomodationID == null))
                            {
                                model.lstRiskFormOthers1.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 4, RiskAccomodationID = 0 });
                                model.lstRiskFormOthers1.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 4, RiskAccomodationID = 0 });
                            }

                                var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, ModuleID, LocalAuthorityCareID).FirstOrDefault(); //ChiragRathod
                                if (userDetails != null)
                                {
                                    ViewBag.IsPublish = userDetails.IsPublish;
                                }
                                else
                                {
                                    ViewBag.IsPublish = false;
                                }
                                if (UserSession.userDetails.IsGuestUser == true && viewType == "view" && (model.RiskAssessmentDetails.IsPublish == false))
                                {
                                    TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                    return RedirectToAction("List", "RiskAssessment", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
                                }
                                else if (UserSession.FromProfilePage == true && viewType == "view" && (model.RiskAssessmentDetails.IsPublish == false))
                                {
                                    TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                                    return RedirectToAction("List", "RiskAssessment", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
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
        public ActionResult Add(RiskAssessmentViewModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var riskAssessment = scope.Resolve<IRiskAssessmentBLL>();
                string message = "";
                bool status = false;
                int result = 0;
                try
                {
                    result = riskAssessment.DetailsAddUpdate(model, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        status = true;
                        //return RedirectToAction("List", new { LocalAuthorityCareID = model.LocalCareAuthorityID });

                    }
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                    status = false;
                }
                return Json(new { status = status, message = message, id = result }, JsonRequestBehavior.AllowGet);
                //return RedirectToAction("List", new { LocalAuthorityCareID = model.LocalCareAuthorityID });
            }

        }

        //[HttpPost]
        ////[SessionAuthorize]
        //public ActionResult Add(RiskAssessmentGet_Result model)
        //{
        //    string message = "";
        //    bool status = false;
        //    int result = 0;
        //    try
        //    {
        //        result = new riskAssessment.AddUpdate(model, UserSession.userDetails.ID);
        //        if (result > 0)
        //        {
        //            TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
        //            status = true;
        //            //return RedirectToAction("List", new { LocalAuthorityCareID = model.LocalCareAuthorityID });

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        message = ex.Message;
        //        status = false;
        //    }
        //    return Json(new { status = status, message = message, id = result }, JsonRequestBehavior.AllowGet);
        //    //return RedirectToAction("List", new { LocalAuthorityCareID = model.LocalCareAuthorityID });
        //}

        [SessionAuthorize]
        public ActionResult ViewReport(Guid? LocalAuthorityCareID, int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var riskAssessment = scope.Resolve<IRiskAssessmentBLL>();

                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))  //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new RiskAssessmentGet_Result();
                        model = riskAssessment.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                        //model = model == null ? new RiskAssessmentGet_Result() : model;
                        return View(model);
                    }
                }
                else
                {
                    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                }
                return RedirectToAction("Index", "Home", new { area = "" }); ;
            }
        }

        [SessionAuthorize]
        public ActionResult Delete(Guid ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var riskAssessment = scope.Resolve<IRiskAssessmentBLL>();
                var result = riskAssessment.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
                }
                return Content(result.ToString());
            }
               
        }

        [SessionAuthorize]
        public ActionResult Print(int ID, Guid? LocalAuthorityCareID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var riskAssessment = scope.Resolve<IRiskAssessmentBLL>();
                var model = new RiskAssessmentGet_Result();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))  //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        model = riskAssessment.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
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
                    var activityLog = scope.Resolve<IActivityLogBLL>();
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                    var riskAssessment = scope.Resolve<IRiskAssessmentBLL>();

                    var result = false; Guid? LocalAuthorityCareID = null;
                    var emailtemple = emailTemplateBLL.Get(null, 11).FirstOrDefault();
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
                                var details = riskAssessment.GetDetails(UserSession.userDetails.ID, data.NewID, null).FirstOrDefault();
                                details = details == null ? new RiskAssessmentDetailsGet_Result() { LocalAuthorityCareID = data.LocalAuthorityCareID, CreatedDate = DateTime.Now } : details;

                                LocalAuthorityCareID = details.LocalAuthorityCareID;
                                body = body.Replace("{CreatedDate}", details.CreatedDate.ToString("d"));
                                body = body.Replace("{CreatedBy}", details.UserFullName);
                                string url = "";
                                if (details.ID == Guid.Empty)
                                {
                                    subject = "Risk Assessment Template";
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", @NewID = details.ID, LocalAuthorityCareID = details.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.RiskAssessment) });
                                }
                                else
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Add", "RiskAssessment", new { area = "TeamDashboard", LocalAuthorityCareID = details.LocalAuthorityCareID, ID = details.ID, viewType = "view" });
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
                                    MultipleContent += "<b style='color:red'>Date : </b> " + details.CreatedDate.ToString("d") + "<br />";
                                    MultipleContent += url + "<br /><br />";
                                }
                                body = body.Replace("{ChildName}", localAuthority.Name);
                                body = body.Replace("{CompanyName}", UserSession.ClientName);
                                subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                                MultipleDate += details.CreatedDate.ToString("d") + ",";
                                //var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/RiskAssessment/print.cshtml", details);
                                //attachment = CommonExtensions.ConvertToPdf(html);
                                attachment.Add(new MultipleAttachment()
                                {
                                    AttachmentFile = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.RiskAssessment), details.LocalAuthorityCareID, ID: details.ID, UserID: UserSession.userDetails.ID),
                                    FileName = details.CreatedDate.ToString("d") + ".pdf"
                                });
                            }
                        }
                        if (body.Contains("{Dates}"))
                        {
                            body = body.Replace("{Dates}", MultipleContent);
                        }
                        subject = subject.Replace("{Dates}", MultipleDate);
                        var serverdetails = mailServerDetails.Get();
                        result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Risk Assessment", _attachments: attachment);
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
        public ActionResult DownloadFile(int ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var riskAssessment = scope.Resolve<IRiskAssessmentBLL>();

                var model = new RiskAssessmentGet_Result();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))  //ChiragRathod
                {
                    model = riskAssessment.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                }
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/RiskAssessment/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "RiskAssessmentReport.pdf");
            }
             
        }

        public ActionResult PrintPDF(Guid? ID, Guid? LocalAuthorityCareID, string viewType = null)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                var riskAssessment = scope.Resolve<IRiskAssessmentBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                try
                {
                    //if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new RiskAssessmentViewModel();
                        model.type = viewType;
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();

                        if (ID.HasValue)
                        {
                            model.RiskAssessmentDetails = riskAssessment.GetDetails(UserSession.userDetails.ID, ID.Value, LocalAuthorityCareID).FirstOrDefault();
                            //ViewBag.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod
                            ViewBag.viewType = viewType;
                        }
                        else
                        {
                            model.RiskAssessmentDetails = new RiskAssessmentDetailsGet_Result();
                            model.RiskAssessmentDetails.CreatedDate = DateTime.UtcNow;
                            model.RiskAssessmentDetails.UserFullName = UserSession.userDetails.FullName;
                            model.RiskAssessmentDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;

                            model.LocalAthorityCareID = LocalAuthorityCareID.Value;
                            model.RiskAssessmentDetails.CreatedUserID = UserSession.userDetails.ID;
                        }
                        model.lstRiskAccomodation = riskAssessment.GetAccomodationDetails(null, ID, LocalAuthorityCareID);
                        model.lstRiskToSelf = model.lstRiskAccomodation.Where(c => c.Type == 1 && ((viewType == "view" && c.IsSelected == true) || viewType != "view")).ToList();
                        if (viewType != "view" && model.lstRiskToSelf != null && !model.lstRiskToSelf.Any(c => c.RiskAccomodationID == 0 || c.RiskAccomodationID == null))
                        {
                            model.lstRiskToSelf.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 1, RiskAccomodationID = 0 });
                            model.lstRiskToSelf.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 1, RiskAccomodationID = 0 });
                        }
                        model.lstRiskToOthers = model.lstRiskAccomodation.Where(c => c.Type == 2 && ((viewType == "view" && c.IsSelected == true) || viewType != "view")).ToList();
                        if (viewType != "view" && model.lstRiskToOthers != null && !model.lstRiskToOthers.Any(c => c.RiskAccomodationID == 0 || c.RiskAccomodationID == null))
                        {
                            model.lstRiskToOthers.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 2, RiskAccomodationID = 0 });
                            model.lstRiskToOthers.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 2, RiskAccomodationID = 0 });
                        }

                        model.lstRiskFormOthers = model.lstRiskAccomodation.Where(c => c.Type == 3 && ((viewType == "view" && c.IsSelected == true) || viewType != "view")).ToList();
                        if (viewType != "view" && model.lstRiskFormOthers != null && !model.lstRiskFormOthers.Any(c => c.RiskAccomodationID == 0 || c.RiskAccomodationID == null))
                        {
                            model.lstRiskFormOthers.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 3, RiskAccomodationID = 0 });
                            model.lstRiskFormOthers.Add(new RiskAssessmentDetailsInRiskInOutAccomondationGet_Result() { RiskAssessmentID = ID, Type = 3, RiskAccomodationID = 0 });
                        }

                            var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, ModuleID, LocalAuthorityCareID).FirstOrDefault(); //ChiragRathod
                            if (userDetails != null)
                            {
                                ViewBag.IsPublish = userDetails.IsPublish;
                            }
                            else
                            {
                                ViewBag.IsPublish = false;
                            }

                            return View("Add", model);
                        

                    }
                    //if (1 == 1)
                    //{
                    //    var logo = new BLL.Account.SettingDetailsBLL().Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    //    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    //    Session["ClientLogo"] = logo;
                    //    if (LocalAuthorityCareID.HasValue)
                    //    {
                    //        var model = new RiskAssessmentGet_Result();
                    //        if (ID.HasValue)
                    //        {
                    //            model = new BLL.riskAssessment.Get(UserSession.userDetails.ID, ID.Value, LocalAuthorityCareID).FirstOrDefault();
                    //            ViewBag.viewType = viewType;
                    //            //ViewBag.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod
                    //        }
                    //        else
                    //        {
                    //            model.CreatedDate = DateTime.UtcNow;
                    //            model.LocalCareAuthorityID = LocalAuthorityCareID.Value;
                    //            ViewBag.viewType = "";
                    //        }
                    //        var userDetails = new Solaris.BLL.Account.UserDetailsBLL().UsersPermissionGet(UserSession.userDetails.ID, ModuleID, LocalAuthorityCareID).FirstOrDefault(); //ChiragRathod
                    //        if (userDetails != null)
                    //        {
                    //            ViewBag.IsPublish = userDetails.IsPublish;
                    //        }
                    //        else
                    //        {
                    //            ViewBag.IsPublish = false;
                    //        }
                    //        var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                    //        if (localAuthorityDetails != null && localAuthorityDetails.IsEndedPlacement)
                    //            UserSession.Current.IsEndedPlacement = true;
                    //        return View("Add", model);
                    //    }
                    //}
                    //else
                    //{
                    //    TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                    //}
                }
                catch (Exception ex)
                {

                }
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }
    }
}