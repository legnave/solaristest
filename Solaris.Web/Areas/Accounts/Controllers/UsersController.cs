using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.Modal.Models;
using Solaris.BLL.Account;
using Solaris.Web.Extension;
using Solaris.Web.Helpers;
using Solaris.Common;
using Autofac;
using Solaris.BLL;

namespace Solaris.Web.Areas.Accounts.Controllers
{

    public class UsersController : Controller
    {
        public int moduleId = 16;
        // GET: Accounts/Users
        [SessionAuthorize]
        public ActionResult List(int? LocalAuthorityCareID)
        {
            if (CommonExtensions.AuthenticateUserPermission(moduleId, enumPermissionType.View.ToString()))
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                    var model = userDetailsBll.Get(UserSession.userDetails.ID, null);
                    ViewBag.localAuthorityCareID = LocalAuthorityCareID;
                    return View(model);
                }
            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        [SessionAuthorize]
        public ActionResult Add(int? LocalAuthorityCareID)
        {
            if (CommonExtensions.AuthenticateUserPermission(moduleId, enumPermissionType.Add.ToString()))
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                    var localAuthorityBll = scope.Resolve<ILocalAuthorityBLL>();

                    var model = new UserDetailsModel();
                    var moduleDetail = userDetailsBll.GetModuleDetails();
                    moduleDetail.ForEach(c =>
                    {
                        model.lstUserPermission.Add(new DAL.UserDetailsWithPermissionGet_Result { ModuleID = c.ID, ModuleName = c.Name });
                    });

                    var statuses = from enumUserRoles s in Enum.GetValues(typeof(enumUserRoles))
                                   select new { ID = Convert.ToInt32(s), Name = s.ToString() };
                    model.lstUserRoles = new SelectList(statuses, "ID", "Name");
                    model.LocalAuthorityCareID = LocalAuthorityCareID;
                    localAuthorityBll.Get(null, null, null).ForEach(c =>
                    {
                        model.lstLocalAithorities.Add(new LocalAuthoritySelectModel { LocalAuthorityID = c.ID, Name = c.Name });
                    });
                    return View(model);
                }                    
            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        [HttpPost]
        [SessionAuthorize]
        public ActionResult Add(UserDetailsModel model)
        {
            model.CreatedDate = DateTime.UtcNow;
            model.ModifiedDate = DateTime.UtcNow;
            model.CreatedUserID = new Guid();
            model.ModifiedUserID = new Guid();
            if (model.UserType == 1)
            {
                model.IsSuperAdmin = true;
            }
            else
            {
                model.IsSuperAdmin = false;
            }
            model.lstLocalAithorities = model.lstLocalAithorities.Where(c => c.IsSelected == true).ToList();

            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                var result = userDetailsBll.Add(model, UserSession.userDetails.ID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                    return RedirectToAction("List", "Users", new { area = "Accounts", LocalAuthorityCareID = model.LocalAuthorityCareID });
                }
                return View();
            }
            
        }
        [SessionAuthorize]
        public ActionResult Edit(Guid? UserID, string viewType, int? LocalAuthorityCareID)
        {
            if (CommonExtensions.AuthenticateUserPermission(moduleId, enumPermissionType.Edit.ToString()) || (CommonExtensions.AuthenticateUserPermission(moduleId, enumPermissionType.View.ToString()) && viewType == "view"))
            {
                if (UserID.HasValue)
                {
                    using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                    {
                        var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                        var localAuthorityBll = scope.Resolve<ILocalAuthorityBLL>();

                        var model = new UserDetailsModel();
                        var userDetails = userDetailsBll.Get(UserSession.userDetails.ID, UserID).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.ID = userDetails.ID;
                            model.EmailID = userDetails.EmailID;
                            model.FullName = userDetails.FullName;
                            model.IsActive = userDetails.IsActive;
                            model.IsSuperAdmin = userDetails.IsSuperAdmin;
                            model.Password = userDetails.Password;
                            model.PhoneNo = userDetails.PhoneNo;
                            model.UserName = userDetails.UserName;
                            model.UserType = userDetails.UserType;
                            model.AllowManage = userDetails.AllowManage;
                            model.AllowMatricreg = userDetails.AllowMetricreg;
                            model.lstUserPermission = userDetailsBll.UsersPermissionGet(model.ID, null);
                        }
                        var statuses = from enumUserRoles s in Enum.GetValues(typeof(enumUserRoles))
                                       select new { ID = Convert.ToInt32(s), Name = s.ToString() };
                        model.lstUserRoles = new SelectList(statuses, "ID", "Name");
                        model.LocalAuthorityCareID = LocalAuthorityCareID;
                        model.viewType = viewType;
                        var selectedAuthorities = localAuthorityBll.GetWithUsers(UserID.Value);
                        localAuthorityBll.Get(null, null, null).ForEach(c =>
                        {
                            bool IsSelected = false;
                            if (selectedAuthorities != null && selectedAuthorities.Any(d => d.LocalAuthorityID == c.ID))
                            {
                                IsSelected = true;
                            }
                            model.lstLocalAithorities.Add(new LocalAuthoritySelectModel { LocalAuthorityID = c.ID, Name = c.Name, IsSelected = IsSelected });
                        });
                        return View(model);
                    }
                    
                }
                return RedirectToAction("Add", "Users", new { @area = "Accounts" });
            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        [HttpPost]
        public ActionResult Edit(UserDetailsModel model)
        {
            model.CreatedDate = DateTime.UtcNow;
            model.ModifiedDate = DateTime.UtcNow;
            model.CreatedUserID = new Guid();
            model.ModifiedUserID = new Guid();
            if (model.UserType == 1)
            {
                model.IsSuperAdmin = true;
            }
            else
            {
                model.IsSuperAdmin = false;
            }
            model.lstLocalAithorities = model.lstLocalAithorities.Where(c => c.IsSelected == true).ToList();

            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                var result = userDetailsBll.Update(model, UserSession.userDetails.ID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                    return RedirectToAction("List", "Users", new { area = "Accounts", LocalAuthorityCareID = model.LocalAuthorityCareID });
                }
                return View(model);
            }
            
        }


        [SessionAuthorize]
        public ActionResult Delete(Guid ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var result = userDetailsBll.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = Resources.Resources.DeletedSuccessfully;
                }
                return Content(result.ToString());
            }
        }
    }
}