using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.Modal.Models;
using Solaris.BLL;
using Solaris.Web.Helpers;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using Solaris.BLL.Admin;
using Solaris.Common;
using Autofac;
using Solaris.BLL.Account;
using Solaris.BLL.TeamDashboard;

namespace Solaris.Web.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Login(string redirectUrl)
        {

            System.Net.WebClient client = new System.Net.WebClient();
            var model = new LoginModal();
            model.redirectUrl = redirectUrl;
            return View(model);
        }

        [HttpPost]
        public ActionResult Login(LoginModal model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {

                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var activityLog = scope.Resolve<IActivityLogBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                var result = userDetailsBll.AuthenticateUser(model);
                if (result != null && !string.IsNullOrEmpty(result.UserName))
                {
                    if (result.UserType == 4)
                        result.IsGuestUser = true;
                    else
                        result.IsGuestUser = false;

                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();

                    Session["UserID"] = result.ID;
                    Session["FromProfilePage"] = false;
                    Session["UserDetails"] = result;
                    Session["userPermissions"] = userDetailsBll.UsersPermissionGet(result.ID, null);
                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;

                    var ClientName = lstSettingDetails.Get(enumSettingKeys.ClientName.ToString()).FirstOrDefault().Value;
                    Session["ClientName"] = ClientName;
                    activityLog.Add(0, Convert.ToInt32(Activities.LogIN), result.ID, "", "");
                    if (string.IsNullOrEmpty(model.redirectUrl))
                    {
                        return RedirectToAction("Index", "Home", new { @area = "" });
                    }
                    else
                    {
                        if (model.redirectUrl.ToLower().Contains("localauthoritycareid") || model.redirectUrl.ToLower().Contains("localathoritycareid"))
                        {
                            Uri myUri = new Uri(model.redirectUrl);
                            string localAuthorityCareID = HttpUtility.ParseQueryString(myUri.Query).Get("localauthoritycareid");
                            if (!string.IsNullOrEmpty(localAuthorityCareID))
                            {
                                var data = localAuthorityCareListBll.Get(null, null, null, Guid.Parse(localAuthorityCareID)).FirstOrDefault();
                                if (data != null && data.LocalAuthorityID > 0)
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


                            }
                        }
                        return Redirect(model.redirectUrl);
                    }
                    //if (result.UserType == Convert.ToInt32(enumUserRoles.Administrator) || result.UserType == Convert.ToInt32(enumUserRoles.SuperAdmin))
                    //{
                    //    //return RedirectToAction("LocalAuthorityCareList", "Home", new { @area = "", IsShowAll=true });
                    //    return RedirectToAction("Index", "Home", new { @area = "" });
                    //}
                    //else
                    //{
                    //    return RedirectToAction("Index", "Home", new { @area = "" });
                    //}
                }
                else
                {
                    model.IsValidate = false;
                    return View(model);
                }
            }
        }

        public ActionResult ForgotPassword()
        {
            var model = new LoginModal();
            return View(model);
        }

        [HttpPost]
        public ActionResult ForgotPassword(LoginModal model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var emailTemplatesBLL = scope.Resolve<IEmailTemplatesBLL>();
                var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>(); 
                var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();


                var result = userDetailsBll.Get(UserSession.userDetails.ID, null, model.UserName).FirstOrDefault();
                if (result != null && !string.IsNullOrEmpty(result.EmailID))
                {
                    var emailtemple = emailTemplatesBLL.Get(null, 3).FirstOrDefault();
                    if (emailtemple.Active == true)
                    {
                        var to = result.EmailID;
                        var cc = emailtemple.To;
                        var body = emailtemple.Body;

                        body = body.Replace("{UserName}", result.UserName);
                        body = body.Replace("{Password}", result.Password);
                        body = body.Replace("{FullName}", result.FullName);
                        body = body.Replace("{EmailID}", result.EmailID);
                        body = body.Replace("{PhoneNo}", result.PhoneNo);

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
                        if (body.Contains("{CompanyName}"))
                        {
                            var companyName = lstSettingDetails.Get(enumSettingKeys.ClientName.ToString()).FirstOrDefault().Value;
                            body = body.Replace("{CompanyName}", companyName);
                        }
                        var serverdetails = mailServerDetails.Get();
                        model.IsValidate = common.SentMail(serverdetails.ReplyToAddress, to, cc, emailtemple.Subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, serverdetails.AliasName);
                    }
                    return View(model);
                }
                else
                {
                    model.IsValidate = false;
                    return View(model);
                }
            }
                
        }
        public ActionResult Logout()
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                try
                {
                    var activityLog = scope.Resolve<IActivityLogBLL>();
                    activityLog.Add(0, Convert.ToInt32(Activities.LogOUT), UserSession.userDetails.ID, "", "");
                    Session.Abandon();
                    Session.Clear();
                }
                catch (Exception ex) { }
                //FormsAuthentication.SignOut();
                return RedirectToAction("Login", "Account", new { area = "" });
            }
                
        }

        public ActionResult KeepAliveURL()
        {
            bool status = false; string message = "";
            try
            {
                if (UserSession.Current == null)
                {
                    status = false;
                }
                else
                {
                    var _userSession = UserSession.Current;
                    if (_userSession != null)
                    {
                        UserSession.Current.DOB = _userSession.DOB;
                        UserSession.Current.LocalAuthorityCareID = _userSession.LocalAuthorityCareID;
                        UserSession.Current.LocalAuthorityID = _userSession.LocalAuthorityID;
                        UserSession.Current.Logo = _userSession.Logo;
                        UserSession.Current.Name = _userSession.Name;
                        UserSession.Current.NewID = _userSession.NewID;
                        UserSession.Current.Photo = _userSession.Photo;                        
                    }
                    HttpContext.Session["userPermissions"] = HttpContext.Session["userPermissions"];
                    HttpContext.Session["UserDetails"] = HttpContext.Session["UserDetails"];
                    HttpContext.Session["ClientLogo"] = HttpContext.Session["ClientLogo"];
                    HttpContext.Session["ClientName"] = HttpContext.Session["ClientName"];
                }
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMsg"] = message = ex.Message;
                status = false;
            }
            return Json(new { result = status, message = message }, JsonRequestBehavior.AllowGet);
        }
    }
}