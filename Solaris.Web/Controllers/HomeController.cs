using Solaris.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.Web.Models;
using Solaris.Modal.Models;
using Solaris.Web.Extension;
using Solaris.DAL;
using Solaris.Web.Helpers;
using Solaris.BLL.Account;
using Solaris.BLL.TeamDashboard;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Solaris.BLL.Admin;
using Solaris.Common;
using Autofac;

namespace Solaris.Web.Controllers
{
    public class HomeController : Controller
    {
        private int ModuleID = 1;
        [SessionAuthorize]
        public ActionResult Index()
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityBll = scope.Resolve<ILocalAuthorityBLL>();

                var data = new List<LocalAuthorityGet_Result>();
                ViewBag.AccessCommandCenter = false;
                if (UserSession.userDetails.IsSuperAdmin)
                    data = localAuthorityBll.Get(null, null, true, null, UserSession.userDetails.ID);
                else
                {

                    data = localAuthorityBll.Get(null, null, true, true, UserSession.userDetails.ID);
                    var lstPermissions = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, null);
                    if (lstPermissions != null && lstPermissions.Where(c => c.ModuleID == 25 && c.IsView == true).Count() > 0)
                    {
                        ViewBag.AccessCommandCenter = true;
                    }

                }
                return View(data);
            }
        }

        [SessionAuthorize]
        public ActionResult Index1()
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityBll = scope.Resolve<ILocalAuthorityBLL>();
                var data = new List<LocalAuthorityGet_Result>();
                ViewBag.AccessCommandCenter = false;
                if (UserSession.userDetails.IsSuperAdmin)
                    data = localAuthorityBll.Get(null, null, true);
                else
                {


                    data = localAuthorityBll.Get(null, null, true, true, UserSession.userDetails.ID);
                    var lstPermissions = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, null);
                    if (lstPermissions != null && lstPermissions.Where(c => c.ModuleID == 25 && c.IsView == true).Count() > 0)
                    {
                        ViewBag.AccessCommandCenter = true;
                    }


                }
                return View(data);
            }
        }

        [SessionAuthorize]
        public ActionResult List()
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                LocalAuthorityCareListModel model = new LocalAuthorityCareListModel();
                if (UserSession.userDetails != null && UserSession.userDetails.ID != Guid.Empty && (UserSession.userDetails.UserType.Value == Convert.ToInt32(enumUserRoles.Administrator) || UserSession.userDetails.UserType == Convert.ToInt32(enumUserRoles.SuperAdmin)))
                {
                    model.lstAuthorityData = localAuthorityCareListBll.Get(null, null, true);
                    return View(model);
                }
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        [SessionAuthorize]
        public ActionResult LocalAuthorityCareList(Guid? localAuthorityID, bool IsShowAll = false)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {

                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityBll = scope.Resolve<ILocalAuthorityBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                LocalAuthorityCareListModel model = new LocalAuthorityCareListModel();
                if (UserSession.userDetails != null && UserSession.userDetails.ID != Guid.Empty && (UserSession.userDetails.UserType.Value == Convert.ToInt32(enumUserRoles.Administrator) || UserSession.userDetails.UserType == Convert.ToInt32(enumUserRoles.SuperAdmin) || 1 == 1) && IsShowAll == true)
                {

                    //model.localAuthorityID = 1;
                    //model.Logo = localAuthorityBll.Get(localAuthorityID, true).FirstOrDefault().Logo;
                    model.lstAuthorityData = localAuthorityCareListBll.Get(null, null, true);
                    model.IsSuperAdmin = userDetailsBll.Get(UserSession.userDetails.ID, UserSession.userDetails.ID).FirstOrDefault().IsSuperAdmin;
                    model.lstPermissions = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, null);
                    new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.LocalAuthorities), Convert.ToInt32(Activities.View), UserSession.userDetails.ID, Convert.ToString(localAuthorityID), Convert.ToString(localAuthorityID));
                    return View(model);
                }
                else if (localAuthorityID.HasValue)
                {
                    model.localAuthorityID = localAuthorityID.Value;

                    var LocalAuthorities = localAuthorityBll.Get(null, localAuthorityID, null).FirstOrDefault();
                    if (LocalAuthorities != null)
                    {
                        model.ID = LocalAuthorities.ID;
                        model.Logo = LocalAuthorities.Logo;
                        model.lstAuthorityData = localAuthorityCareListBll.Get(null, LocalAuthorities.ID, true);
                        model.IsLogoShow = true;
                        if (!string.IsNullOrEmpty(Convert.ToString(Session["UserID"])))
                        {
                            Guid? UserID = Guid.Parse(Convert.ToString(Session["UserID"]));
                            if (UserID.HasValue)
                            {
                                var userDetails = userDetailsBll.Get(UserSession.userDetails.ID, UserID).FirstOrDefault();
                                model.IsSuperAdmin = userDetails.IsSuperAdmin;
                                model.AllowManage = userDetails.AllowManage;
                                model.lstPermissions = userDetailsBll.UsersPermissionGet(UserID, null);
                                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.LocalAuthorities), Convert.ToInt32(Activities.View), UserSession.userDetails.ID, Convert.ToString(localAuthorityID), Convert.ToString(localAuthorityID));
                                return View(model);
                            }
                        }
                    }
                }
            }

            return RedirectToAction("Index", "Home", new { area = "" });
        }
        [SessionAuthorize]
        public ActionResult LocalAuthorityCareList1(Guid? localAuthorityID, bool IsShowAll = false)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityBll = scope.Resolve<ILocalAuthorityBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                LocalAuthorityCareListModel model = new LocalAuthorityCareListModel();
                if (UserSession.userDetails != null && UserSession.userDetails.ID != Guid.Empty && (UserSession.userDetails.UserType.Value == Convert.ToInt32(enumUserRoles.Administrator) || UserSession.userDetails.UserType == Convert.ToInt32(enumUserRoles.SuperAdmin)) && IsShowAll == true)
                {
                    //model.localAuthorityID = 1;
                    //model.Logo = localAuthorityBll.Get(localAuthorityID, true).FirstOrDefault().Logo;
                    model.lstAuthorityData = localAuthorityCareListBll.Get(null, null, true);
                    model.IsSuperAdmin = userDetailsBll.Get(UserSession.userDetails.ID, UserSession.userDetails.ID).FirstOrDefault().IsSuperAdmin;
                    model.lstPermissions = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, null);
                    return View(model);
                }
                else if (localAuthorityID.HasValue)
                {
                    model.localAuthorityID = localAuthorityID.Value;

                    var LocalAuthorities = localAuthorityBll.Get(null, localAuthorityID, null).FirstOrDefault();
                    if (LocalAuthorities != null)
                    {
                        model.ID = LocalAuthorities.ID;
                        model.Logo = LocalAuthorities.Logo;
                        model.lstAuthorityData = localAuthorityCareListBll.Get(null, LocalAuthorities.ID, true);
                        model.IsLogoShow = true;
                        if (!string.IsNullOrEmpty(Convert.ToString(Session["UserID"])))
                        {
                            Guid? UserID = Guid.Parse(Convert.ToString(Session["UserID"]));
                            if (UserID.HasValue)
                            {
                                var userDetails = userDetailsBll.Get(UserSession.userDetails.ID, UserID).FirstOrDefault();
                                model.IsSuperAdmin = userDetails.IsSuperAdmin;
                                model.AllowManage = userDetails.AllowManage;
                                model.lstPermissions = userDetailsBll.UsersPermissionGet(UserID, null);
                                return View(model);
                            }
                        }
                    }
                }
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        [SessionAuthorize]
        public ActionResult ProfileCreator(int? localAuthorityID, Guid? localAuthorityCareID, bool IsNew = false)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {

                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var unitDatails = scope.Resolve<IUnitDetailsBLL>();
                var localAuthorityBll = scope.Resolve<ILocalAuthorityBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString()) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString()))
                {
                    TempData.Remove("LocalAuthorityID");
                    if (localAuthorityID.HasValue || IsNew)
                    {

                        var model = new LocalAuthorityCareListViewModel();
                        if (localAuthorityCareID.HasValue)
                        {
                            model = localAuthorityCareListBll.View(localAuthorityCareID.Value);
                            if (model.localAuthorityCareList.DateOfBirth.HasValue)
                            {
                                model.DOBDay = model.localAuthorityCareList.DateOfBirth.Value.Day.ToString();
                                model.DOBMonth = model.localAuthorityCareList.DateOfBirth.Value.Month.ToString();
                                model.DOBYear = model.localAuthorityCareList.DateOfBirth.Value.Year.ToString();
                            }
                            if (model.localAuthorityCareList.PlacementStartDate.HasValue)
                            {
                                model.PlacementDay = model.localAuthorityCareList.PlacementStartDate.Value.Day.ToString();
                                model.PlacementMonth = model.localAuthorityCareList.PlacementStartDate.Value.Month.ToString();
                                model.PlacementYear = model.localAuthorityCareList.PlacementStartDate.Value.Year.ToString();
                            }
                        }
                        else
                        {
                            model.localAuthorityCareList = new LocalAuthorityCareListGet_Result();
                            var locaAuthority = localAuthorityBll.Get(localAuthorityID, null, true, IsShowActivity: false).FirstOrDefault();
                            if (locaAuthority != null)
                                model.ProfileLogo = locaAuthority.Logo;
                        }

                        if (model.lstCareProfessionalDetails == null || model.lstCareProfessionalDetails.Count() == 0)
                        {
                            model.lstCareProfessionalDetails.Add(new DAL.LocalAuthorityCareProfessionalsGET_Result());
                        }
                        if (model.lstHealthContactDetails == null || model.lstHealthContactDetails.Count() == 0)
                        {
                            model.lstHealthContactDetails.Add(new DAL.LocalAuthorityCareHealthContactsGET_Result());
                        }
                        if (model.lstFamilyContactDetails == null || model.lstFamilyContactDetails.Count() == 0)
                        {
                            model.lstFamilyContactDetails.Add(new DAL.LocalAuthorityCareFamilyContactsGET_Result());
                        }

                        model.UnitList = new SelectList(unitDatails.Get(UserSession.userDetails.ID, IsShowActivity: false), "ID", "Name");
                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 1).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        //model.LocalAuthorityList = new SelectList(localAuthorityBll.Get(null, null, true), "ID", "Name");
                        model.lstLocalAuthority = localAuthorityBll.Get(null, null, true, IsShowActivity: false);
                        //if (!IsNew)
                        //{

                        //}
                        //else
                        //{
                        //    model.localAuthorityCareList.LocalAuthorityID = localAuthorityID.Value;
                        //}
                        model.IsNew = IsNew;
                        new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Profile), Convert.ToInt32(Activities.View), UserSession.userDetails.ID, Convert.ToString(localAuthorityCareID), Convert.ToString(localAuthorityCareID), LocalAuthorityCareID: localAuthorityCareID);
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

        [HttpPost]
        [SessionAuthorize]
        public ActionResult ProfileCreator(LocalAuthorityCareListViewModel viewModel)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityBll = scope.Resolve<ILocalAuthorityBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var id = UserSession.Current.LocalAuthorityCareID;
                var result = 0;
                if (TempData["LocalAuthorityID"] != null)
                {
                    viewModel.localAuthorityCareList.ID = Convert.ToInt32(TempData["LocalAuthorityID"]);
                    TempData.Keep();
                }
                //viewModel.localAuthorityCareList.DateOfBirth = HMTLHelperExtensions.ParseDate(viewModel.DOBDay, viewModel.DOBMonth, viewModel.DOBYear);
                //viewModel.localAuthorityCareList.PlacementStartDate = HMTLHelperExtensions.ParseDate(viewModel.PlacementDay, viewModel.PlacementMonth, viewModel.PlacementYear);

                if (string.IsNullOrEmpty(viewModel.localAuthorityCareList.Logo))
                {
                    var locaAuthority = localAuthorityBll.Get(viewModel.localAuthorityCareList.LocalAuthorityID, null, true, IsShowActivity: false).FirstOrDefault();
                    if (locaAuthority != null && !string.IsNullOrEmpty(locaAuthority.Logo))
                    {
                        string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(Server.MapPath("~/Content/Images/LocalAuthoritiesLogo/" + locaAuthority.Logo));
                        System.IO.File.Copy(Server.MapPath("~/Content/Images/LocalAuthoritiesLogo/" + locaAuthority.Logo), Server.MapPath("~/Content/Images/localAuthorityLogo/" + newFileName));
                        viewModel.localAuthorityCareList.Logo = newFileName;
                    }
                }
                if (viewModel.localAuthorityCareList.ID > 0)
                {
                    result = localAuthorityCareListBll.Update(viewModel, UserSession.userDetails.ID);
                }
                else
                {
                    viewModel.lstCareProfessionalDetails = viewModel.lstCareProfessionalDetails.Where(c => c.IsDeleted == false).ToList();
                    viewModel.lstFamilyContactDetails = viewModel.lstFamilyContactDetails.Where(c => c.IsDeleted == false).ToList();
                    viewModel.lstHealthContactDetails = viewModel.lstHealthContactDetails.Where(c => c.IsDeleted == false).ToList();

                    result = localAuthorityCareListBll.Insert(viewModel, UserSession.userDetails.ID);
                    TempData["LocalAuthorityID"] = result;
                }

                if (result > 0)
                {
                    //if (viewModel.IsNew)
                    //{
                    //    //return RedirectToAction("List");
                    //}
                    //else
                    //{
                    //    var localAuthorityDetails = localAuthorityBll.Get(viewModel.localAuthorityCareList.LocalAuthorityID, null, null).FirstOrDefault();
                    //    return RedirectToAction("LocalAuthorityCareList", new { localAuthorityID = localAuthorityDetails.NewID });
                    //}
                    var localAuthorityDetails = localAuthorityBll.Get(viewModel.localAuthorityCareList.LocalAuthorityID, null, null, IsShowActivity: false).FirstOrDefault();
                    return Json(new { status = true, localAuthorityID = localAuthorityDetails.NewID, IsNew = viewModel.IsNew }, JsonRequestBehavior.DenyGet);
                }
                else
                    return Json(new { status = false, IsNew = viewModel.IsNew }, JsonRequestBehavior.DenyGet);
            }
        }

        [SessionAuthorize]
        public ActionResult ViewProfile(Guid? localAuthorityCareID)
        {
            //if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString()))
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();
                var dailyLogBLL = scope.Resolve<IDailyLogBLL>();
                var incidentReportBll = scope.Resolve<IIncidentReportBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();




                if (1 == 1)
                {
                    if (localAuthorityCareID.HasValue)
                    {
                        var model = localAuthorityCareListBll.View(localAuthorityCareID.Value);
                        model.lstMonthDetails = weeklyReport.MonthDetailsGet(model.localAuthorityCareList.NewID, 2018);
                        model.lstWeeklyReport = weeklyReport.Get(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, NewID: null, IsShowActivity: false).lstWeeklyReport;

                        ProfileViewModel profileViewModel = new ProfileViewModel();
                        profileViewModel.lstMonths.Add(new weeklymonths { month = DateTime.Now.Month, year = DateTime.Now.Year, lstWeeklyReport = weeklyReport.Get(null, model.localAuthorityCareList.NewID, DateTime.Now.Month, DateTime.Now.Year), lstProfileImages = new LocalAuthorityCareListBLL().LocalAuthorityCareImagesGet(null, model.localAuthorityCareList.ID, DateTime.Now.Month, DateTime.Now.Year), lstDailyLogs = dailyLogBLL.Get(model.localAuthorityCareList.NewID, DateTime.Now.Month, DateTime.Now.Year) });
                        profileViewModel.lstMonths.Add(new weeklymonths { month = DateTime.Now.AddMonths(-1).Month, year = DateTime.Now.AddMonths(-1).Year, lstWeeklyReport = weeklyReport.Get(null, model.localAuthorityCareList.NewID, DateTime.Now.AddMonths(-1).Month, DateTime.Now.AddMonths(-1).Year), lstProfileImages = new LocalAuthorityCareListBLL().LocalAuthorityCareImagesGet(null, model.localAuthorityCareList.ID, DateTime.Now.AddMonths(-1).Month, DateTime.Now.AddMonths(-1).Year), lstDailyLogs = dailyLogBLL.Get(model.localAuthorityCareList.NewID, DateTime.Now.AddMonths(-1).Month, DateTime.Now.AddMonths(-1).Year) });
                        model.profileViewModel = profileViewModel;
                        model.lstIncidentReports = incidentReportBll.PublishedGet(null, model.localAuthorityCareList.NewID);
                        model.weeklyReports = weeklyReport.LatestGet(model.localAuthorityCareList.NewID);
                        if (model.weeklyReports == null)
                        {
                            model.weeklyReports = new DAL.WeeklyReportsLatestCreatedGet_Result();
                        }
                        else if (model.weeklyReports.ID > 0)
                        {
                            model.lstWeeklyAttendanceScore = weeklyReport.WeeklyAttendanceScoreGet(model.localAuthorityCareList.NewID, model.weeklyReports.ID);
                        }
                        model.lstReportCount = localAuthorityCareListBll.LocalAuthorityCareListReportCountGet(model.localAuthorityCareList.NewID);
                        model.lstReportDocumentCount = localAuthorityCareListBll.LocalAuthorityCareDocumentDetailsGet(model.localAuthorityCareList.ID);
                        setUserSession(model.localAuthorityCareList);


                        DateTime now = DateTime.Now;
                        var startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-1);
                        var endDate = startDate.AddMonths(1).AddDays(-1);

                        bool IsMonthReport = false;
                        var MonthReportSetting = lstSettingDetails.Get(enumSettingKeys.IsMonthlyReport.ToString()).FirstOrDefault();
                        if (MonthReportSetting != null && MonthReportSetting.Value == "True")
                            IsMonthReport = true;
                        if (IsMonthReport == true)
                            model.IsWeeklyReportMonthlyView = monthlyReportsNewBLL.GetDetails(null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstMonthlyReport.Count() >= 1 ? true : false;
                        else
                            model.IsWeeklyReportMonthlyView = weeklyReport.GetDetails(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstWeeklyReport.Count() >= 4 ? true : false;

                        //model.IsWeeklyReportMonthlyView = true;
                        if (model.IsWeeklyReportMonthlyView == true)
                        {
                            model.weeklyReportMonthlyView = weeklyReport.Get(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, startDate, endDate);
                            model.MonthlyViewStartDate = startDate;
                            model.MonthlyViewEndDate = endDate;
                        }


                        startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-3);
                        endDate = startDate.AddMonths(3).AddDays(-1);
                        if (IsMonthReport == true)
                            model.IsWeeklyReportQuerterView = monthlyReportsNewBLL.GetDetails(null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstMonthlyReport.Count() >= 3 ? true : false;
                        else
                            model.IsWeeklyReportQuerterView = weeklyReport.GetDetails(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstWeeklyReport.Count() >= 12 ? true : false;
                        //model.IsWeeklyReportQuerterView = true;
                        if (model.IsWeeklyReportQuerterView == true)
                        {
                            model.weeklyReportQuerterView = weeklyReport.Get(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, startDate, endDate);
                            model.QuarterViewStartDate = startDate;
                            model.QuarterViewEndDate = endDate;
                        }
                        startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-6);
                        endDate = startDate.AddMonths(6).AddDays(-1);
                        if (IsMonthReport == true)
                            model.IsWeeklyReportHalfYearlyView = monthlyReportsNewBLL.GetDetails(null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstMonthlyReport.Count() >= 6 ? true : false;
                        else
                            model.IsWeeklyReportHalfYearlyView = weeklyReport.GetDetails(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstWeeklyReport.Count() >= 24 ? true : false;
                        //model.IsWeeklyReportHalfYearlyView = true;
                        if (model.IsWeeklyReportHalfYearlyView == true)
                        {
                            model.weeklyReportHalfYearlyView = weeklyReport.Get(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, startDate, endDate);
                            model.HalfYearlyViewStartDate = startDate;
                            model.HalfYearlyViewEndDate = endDate;
                        }
                        startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-12);
                        endDate = startDate.AddMonths(12).AddDays(-1);
                        if (IsMonthReport == true)
                            model.IsWeeklyReportYearlyView = monthlyReportsNewBLL.GetDetails(null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstMonthlyReport.Count() >= 12 ? true : false;
                        else
                            model.IsWeeklyReportYearlyView = weeklyReport.GetDetails(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstWeeklyReport.Count() >= 48 ? true : false;
                        //model.IsWeeklyReportYearlyView = true;
                        if (model.IsWeeklyReportYearlyView == true)
                        {
                            model.weeklyReportYearlyView = weeklyReport.Get(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, startDate, endDate);
                            model.YearlyViewStartDate = startDate;
                            model.YearlyViewEndDate = endDate;
                        }
                        model.lstProgressionTargets = progressionTargets.Get(localAuthorityCareID.Value);
                        var appointments = appointmentsBLL.Get(UserSession.userDetails.ID, null, localAuthorityCareID, date: DateTime.Now, IsShowActivity: false);
                        if (appointments != null && appointments.Where(c => c.Type == 1).Count() > 0)
                        {
                            model.IsCurrentAppointments = true;
                            model.CurrentAppointmentID = appointments.Where(c => c.Type == 1).FirstOrDefault().ID;
                        }
                        model.CSPSDetails = new CSPSViewModel();
                        model.CSPSDetails.LocalAuthorityCareID = localAuthorityCareID.Value;
                        model.CSPSDetails.weeklyReports = model.weeklyReports;
                        model.CSPSDetails.lstProgressionTargets = model.lstProgressionTargets;
                        var AppointmentList = appointmentsBLL.Get(UserSession.userDetails.ID, null, localAuthorityCareID.Value, IsShowActivity: false);
                        if (AppointmentList != null && AppointmentList.Any(c => c.Type == 2 || c.Type == 4))
                            model.CSPSDetails.AppointmentScore = Convert.ToDecimal(AppointmentList.Where(c => c.Type == 2).Count()) / Convert.ToDecimal(AppointmentList.Where(c => c.Type == 2 || c.Type == 4).Count()) * 10;

                        Session["FromProfilePage"] = true;
                        new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Profile), Convert.ToInt32(Activities.View), UserSession.userDetails.ID, Convert.ToString(localAuthorityCareID), Convert.ToString(localAuthorityCareID), LocalAuthorityCareID: localAuthorityCareID);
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
        public ActionResult TeamDashboard1(Guid? localAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                if (localAuthorityCareID.HasValue)
                {

                    var model = new TeamDashboardViewModel();
                    var data = localAuthorityCareListBll.Get(null, null, null, localAuthorityCareID).FirstOrDefault();
                    if (data != null && data.LocalAuthorityID > 0)
                    {
                        if (data.IsEndedPlacement)
                            ViewBag.IsEndedPlacement = data.IsEndedPlacement;
                        //Tuple<int, int> model = new Tuple<int, int>(data.LocalAuthorityID, localAuthorityCareID.Value);
                        model.LocalAuthorityID = data.LocalAuthorityID;
                        model.LocalAuthorityCareID = data.ID;
                        model.NewID = data.NewID;
                        if (!string.IsNullOrEmpty(Convert.ToString(Session["UserID"])))
                        {
                            Guid? UserID = Guid.Parse(Convert.ToString(Session["UserID"]));
                            if (UserID.HasValue)
                            {
                                model.IsSuperAdmin = userDetailsBll.Get(UserSession.userDetails.ID, UserID).FirstOrDefault().IsSuperAdmin;
                                model.lstPermission = userDetailsBll.UsersPermissionGet(UserID, null);
                                setUserSession(data);
                                Session["FromProfilePage"] = false;
                                return View(model);
                            }
                        }
                    }
                }
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        [SessionAuthorize]
        public ActionResult TeamDashboard(Guid? localAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var careSupportPlanBLL = scope.Resolve<ICareSupportPlanBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                if (localAuthorityCareID.HasValue)
                {

                    var model = new TeamDashboardViewModel();
                    var data = localAuthorityCareListBll.Get(null, null, null, localAuthorityCareID).FirstOrDefault();
                    if (data != null && data.LocalAuthorityID > 0)
                    {
                        if (data.IsEndedPlacement)
                            ViewBag.IsEndedPlacement = data.IsEndedPlacement;
                        //Tuple<int, int> model = new Tuple<int, int>(data.LocalAuthorityID, localAuthorityCareID.Value);
                        model.LocalAuthorityID = data.LocalAuthorityID;
                        model.LocalAuthorityCareID = data.ID;
                        model.NewID = data.NewID;

                        model.IsPlanCreated = careSupportPlanBLL.Get(UserSession.userDetails.ID, null, data.NewID).Count() > 0 ? true : false;
                        if (!string.IsNullOrEmpty(Convert.ToString(Session["UserID"])))
                        {
                            Guid? UserID = Guid.Parse(Convert.ToString(Session["UserID"]));
                            if (UserID.HasValue)
                            {
                                model.IsSuperAdmin = userDetailsBll.Get(UserSession.userDetails.ID, UserID).FirstOrDefault().IsSuperAdmin;
                                model.lstPermission = userDetailsBll.UsersPermissionGet(UserID, null);
                                setUserSession(data);
                                Session["FromProfilePage"] = false;
                                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Profile), Convert.ToInt32(Activities.View), UserSession.userDetails.ID, Convert.ToString(localAuthorityCareID), Convert.ToString(localAuthorityCareID), LocalAuthorityCareID: localAuthorityCareID);
                                return View(model);
                            }
                        }
                    }

                }
                return RedirectToAction("Index", "Home", new { area = "" });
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

        [HttpPost]
        [SessionAuthorize]
        public JsonResult SaveLocalAuthorityImage(Solaris.DAL.LocalAuthorityCareImagesGet_Result data)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                if (data.LocalAuthorityCareID > 0)
                {
                    var result = localAuthorityCareListBll.LocalAuthorityCareImagesInsert(data);
                    if (result == 1)
                    {
                        return Json(new { status = false, message = "Max limit exceed for this month" });
                    }
                    else
                    {
                        return Json(new { status = true, message = "Uploaded successfully" });
                    }
                }
                return Json(new { status = false, message = "" });
            }
        }

        [SessionAuthorize]
        public ActionResult ExternalDocumentGet(int LocalAuthorityCareID, int DocumentTypeID, int ModuleID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                if (UserSession.userDetails.IsSuperAdmin || UserSession.userPermissionDetails.Where(c => c.ModuleID == ModuleID && c.IsExternalReport == true).Count() > 0)
                {
                    var localAuthorityCareListBLL = localAuthorityCareListBll;
                    var data = localAuthorityCareListBLL.ExternalDocumentGet(null, LocalAuthorityCareID, DocumentTypeID);
                    ViewBag.AllowDelete = (UserSession.userDetails.IsSuperAdmin || UserSession.userPermissionDetails.Where(c => c.ModuleID == ModuleID && c.IsExternalReportDelete == true).Count() > 0) ? true : false;
                    return PartialView("~/Views/Shared/_ExternalDocumentList.cshtml", data);
                }
                else
                    return Content("");
            }
        }

        [HttpPost]
        [SessionAuthorize]
        public JsonResult SaveExternalDocument(LocalAuthorityCareDocumentDetailsGet_Result data, int ModuleID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                var localAuthorityCareListBLL = localAuthorityCareListBll;
                localAuthorityCareListBLL.LocalAuthorityCareDocumentInsert(data, UserSession.userDetails.ID, ModuleID);
                return Json(new { status = true }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [SessionAuthorize]
        public bool SendAuthorisedComment(AuthorisedCommentModel data)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                var emailtemple = emailTemplateBLL.Get(null).FirstOrDefault();
                if (emailtemple.Active == true)
                {
                    var to = emailtemple.To;
                    var cc = emailtemple.cc;
                    var body = emailtemple.Body;
                    var link = "<a href='" + data.Link + "'>" + GlobalResource.GetGlobalResources("Resources", data.Source) + ":" + data.Title + "</a>";
                    body = body.Replace("{Name}", data.Name);
                    body = body.Replace("{JobTitle}", data.JobTitle);
                    body = body.Replace("{Organisation}", data.Organisation);
                    body = body.Replace("{Comments}", data.Comments);
                    body = body.Replace("{Source}", link);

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
                    body = body.Replace("{CompanyName}", UserSession.ClientName);
                    var serverdetails = mailServerDetails.Get();
                    return common.SentMail(serverdetails.ReplyToAddress, to, cc, emailtemple.Subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Authorised Comments");


                }
                return false;
            }
        }

        [HttpPost]
        [SessionAuthorize]
        public bool SendExternalDocument(string EmailID, List<string> ExternalFiles, int ModulesID = 0)
        {
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                    var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                    var emailtemple = emailTemplateBLL.Get(null, 16).FirstOrDefault();
                    if (emailtemple.Active == true)
                    {
                        var to = EmailID;
                        var body = emailtemple.Body;
                        var serverdetails = mailServerDetails.Get();
                        List<MultipleAttachment> attachments = new List<MultipleAttachment>();
                        foreach (var extFile in ExternalFiles)
                        {
                            attachments.Add(new MultipleAttachment()
                            {
                                FileName = extFile,
                                AttachmentFile = System.IO.File.ReadAllBytes(Server.MapPath("~/Content/Images/ExternalDocuments/" + extFile))
                            });
                        }
                        var result = common.SentMail(serverdetails.ReplyToAddress, EmailID, "", emailtemple.Subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, serverdetails.AliasName, _attachments: attachments);
                        new ActivityLogBLL().Add(ModulesID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", EmailID, emailtemple.Subject);
                        return result;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        [HttpPost]
        [SessionAuthorize]
        public JsonResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                bool status = false;
                int result = 0;
                try
                {
                    result = localAuthorityCareListBll.Delete(ID, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        status = true;
                    }
                }
                catch (Exception ex)
                {

                }
                return Json(new { result = result, status = status }, JsonRequestBehavior.AllowGet);
            }
        }

        [SessionAuthorize]
        public ActionResult print(int? localAuthorityID, Guid? localAuthorityCareID, string viewType = "", bool IsNew = false)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var incidentReportBll = scope.Resolve<IIncidentReportBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();

                var localAuthority = localAuthorityCareListBll.Get(null, null, null, localAuthorityCareID).FirstOrDefault();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), localAuthorityCareID))
                {
                    if (localAuthorityCareID.HasValue)
                    {

                        setUserSession(localAuthority);

                        var model = localAuthorityCareListBll.View(localAuthorityCareID.Value);
                        model.lstMonthDetails = weeklyReport.MonthDetailsGet(localAuthorityCareID.Value, 2018);
                        model.lstWeeklyReport = weeklyReport.Get(UserSession.userDetails.ID, null, localAuthorityCareID.Value, NewID: null, IsShowActivity: false).lstWeeklyReport;

                        ProfileViewModel profileViewModel = new ProfileViewModel();
                        profileViewModel.lstMonths.Add(new weeklymonths { month = DateTime.Now.Month, year = DateTime.Now.Year, lstWeeklyReport = weeklyReport.Get(null, localAuthorityCareID, DateTime.Now.Month, DateTime.Now.Year), lstProfileImages = new LocalAuthorityCareListBLL().LocalAuthorityCareImagesGet(null, model.ID, DateTime.Now.Month, DateTime.Now.Year) });
                        profileViewModel.lstMonths.Add(new weeklymonths { month = DateTime.Now.AddMonths(-1).Month, year = DateTime.Now.AddMonths(-1).Year, lstWeeklyReport = weeklyReport.Get(null, localAuthorityCareID, DateTime.Now.AddMonths(-1).Month, DateTime.Now.AddMonths(-1).Year), lstProfileImages = new LocalAuthorityCareListBLL().LocalAuthorityCareImagesGet(null, model.ID, DateTime.Now.AddMonths(-1).Month, DateTime.Now.AddMonths(-1).Year) });
                        model.profileViewModel = profileViewModel;
                        model.lstIncidentReports = incidentReportBll.PublishedGet(null, localAuthority.NewID);
                        model.weeklyReports = weeklyReport.LatestGet(localAuthorityCareID.Value);
                        if (model.weeklyReports == null)
                        {
                            model.weeklyReports = new DAL.WeeklyReportsLatestCreatedGet_Result();
                        }
                        setUserSession(model.localAuthorityCareList);
                        model.IsPrint = true;
                        model.viewType = viewType;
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


        [HttpPost]
        [SessionAuthorize]
        public JsonResult DeleteProfileImage(int ImageID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                var result = localAuthorityCareListBll.DeleteGallaryImage(ImageID);
                if (result > 0)
                {
                    return Json(new { status = true, messages = Resources.Resources.GalleryImageDeletedSuccessfully }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { status = false, messages = Resources.Resources.GalleryImageDeletedFailed }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [SessionAuthorize]
        public async Task<bool> SendReport(EmailSendModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                var emailtemple = emailTemplateBLL.Get(null, 5).FirstOrDefault();
                if (emailtemple.Active == true && !string.IsNullOrEmpty(model.ToEmail))
                {
                    var to = model.ToEmail;
                    var cc = emailtemple.To;
                    var body = emailtemple.Body;
                    var subject = emailtemple.Subject;
                    byte[] attachment = null;
                    var childDetails = localAuthorityCareListBll.ViewDetails(null, model.ID);
                    if (1 == 1)
                    {

                        body = body.Replace("{Name}", childDetails.localAuthorityCareList.Name);
                        body = body.Replace("{KeyworkerName}", childDetails.localAuthorityCareList.KeyworkerName);
                        body = body.Replace("{IsActive}", childDetails.localAuthorityCareList.IsActive.HasValue ? childDetails.localAuthorityCareList.IsActive.Value.ToString() : "");
                        body = body.Replace("{PlacementStartDate}", childDetails.localAuthorityCareList.PlacementStartDate.HasValue ? childDetails.localAuthorityCareList.PlacementStartDate.Value.ToString("d") : "");
                        body = body.Replace("{DateOfBirth}", childDetails.localAuthorityCareList.DateOfBirth.HasValue ? childDetails.localAuthorityCareList.DateOfBirth.Value.ToString("d") : "");
                        body = body.Replace("{Allergies}", childDetails.localAuthorityCareList.Allergies);
                        body = body.Replace("{Gender}", childDetails.localAuthorityCareList.Gender);

                        body = body.Replace("{EthnicOrigin}", childDetails.localAuthorityCareList.EthnicOrigin);
                        body = body.Replace("{MedicalCondition}", childDetails.localAuthorityCareList.MedicalCondition);
                        body = body.Replace("{Education}", childDetails.localAuthorityCareList.Education);
                        body = body.Replace("{Languages}", childDetails.localAuthorityCareList.Languages);
                        body = body.Replace("{ClientContactNo}", childDetails.localAuthorityCareList.ClientContactNo);
                        body = body.Replace("{ClientEmailAddress}", childDetails.localAuthorityCareList.ClientEmailAddress);
                        body = body.Replace("{ReasonForReferral}", childDetails.localAuthorityCareList.ReasonForReferral);
                        body = body.Replace("{RiskSummary}", childDetails.localAuthorityCareList.RiskSummary);
                        body = body.Replace("{IdentifiedNeeds}", childDetails.localAuthorityCareList.IdentifiedNeeds);
                        body = body.Replace("{InEducationTraining}", childDetails.localAuthorityCareList.InEducationTraining.HasValue ? childDetails.localAuthorityCareList.InEducationTraining.Value.ToString() : "");
                        body = body.Replace("{Employed}", childDetails.localAuthorityCareList.Employed.HasValue ? childDetails.localAuthorityCareList.Employed.Value.ToString() : "");
                        body = body.Replace("{FullIndependence}", childDetails.localAuthorityCareList.FullIndependence.HasValue ? childDetails.localAuthorityCareList.FullIndependence.Value.ToString() : "");
                        body = body.Replace("{MedicalRegistration}", childDetails.localAuthorityCareList.MedicalRegistration.HasValue ? childDetails.localAuthorityCareList.MedicalRegistration.Value.ToString() : "");
                        body = body.Replace("{HealthSummary}", childDetails.localAuthorityCareList.HealthSummary);
                        body = body.Replace("{EducationSchool}", childDetails.localAuthorityCareList.EducationSchool);
                        body = body.Replace("{EducationCourse}", childDetails.localAuthorityCareList.EducationCourse);
                        body = body.Replace("{EducationLevel}", childDetails.localAuthorityCareList.EducationLevel);
                        body = body.Replace("{EducationPhone}", childDetails.localAuthorityCareList.EducationPhone);
                        body = body.Replace("{EmploymentSchool}", childDetails.localAuthorityCareList.EmploymentSchool);
                        body = body.Replace("{EmploymentCourse}", childDetails.localAuthorityCareList.EmploymentCourse);
                        body = body.Replace("{EmploymentLevel}", childDetails.localAuthorityCareList.EmploymentLevel);
                        body = body.Replace("{EmploymentPhone}", childDetails.localAuthorityCareList.EmploymentPhone);
                        body = body.Replace("{IsPublish}", childDetails.localAuthorityCareList.IsPublish.HasValue ? childDetails.localAuthorityCareList.IsPublish.Value.ToString() : "");
                        body = body.Replace("{UnitName}", childDetails.localAuthorityCareList.UnitName);
                        body = body.Replace("{LocalAuthorityName}", childDetails.localAuthorityCareList.LocalAuthorityName);
                        body = body.Replace("{CompanyName}", UserSession.ClientName);

                        string url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("print", "Home", new { area = "", localAuthorityID = childDetails.localAuthorityCareList.LocalAuthorityID, localAuthorityCareID = childDetails.localAuthorityCareList.NewID });
                        body = body.Replace("{ReportLink}", url);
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
                        subject = subject.Replace("{ChildName}", childDetails.localAuthorityCareList.Name);
                        //var localAuthorityCareID = 1;
                        //var localAuthority = localAuthorityCareListBll.Get(localAuthorityCareID, null, null).FirstOrDefault();
                        //setUserSession(localAuthority);

                        //var model1 = new LocalAuthorityCareListBLL().View(localAuthorityCareID);
                        //model1.lstMonthDetails = weeklyReport.MonthDetailsGet(localAuthorityCareID, 2018);
                        //model1.lstWeeklyReport = weeklyReport.Get(null, localAuthorityCareID).lstWeeklyReport;

                        //ProfileViewModel profileViewModel = new ProfileViewModel();
                        //profileViewModel.lstMonths.Add(new weeklymonths { month = DateTime.Now.Month, year = DateTime.Now.Year, lstWeeklyReport = weeklyReport.Get(null, localAuthorityCareID, DateTime.Now.Month, DateTime.Now.Year), lstProfileImages = new LocalAuthorityCareListBLL().LocalAuthorityCareImagesGet(null, localAuthorityCareID, DateTime.Now.Month, DateTime.Now.Year) });
                        //profileViewModel.lstMonths.Add(new weeklymonths { month = DateTime.Now.AddMonths(-1).Month, year = DateTime.Now.AddMonths(-1).Year, lstWeeklyReport = weeklyReport.Get(null, localAuthorityCareID, DateTime.Now.AddMonths(-1).Month, DateTime.Now.AddMonths(-1).Year), lstProfileImages = new LocalAuthorityCareListBLL().LocalAuthorityCareImagesGet(null, localAuthorityCareID, DateTime.Now.AddMonths(-1).Month, DateTime.Now.AddMonths(-1).Year) });
                        //model1.profileViewModel = profileViewModel;
                        //model1.lstIncidentReports = new IncidentReportBLL().PublishedGet(null, localAuthorityCareID);
                        //model1.weeklyReports = weeklyReport.LatestGet(localAuthorityCareID);
                        //if (model1.weeklyReports == null)
                        //{
                        //    model1.weeklyReports = new DAL.WeeklyReportsLatestCreatedGet_Result();
                        //}
                        //var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Views/Home/print.cshtml", model1);
                        //attachment =CommonExtensions.ConvertToPdf(html);
                        attachment = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.ProfilePage), childDetails.localAuthorityCareList.NewID, UserID: UserSession.userDetails.ID);
                    }
                    var serverdetails = mailServerDetails.Get();
                    var result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Child Profile", attachment: attachment);
                    new ActivityLogBLL().Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: childDetails.localAuthorityCareList.NewID);
                    return result;
                }
                return false;
            }
        }

        [HttpPost]
        [SessionAuthorize]
        public JsonResult DeleteExternalDocument(int ID, int ModuleID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                bool status = false;
                int result = 0;
                try
                {
                    result = localAuthorityCareListBll.ExternalDocumentDelete(ID, ModuleID, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        status = true;
                    }
                }
                catch (Exception ex)
                {

                }
                return Json(new { result = result, status = status }, JsonRequestBehavior.AllowGet);
            }
        }


        public async Task pdf(Guid LocalAuthorityCareID)
        {
            var baseUrl = "https://api.sejda.com/v2/html-pdf";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.TryAddWithoutValidation(
                    "Authorization", "Token: " + "api_3191ADC880284B82A572B90A975C03F8"
                );

                var json = new JObject();
                json.Add("url", "https://test.solariscareware.com/Home/PrintProfile?localAuthorityCareID=" + Convert.ToString(LocalAuthorityCareID));

                json.Add("viewportWidth", 1600);
                //json.Add("htmlCode", File.ReadAllText(@"c:\doc.html", Encoding.UTF8));
                byte[] fileContent = new byte[] { };
                var content = new StringContent(json.ToString(), Encoding.UTF8, "application/json");

                using (var res = await client.PostAsync(baseUrl, content))
                {
                    var statusCode = (int)res.StatusCode;

                    if (statusCode == 200)
                    {
                        var httpStream = await res.Content.ReadAsStreamAsync();
                        using (MemoryStream ms = new MemoryStream())
                        {
                            httpStream.CopyTo(ms);
                            fileContent = ms.ToArray();
                        }
                        var outputFilePath = Server.MapPath("~/Content/Images/ss.pdf");
                        using (var fileStream = System.IO.File.Create(outputFilePath))
                        using (var reader = new StreamReader(httpStream))
                        {
                            httpStream.CopyTo(fileStream);
                            fileStream.Flush();
                        }
                        // outputFilePath contains the PDF output
                    }
                    //else
                    //{
                    //    // retry, then handle error
                    //    throw new Exception("Unexpected response code: " + statusCode);
                    //}
                }
                int length = fileContent == null ? 0 : fileContent.Length;
                HttpContext.Response.ContentType = "application/pdf";
                HttpContext.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + "profile.pdf" + "\"");
                HttpContext.Response.AddHeader("Content-Length", Convert.ToString(length));
                HttpContext.Response.BinaryWrite(fileContent);
                HttpContext.Response.End();
            }
        }


        public ActionResult PrintPDF(Guid? localAuthorityCareID)
        {
            //if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString()))
            if (1 == 1)
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                    var monthlyReportsNewBLL = scope.Resolve<IMonthlyReportsNewBLL>();
                    var incidentReportBll = scope.Resolve<IIncidentReportBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                    var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                    var weeklyReport = scope.Resolve<IWeeklyReportBLL>();


                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (localAuthorityCareID.HasValue)
                    {
                        var model = localAuthorityCareListBll.View(localAuthorityCareID.Value);
                        if (model != null && model.localAuthorityCareList != null && model.localAuthorityCareList.IsEndedPlacement)
                            UserSession.Current.IsEndedPlacement = true;
                        model.lstMonthDetails = weeklyReport.MonthDetailsGet(model.localAuthorityCareList.NewID, 2018);
                        model.lstWeeklyReport = weeklyReport.Get(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, NewID: null, IsShowActivity: false).lstWeeklyReport;

                        ProfileViewModel profileViewModel = new ProfileViewModel();
                        profileViewModel.lstMonths.Add(new weeklymonths { month = DateTime.Now.Month, year = DateTime.Now.Year, lstWeeklyReport = weeklyReport.Get(null, model.localAuthorityCareList.NewID, DateTime.Now.Month, DateTime.Now.Year), lstProfileImages = new LocalAuthorityCareListBLL().LocalAuthorityCareImagesGet(null, model.localAuthorityCareList.ID, DateTime.Now.Month, DateTime.Now.Year) });
                        profileViewModel.lstMonths.Add(new weeklymonths { month = DateTime.Now.AddMonths(-1).Month, year = DateTime.Now.AddMonths(-1).Year, lstWeeklyReport = weeklyReport.Get(null, model.localAuthorityCareList.NewID, DateTime.Now.AddMonths(-1).Month, DateTime.Now.AddMonths(-1).Year), lstProfileImages = new LocalAuthorityCareListBLL().LocalAuthorityCareImagesGet(null, model.localAuthorityCareList.ID, DateTime.Now.AddMonths(-1).Month, DateTime.Now.AddMonths(-1).Year) });
                        model.profileViewModel = profileViewModel;
                        model.lstIncidentReports = incidentReportBll.PublishedGet(null, model.localAuthorityCareList.NewID);
                        model.weeklyReports = weeklyReport.LatestGet(model.localAuthorityCareList.NewID);
                        if (model.weeklyReports == null)
                        {
                            model.weeklyReports = new DAL.WeeklyReportsLatestCreatedGet_Result();
                        }
                        else if (model.weeklyReports.ID > 0)
                        {
                            model.lstWeeklyAttendanceScore = weeklyReport.WeeklyAttendanceScoreGet(model.localAuthorityCareList.NewID, model.weeklyReports.ID);
                        }
                        model.lstReportCount = localAuthorityCareListBll.LocalAuthorityCareListReportCountGet(model.localAuthorityCareList.NewID);
                        model.lstReportDocumentCount = localAuthorityCareListBll.LocalAuthorityCareDocumentDetailsGet(model.localAuthorityCareList.ID);
                        //setUserSession(model.localAuthorityCareList);

                        DateTime now = DateTime.Now;
                        var startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-1);
                        var endDate = startDate.AddMonths(1).AddDays(-1);

                        bool IsMonthReport = false;
                        var MonthReportSetting = lstSettingDetails.Get(enumSettingKeys.IsMonthlyReport.ToString()).FirstOrDefault();
                        if (MonthReportSetting != null && MonthReportSetting.Value == "True")
                            IsMonthReport = true;
                        if (IsMonthReport == true)
                            model.IsWeeklyReportMonthlyView = monthlyReportsNewBLL.GetDetails(null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstMonthlyReport.Count() >= 1 ? true : false;
                        else
                            model.IsWeeklyReportMonthlyView = weeklyReport.GetDetails(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstWeeklyReport.Count() >= 4 ? true : false;

                        //model.IsWeeklyReportMonthlyView = true;
                        if (model.IsWeeklyReportMonthlyView == true)
                        {
                            model.weeklyReportMonthlyView = weeklyReport.Get(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, startDate, endDate);
                            model.MonthlyViewStartDate = startDate;
                            model.MonthlyViewEndDate = endDate;
                        }


                        startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-3);
                        endDate = startDate.AddMonths(3).AddDays(-1);
                        if (IsMonthReport == true)
                            model.IsWeeklyReportQuerterView = monthlyReportsNewBLL.GetDetails(null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstMonthlyReport.Count() >= 3 ? true : false;
                        else
                            model.IsWeeklyReportQuerterView = weeklyReport.GetDetails(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstWeeklyReport.Count() >= 12 ? true : false;
                        //model.IsWeeklyReportQuerterView = true;
                        if (model.IsWeeklyReportQuerterView == true)
                        {
                            model.weeklyReportQuerterView = weeklyReport.Get(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, startDate, endDate);
                            model.QuarterViewStartDate = startDate;
                            model.QuarterViewEndDate = endDate;
                        }
                        startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-6);
                        endDate = startDate.AddMonths(6).AddDays(-1);
                        if (IsMonthReport == true)
                            model.IsWeeklyReportHalfYearlyView = monthlyReportsNewBLL.GetDetails(null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstMonthlyReport.Count() >= 6 ? true : false;
                        else
                            model.IsWeeklyReportHalfYearlyView = weeklyReport.GetDetails(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstWeeklyReport.Count() >= 24 ? true : false;
                        //model.IsWeeklyReportHalfYearlyView = true;
                        if (model.IsWeeklyReportHalfYearlyView == true)
                        {
                            model.weeklyReportHalfYearlyView = weeklyReport.Get(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, startDate, endDate);
                            model.HalfYearlyViewStartDate = startDate;
                            model.HalfYearlyViewEndDate = endDate;
                        }
                        startDate = new DateTime(now.Year, now.Month, 1).AddMonths(-12);
                        endDate = startDate.AddMonths(12).AddDays(-1);
                        if (IsMonthReport == true)
                            model.IsWeeklyReportYearlyView = monthlyReportsNewBLL.GetDetails(null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstMonthlyReport.Count() >= 12 ? true : false;
                        else
                            model.IsWeeklyReportYearlyView = weeklyReport.GetDetails(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, FromDate: startDate, ToDate: endDate).lstWeeklyReport.Count() >= 48 ? true : false;
                        //model.IsWeeklyReportYearlyView = true;
                        if (model.IsWeeklyReportYearlyView == true)
                        {
                            model.weeklyReportYearlyView = weeklyReport.Get(UserSession.userDetails.ID, null, model.localAuthorityCareList.NewID, startDate, endDate);
                            model.YearlyViewStartDate = startDate;
                            model.YearlyViewEndDate = endDate;
                        }
                        model.lstProgressionTargets = progressionTargets.Get(localAuthorityCareID.Value);
                        var appointments = appointmentsBLL.Get(UserSession.userDetails.ID, null, localAuthorityCareID, date: DateTime.Now, IsShowActivity: false);
                        if (appointments != null && appointments.Where(c => c.Type == 1).Count() > 0)
                        {
                            model.IsCurrentAppointments = true;
                            model.CurrentAppointmentID = appointments.Where(c => c.Type == 1).FirstOrDefault().ID;
                        }
                        Session["FromProfilePage"] = true;
                        return View("~/Views/Home/ViewProfile.cshtml", model);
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
        public JsonResult EndPlacement(Guid ID, bool IsPlacement)
        {

            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();
                bool status = false;
                string message = "";
                int result = 0;
                try
                {
                    result = localAuthorityCareListBll.EndPlacement(ID, UserSession.userDetails.ID, IsPlacement);
                    if (result > 0)
                    {
                        status = true;
                        TempData["SuccessMsg"] = "Child profile placement updated successfully!";
                    }
                }
                catch (Exception ex)
                {
                    status = false;
                    message = ex.Message;
                }
                return Json(new { result = result, status = status, message = message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult DownloadFile(int ID, Guid LocalAuthorityCareID, string FileName, int ModuleID)
        {
            string filepath = AppDomain.CurrentDomain.BaseDirectory + FileName;
            byte[] filedata = System.IO.File.ReadAllBytes(filepath);
            string contentType = MimeMapping.GetMimeMapping(filepath);

            var cd = new System.Net.Mime.ContentDisposition
            {
                FileName = FileName,
                Inline = true,
            };
            Response.AppendHeader("Content-Disposition", cd.ToString());
            new ActivityLogBLL().Add(ModuleID, Convert.ToInt32(Activities.DownloadedExternalDocument), UserSession.userDetails.ID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
            return File(filedata, contentType);
        }
    }
}