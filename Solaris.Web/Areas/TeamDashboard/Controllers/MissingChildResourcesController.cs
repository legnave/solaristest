using Solaris.BLL.TeamDashboard;
using Solaris.Web.Extension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.Modal.Models;
using Solaris.Web.Helpers;
using Solaris.BLL;
using System.Threading.Tasks;
using Solaris.Web.Models;
using Solaris.DAL;
using Solaris.BLL.Admin;
using Solaris.Common;
using Solaris.BLL.Account;
using Autofac;

namespace Solaris.Web.Areas.TeamDashboard.Controllers
{
    public class MissingChildResourcesController : Controller
    {
        // GET: TeamDashboard/MissingChildResources
        private int ModuleID = 11;
        [SessionAuthorize]
        public ActionResult Add(Guid? LocalAuthorityCareID, string viewType)
        {
            using(var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var missingChildResourcesBLL = scope.Resolve<IMissingChildResourcesBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                if ((viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new MissingChildAddModel();

                        model = missingChildResourcesBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, null);
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        if (model.lstMissingChildResourcesDetails != null)
                        {
                            model.MissingChildResourcesDetails = model.lstMissingChildResourcesDetails.FirstOrDefault();
                            if (model.MissingChildResourcesDetails == null)
                            {
                                model.MissingChildResourcesDetails = new DAL.MissingChildResourcesGet_Result();
                            }
                            if (string.IsNullOrEmpty(model.MissingChildResourcesDetails.FullName))
                                model.MissingChildResourcesDetails.FullName = UserSession.userDetails.FullName;
                            if (!model.MissingChildResourcesDetails.CreatedDate.HasValue)
                                model.MissingChildResourcesDetails.CreatedDate = DateTime.Now;
                        }
                        else
                        {
                            model.lstLocationDetails.Add(new DAL.MissingChildResourcesLocationsGet_Result { Name = "" });
                            //model.lstImageDetails.Add(new DAL.MissingChildResourcesImageDetailsGet_Result { FileName = "" });
                            model.lstImageDetails = new List<DAL.MissingChildResourcesImageDetailsGet_Result>();
                            model.MissingChildResourcesDetails = new DAL.MissingChildResourcesGet_Result();
                            model.MissingChildResourcesDetails.FullName = UserSession.userDetails.FullName;
                            model.MissingChildResourcesDetails.CreatedDate = DateTime.Now;
                        }
                        if (model.lstLocalAreaDetails == null || !model.lstLocalAreaDetails.Any())
                        {
                            model.lstLocalAreaDetails.Add(new DAL.MissingChildResourcesLocalAreaGET_Result());
                        }
                        if (model.lstFriendsContacts == null || !model.lstFriendsContacts.Any())
                        {
                            model.lstFriendsContacts.Add(new DAL.MissingChildResourcesFriendsContactsGET_Result());
                        }
                        if (model.lstFamilyContacts == null || !model.lstFamilyContacts.Any())
                        {
                            model.lstFamilyContacts.Add(new DAL.MissingChildResourcesFamilyContactsGET_Result());
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        model.Type = viewType;
                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 11).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        return View(model);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home", new { area = "" });
                    }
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
        public ActionResult Add(MissingChildAddModel model)
        {
            bool status = false;
            string message = "";
            var result = 0;
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var missingChildResourcesBLL = scope.Resolve<IMissingChildResourcesBLL>();
                    model.MissingChildResourcesDetails.LocalAuthorityCareID = model.LocalAuthorityCareID;
                    result = missingChildResourcesBLL.AddUpdate(model, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        //return RedirectToAction("Add", new { LocalAuthorityCareID = model.LocalAuthorityCareID });
                        status = true;
                    }
                }
            }
            catch (Exception ex)
            {
                status = false;
                message = ex.Message;
            }
            return Json(new { status = status, message = message, id = result });
            //return RedirectToAction("Add", new { LocalAuthorityCareID = model.LocalAuthorityCareID });
        }

        [SessionAuthorize]
        public ActionResult List(Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var missingChildResourcesBLL = scope.Resolve<IMissingChildResourcesBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        MissingChildAddModel model = missingChildResourcesBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID);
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

        [SessionAuthorize]
        public ActionResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var missingChildResourcesBLL = scope.Resolve<IMissingChildResourcesBLL>();
                var result = missingChildResourcesBLL.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
                }
                return Content(result.ToString());
            }
        }

        [SessionAuthorize]
        public ActionResult Print(Guid? ID, Guid? LocalAuthorityCareID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var missingChildResourcesBLL = scope.Resolve<IMissingChildResourcesBLL>();
                var model = new MissingChildAddModel();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        if (ID.HasValue)
                        {
                            model = missingChildResourcesBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID);
                            model.MissingChildResourcesDetails = model.lstMissingChildResourcesDetails.FirstOrDefault();
                            if (model.MissingChildResourcesDetails == null)
                            {
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        model.Type = viewType;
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
                    var missingChildResourcesBLL = scope.Resolve<IMissingChildResourcesBLL>();

                    Guid? LocalAuthorityCareID = null;
                    var emailtemple = emailTemplateBLL.Get(null, 10).FirstOrDefault();
                    if (emailtemple.Active == true)
                    {
                        var to = model.ToEmail;
                        var cc = emailtemple.To;
                        var body = emailtemple.Body;
                        var subject = emailtemple.Subject;
                        byte[] attachment = null;
                        if (1 == 1)
                        {
                            var details = missingChildResourcesBLL.Get(UserSession.userDetails.ID, null, null, model.NewID);
                            details.MissingChildResourcesDetails = details.lstMissingChildResourcesDetails.FirstOrDefault();
                            details.MissingChildResourcesDetails = details.MissingChildResourcesDetails == null ? new MissingChildResourcesGet_Result() { LocalAuthorityCareID = model.LocalAuthorityCareID } : details.MissingChildResourcesDetails;
                            body = body.Replace("{Address}", details.MissingChildResourcesDetails.Address);
                            body = body.Replace("{FriendsPhoneNo}", details.MissingChildResourcesDetails.FriendsPhoneNo);
                            body = body.Replace("{CurrentConcern}", details.MissingChildResourcesDetails.CurrentConcern);
                            body = body.Replace("{PhysicalAppearance}", details.MissingChildResourcesDetails.PhysicalAppearance);
                            body = body.Replace("{Ethnicity}", details.MissingChildResourcesDetails.Ethnicity);
                            body = body.Replace("{Height}", details.MissingChildResourcesDetails.Height);
                            body = body.Replace("{EyeColor}", details.MissingChildResourcesDetails.EyeColor);
                            body = body.Replace("{HairColor}", details.MissingChildResourcesDetails.HairColor);
                            body = body.Replace("{ClothingWaering}", details.MissingChildResourcesDetails.ClothingWaering);
                            body = body.Replace("{Tatoos}", details.MissingChildResourcesDetails.Tatoos);
                            body = body.Replace("{FamilyMemberName}", details.MissingChildResourcesDetails.FamilyMemberName);
                            body = body.Replace("{FamilyMembeRelation}", details.MissingChildResourcesDetails.FamilyMembeRelation);
                            body = body.Replace("{FamilyMembePhoneNo}", details.MissingChildResourcesDetails.FamilyMembePhoneNo);
                            body = body.Replace("{FamilyMembeEmailID}", details.MissingChildResourcesDetails.FamilyMembeEmailID);
                            body = body.Replace("{FamilyMemberAddress}", details.MissingChildResourcesDetails.FamilyMemberAddress);
                            body = body.Replace("{OtherPeopleName}", details.MissingChildResourcesDetails.OtherPeopleName);
                            body = body.Replace("{OtherPeopleRelation}", details.MissingChildResourcesDetails.OtherPeopleRelation);
                            body = body.Replace("{OtherPeoplePhoneNo}", details.MissingChildResourcesDetails.OtherPeoplePhoneNo);
                            body = body.Replace("{OtherPeopleEmailID}", details.MissingChildResourcesDetails.OtherPeopleEmailID);
                            body = body.Replace("{OtherPeopleAddress}", details.MissingChildResourcesDetails.OtherPeopleAddress);
                            body = body.Replace("{CreatedDate}", details.MissingChildResourcesDetails.CreatedDate.HasValue ? details.MissingChildResourcesDetails.CreatedDate.Value.ToString("d") : DateTime.Now.ToString("d"));

                            string url = "";
                            if (details.MissingChildResourcesDetails.NewID == Guid.Empty)
                            {
                                subject = "Missing Child Resources Template";
                                url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", LocalAuthorityCareID = details.MissingChildResourcesDetails.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.MissingChildResources) });
                            }
                            else
                                url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "MissingChildResources", new { area = "TeamDashboard", ID = details.MissingChildResourcesDetails.NewID, LocalAuthorityCareID = UserSession.Current.NewID });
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
                            LocalAuthorityCareID = details.LocalAuthorityCareID;
                            body = body.Replace("{ChildName}", localAuthority.Name);
                            body = body.Replace("{CompanyName}", UserSession.ClientName);
                            subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                            subject = subject.Replace("{Dates}", details.MissingChildResourcesDetails.CreatedDate.HasValue ? details.MissingChildResourcesDetails.CreatedDate.Value.ToString("d") : DateTime.Now.ToString("d"));

                            //var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/MissingChildResources/print.cshtml", details);
                            //attachment = CommonExtensions.ConvertToPdf(html);
                            attachment = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.MissingChildResources), details.MissingChildResourcesDetails.LocalAuthorityCareID, NewID: details.MissingChildResourcesDetails.ID, UserID: UserSession.userDetails.ID);
                        }
                        var serverdetails = mailServerDetails.Get();
                        var result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Missing Child Resources", attachment: attachment);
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
                var missingChildResourcesBLL = scope.Resolve<IMissingChildResourcesBLL>();
                string html = "";
                var model = new MissingChildAddModel();
                if (LocalAuthorityCareID.HasValue)
                {
                    model = missingChildResourcesBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, null);
                    if (model.lstMissingChildResourcesDetails != null)
                    {
                        model.MissingChildResourcesDetails = model.lstMissingChildResourcesDetails.FirstOrDefault();
                        if (model.MissingChildResourcesDetails == null)
                        {
                            model.MissingChildResourcesDetails = new DAL.MissingChildResourcesGet_Result();
                        }
                    }
                    else
                    {
                        model.lstLocationDetails.Add(new DAL.MissingChildResourcesLocationsGet_Result { Name = "" });
                        //model.lstImageDetails.Add(new DAL.MissingChildResourcesImageDetailsGet_Result { FileName = "" });
                        model.lstImageDetails = new List<DAL.MissingChildResourcesImageDetailsGet_Result>();
                        model.MissingChildResourcesDetails = new DAL.MissingChildResourcesGet_Result();
                    }
                    if (model.lstLocalAreaDetails == null || !model.lstLocalAreaDetails.Any())
                    {
                        model.lstLocalAreaDetails.Add(new DAL.MissingChildResourcesLocalAreaGET_Result());
                    }
                    if (model.lstFriendsContacts == null || !model.lstFriendsContacts.Any())
                    {
                        model.lstFriendsContacts.Add(new DAL.MissingChildResourcesFriendsContactsGET_Result());
                    }
                    if (model.lstFamilyContacts == null || !model.lstFamilyContacts.Any())
                    {
                        model.lstFamilyContacts.Add(new DAL.MissingChildResourcesFamilyContactsGET_Result());
                    }
                }
                html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/MissingChildResources/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "MissingChildResourcesReport.pdf");
            }
        }

        public ActionResult PrintPDF(Guid? LocalAuthorityCareID, string viewType)
        {
            //if ((viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
            if (1 == 1)
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var missingChildResourcesBLL = scope.Resolve<IMissingChildResourcesBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new MissingChildAddModel();
                        model = missingChildResourcesBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, null);
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        if (model.localAuthorityDetails != null)
                        {
                            UserSession.Current.IsEndedPlacement = model.localAuthorityDetails.IsEndedPlacement;
                            UserSession.Current.Name = model.localAuthorityDetails.Name;
                        }
                        if (model.lstMissingChildResourcesDetails != null)
                        {
                            model.MissingChildResourcesDetails = model.lstMissingChildResourcesDetails.FirstOrDefault();
                            model.Type = viewType;
                            if (model.MissingChildResourcesDetails == null)
                            {
                                model.MissingChildResourcesDetails = new DAL.MissingChildResourcesGet_Result();
                                model.Type = "";
                            }
                        }
                        else
                        {
                            model.lstLocationDetails.Add(new DAL.MissingChildResourcesLocationsGet_Result { Name = "" });
                            //model.lstImageDetails.Add(new DAL.MissingChildResourcesImageDetailsGet_Result { FileName = "" });
                            model.lstImageDetails = new List<DAL.MissingChildResourcesImageDetailsGet_Result>();
                            model.MissingChildResourcesDetails = new DAL.MissingChildResourcesGet_Result();
                            model.Type = "";
                        }
                        if (model.lstLocalAreaDetails == null || !model.lstLocalAreaDetails.Any())
                        {
                            model.lstLocalAreaDetails.Add(new DAL.MissingChildResourcesLocalAreaGET_Result());
                        }
                        if (model.lstFriendsContacts == null || !model.lstFriendsContacts.Any())
                        {
                            model.lstFriendsContacts.Add(new DAL.MissingChildResourcesFriendsContactsGET_Result());
                        }
                        if (model.lstFamilyContacts == null || !model.lstFamilyContacts.Any())
                        {
                            model.lstFamilyContacts.Add(new DAL.MissingChildResourcesFamilyContactsGET_Result());
                        }
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;

                        var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 11).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        return View("Add", model);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home", new { area = "" });
                    }
                }
                 
            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }
    }
}