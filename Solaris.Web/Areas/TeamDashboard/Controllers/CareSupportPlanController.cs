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
    public class CareSupportPlanController : Controller
    {
        private int ModuleID = 5;
        // GET: TeamDashboard/CareSupportPlan

        [SessionAuthorize]
        public ActionResult List(Guid LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var careSupportPlanBLL = scope.Resolve<ICareSupportPlanBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))
                {
                    List<CareSupportPlanGet_Result> model = new List<CareSupportPlanGet_Result>();
                    ViewBag.LocalAuhorityCareID = LocalAuthorityCareID;
                    model = careSupportPlanBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID);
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
        public ActionResult Add(Guid? LocalAuthorityCareID, string viewType, int? ID, bool IsProfilePage = false)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var appointmentsBLL = scope.Resolve<IAppointmentsBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var careSupportPlanBLL = scope.Resolve<ICareSupportPlanBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                var weeklyReport = scope.Resolve<IWeeklyReportBLL>();

                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new CareSupportPlanAddModel();
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        var progressionTargetDetails =  progressionTargets.Get(LocalAuthorityCareID.Value);
                        //if (model.CareSupportPlanDetails != null && model.CareSupportPlanDetails.ID > 0)
                        if (ID.HasValue)
                        {
                            model.CareSupportPlanDetails = careSupportPlanBLL.Get(UserSession.userDetails.ID, ID.Value, LocalAuthorityCareID).FirstOrDefault();
                            if (string.IsNullOrEmpty(model.CareSupportPlanDetails.FullName))
                                model.CareSupportPlanDetails.FullName = UserSession.userDetails.FullName;
                            if (!model.CareSupportPlanDetails.CreatedDate.HasValue)
                                model.CareSupportPlanDetails.CreatedDate = DateTime.Now;
                            if ((viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) //ChiragRathod
                            {
                                model.lstTargetDetails = careSupportPlanBLL.GetTargetDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID, LocalAuthorityCareID);
                                model.lstEducationEntrollment = careSupportPlanBLL.GetEducationEntrollemntDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID);
                                model.lstHealthRegistration = careSupportPlanBLL.GetHealthRegistrationDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID);
                                model.IsTargetExist = true;
                                //if (progressionTargetDetails.Count() > 0)
                                //{
                                //    model.IsTargetExist = true;
                                //}
                                //else
                                //{
                                //    model.IsTargetExist = false;
                                //}
                                model.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod
                            }
                            else
                            {
                                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        else
                        {
                            if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                            {
                                model.CareSupportPlanDetails = new DAL.CareSupportPlanGet_Result();
                                var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                                if (localAuthorityDetails != null)
                                {
                                    model.CareSupportPlanDetails.NameOfChild = localAuthorityDetails.Name;
                                    model.CareSupportPlanDetails.PlacementDate = localAuthorityDetails.PlacementStartDate.HasValue ? localAuthorityDetails.PlacementStartDate.Value : DateTime.Now;
                                }
                                model.CareSupportPlanDetails.PlanDate = DateTime.Now;
                                model.CareSupportPlanDetails.FullName = UserSession.userDetails.FullName;
                                model.CareSupportPlanDetails.CreatedDate = DateTime.Now;
                                if (model.localAuthorityDetails.PlacementStartDate.HasValue)
                                    model.CareSupportPlanDetails.PlacementDate = model.localAuthorityDetails.PlacementStartDate.Value;
                                model.CareSupportPlanDetails.PlanCreatedBy = UserSession.userDetails.FullName;
                                //if (progressionTargetDetails.Count() > 0)
                                if (model == null)
                                {
                                    //var targetDetails = new progressionTargets.ProgressionTargetTypesGet(LocalAuthorityCareID);
                                    progressionTargetDetails.ForEach(c =>
                                    {
                                        model.lstTargetDetails.Add(new DAL.CareSupportPlanTargetDetailsGet_Result { ProgressionTargetsTypeID = c.TypeID, Name = c.Name, ScoreAtPlacement = c.ScoreAtPlacement, ThreeMonthTarget = c.ThreeMonthTarget });
                                    });
                                    model.IsTargetExist = true;
                                }
                                else
                                {
                                    var targetDetails = progressionTargets.ProgressionTargetTypesGet(null);
                                    targetDetails.ForEach(c =>
                                    {
                                        model.lstTargetDetails.Add(new DAL.CareSupportPlanTargetDetailsGet_Result { ProgressionTargetsTypeID = c.ID, Name = c.Name });
                                    });
                                    model.IsTargetExist = true;
                                }

                            }
                            else
                            {
                                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        model.LocalAthorityCareID = LocalAuthorityCareID;
                        //model.CareSupportPlanDetails.PlacementDate = model.CareSupportPlanDetails.PlanDate = DateTime.Now;
                        model.type = viewType;
                        if (model.lstEducationEntrollment == null || model.lstEducationEntrollment.Count() == 0)
                        {
                            model.lstEducationEntrollment.Add(new DAL.CareSupportPlanEducationEntrollmentGet_Result { AppointmentDate = DateTime.Now });
                        }
                        if (model.lstHealthRegistration == null || model.lstHealthRegistration.Count() == 0)
                        {
                            model.lstHealthRegistration.Add(new DAL.CareSupportPlanHealthRegistrationGet_Result { AppointmentDate = DateTime.Now });
                        }
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Completed", Value = "1" });
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Scheduled", Value = "2" });
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Rescheduled", Value = "3" });

                        model.lstAppointmentType.Add(new NameValuePair { Name = "Dental", Value = "1" });
                        model.lstAppointmentType.Add(new NameValuePair { Name = "Optician", Value = "2" });
                        model.lstAppointmentType.Add(new NameValuePair { Name = "GP Registration", Value = "3" });

                        model.CSPSDetails = new CSPSViewModel();
                        model.CSPSDetails.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        model.CSPSDetails.lstProgressionTargets = new ProgressionTargetsBLL().Get(LocalAuthorityCareID.Value);
                        model.CSPSDetails.weeklyReports = weeklyReport.LatestGet(LocalAuthorityCareID);
                        if (model.CSPSDetails.weeklyReports == null)
                        {
                            model.CSPSDetails.weeklyReports = new DAL.WeeklyReportsLatestCreatedGet_Result();
                        }
                        var AppointmentList = appointmentsBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID.Value, IsShowActivity: false);
                        if (AppointmentList != null && AppointmentList.Any(c => c.Type == 2 || c.Type == 4))
                            model.CSPSDetails.AppointmentScore = Convert.ToDecimal(AppointmentList.Where(c => c.Type == 2).Count()) / Convert.ToDecimal(AppointmentList.Where(c => c.Type == 2 || c.Type == 4).Count()) * 10;



                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 5).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        model.CareSupportPlanDetails.NameOfChild = UserSession.Current.Name;
                        if (UserSession.userDetails.IsGuestUser == true && viewType == "view" && (model.CareSupportPlanDetails.IsPublish == null || model.CareSupportPlanDetails.IsPublish == false))
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            return RedirectToAction("List", "CareSupportPlan", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
                        }
                        else if (UserSession.FromProfilePage == true && viewType == "view" && (model.CareSupportPlanDetails.IsPublish == null || model.CareSupportPlanDetails.IsPublish == false))
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            return RedirectToAction("List", "CareSupportPlan", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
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
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        [SessionAuthorize]
        public ActionResult print(Guid? LocalAuthorityCareID, string viewType, int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var careSupportPlanBLL = scope.Resolve<ICareSupportPlanBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();

                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var data = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                        setUserSession(data);

                        var model = new CareSupportPlanAddModel();
                        model.CareSupportPlanDetails = careSupportPlanBLL.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                        var progressionTargetDetails = progressionTargets.Get(LocalAuthorityCareID.Value);
                        if (model.CareSupportPlanDetails != null && model.CareSupportPlanDetails.ID > 0)
                        {
                            //if ((viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString())) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString()))
                            {
                                model.lstTargetDetails = careSupportPlanBLL.GetTargetDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID, LocalAuthorityCareID);
                                model.lstEducationEntrollment = careSupportPlanBLL.GetEducationEntrollemntDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID);
                                model.lstHealthRegistration = careSupportPlanBLL.GetHealthRegistrationDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID);
                                if (progressionTargetDetails.Count() > 0)
                                {
                                    model.IsTargetExist = true;
                                }
                                else
                                {
                                    model.IsTargetExist = false;
                                }

                                model.type = viewType;
                            }
                            //else
                            //{
                            //    return RedirectToAction("Index", "Home", new { area = "" });
                            //}
                        }
                        else
                        {
                            //if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString()))
                            {
                                model.CareSupportPlanDetails = new DAL.CareSupportPlanGet_Result();
                                var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                                if (localAuthorityDetails != null)
                                {
                                    model.CareSupportPlanDetails.NameOfChild = localAuthorityDetails.Name;
                                    model.CareSupportPlanDetails.PlanDate = localAuthorityDetails.DateOfBirth.HasValue ? localAuthorityDetails.DateOfBirth.Value : DateTime.Now;
                                    model.CareSupportPlanDetails.PlacementDate = localAuthorityDetails.PlacementStartDate.HasValue ? localAuthorityDetails.PlacementStartDate.Value : DateTime.Now;
                                }
                                if (progressionTargetDetails.Count() > 0)
                                {
                                    //var targetDetails = progressionTargets.ProgressionTargetTypesGet(LocalAuthorityCareID);
                                    progressionTargetDetails.ForEach(c =>
                                    {
                                        model.lstTargetDetails.Add(new DAL.CareSupportPlanTargetDetailsGet_Result { ProgressionTargetsTypeID = c.TypeID, Name = c.Name, ScoreAtPlacement = c.ScoreAtPlacement, ThreeMonthTarget = c.ThreeMonthTarget });
                                    });
                                    model.IsTargetExist = true;
                                }
                                else
                                {
                                    var targetDetails = progressionTargets.ProgressionTargetTypesGet(null);
                                    targetDetails.ForEach(c =>
                                    {
                                        model.lstTargetDetails.Add(new DAL.CareSupportPlanTargetDetailsGet_Result { ProgressionTargetsTypeID = c.ID, Name = c.Name });
                                    });
                                    model.IsTargetExist = false;
                                }
                            }
                            //else
                            //{
                            //    return RedirectToAction("Index", "Home", new { area = "" });
                            //}
                        }
                        model.LocalAthorityCareID = LocalAuthorityCareID;
                        //model.CareSupportPlanDetails.PlacementDate = model.CareSupportPlanDetails.PlanDate = DateTime.Now;
                        model.type = viewType;
                        if (model.lstEducationEntrollment == null || model.lstEducationEntrollment.Count() == 0)
                        {
                            model.lstEducationEntrollment.Add(new DAL.CareSupportPlanEducationEntrollmentGet_Result { AppointmentDate = DateTime.Now });
                        }
                        if (model.lstHealthRegistration == null || model.lstHealthRegistration.Count() == 0)
                        {
                            model.lstHealthRegistration.Add(new DAL.CareSupportPlanHealthRegistrationGet_Result { AppointmentDate = DateTime.Now });
                        }
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Completed", Value = "1" });
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Scheduled", Value = "2" });
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Rescheduled", Value = "3" });

                        model.lstAppointmentType.Add(new NameValuePair { Name = "Dental", Value = "1" });
                        model.lstAppointmentType.Add(new NameValuePair { Name = "Optician", Value = "2" });
                        model.lstAppointmentType.Add(new NameValuePair { Name = "GP Registration", Value = "3" });

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 5).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        model.CareSupportPlanDetails.NameOfChild = UserSession.Current.Name;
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
        public ActionResult ViewReport(Guid? LocalAuthorityCareID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var careSupportPlanBLL = scope.Resolve<ICareSupportPlanBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();

                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new CareSupportPlanAddModel();
                        model.CareSupportPlanDetails = careSupportPlanBLL.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID).FirstOrDefault();
                        var progressionTargetDetails = progressionTargets.Get(LocalAuthorityCareID.Value);
                        if (model.CareSupportPlanDetails != null && model.CareSupportPlanDetails.ID > 0)
                        {
                            if ((viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) //ChiragRathod
                            {
                                model.lstTargetDetails = careSupportPlanBLL.GetTargetDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID, LocalAuthorityCareID);
                                model.lstEducationEntrollment = careSupportPlanBLL.GetEducationEntrollemntDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID);
                                model.lstHealthRegistration = careSupportPlanBLL.GetHealthRegistrationDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID);
                                if (progressionTargetDetails.Count() > 0)
                                {
                                    model.IsTargetExist = true;
                                }
                                else
                                {
                                    model.IsTargetExist = false;
                                }

                                model.type = viewType;
                            }
                            else
                            {
                                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        else
                        {
                            if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                            {
                                model.CareSupportPlanDetails = new DAL.CareSupportPlanGet_Result();
                                var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                                if (localAuthorityDetails != null)
                                {
                                    model.CareSupportPlanDetails.NameOfChild = localAuthorityDetails.Name;
                                    model.CareSupportPlanDetails.PlanDate = localAuthorityDetails.DateOfBirth.HasValue ? localAuthorityDetails.DateOfBirth.Value : DateTime.Now;
                                    model.CareSupportPlanDetails.PlacementDate = localAuthorityDetails.PlacementStartDate.HasValue ? localAuthorityDetails.PlacementStartDate.Value : DateTime.Now;
                                }
                                if (progressionTargetDetails.Count() > 0)
                                {
                                    //var targetDetails = new progressionTargets.ProgressionTargetTypesGet(LocalAuthorityCareID);
                                    progressionTargetDetails.ForEach(c =>
                                    {
                                        model.lstTargetDetails.Add(new DAL.CareSupportPlanTargetDetailsGet_Result { ProgressionTargetsTypeID = c.TypeID, Name = c.Name, ScoreAtPlacement = c.ScoreAtPlacement, ThreeMonthTarget = c.ThreeMonthTarget });
                                    });
                                    model.IsTargetExist = true;
                                }
                                else
                                {
                                    var targetDetails = progressionTargets.ProgressionTargetTypesGet(null);
                                    targetDetails.ForEach(c =>
                                    {
                                        model.lstTargetDetails.Add(new DAL.CareSupportPlanTargetDetailsGet_Result { ProgressionTargetsTypeID = c.ID, Name = c.Name });
                                    });
                                    model.IsTargetExist = false;
                                }
                            }
                            else
                            {
                                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                        }
                        model.LocalAthorityCareID = LocalAuthorityCareID;
                        //model.CareSupportPlanDetails.PlacementDate = model.CareSupportPlanDetails.PlanDate = DateTime.Now;
                        model.type = viewType;
                        if (model.lstEducationEntrollment == null || model.lstEducationEntrollment.Count() == 0)
                        {
                            model.lstEducationEntrollment.Add(new DAL.CareSupportPlanEducationEntrollmentGet_Result { AppointmentDate = DateTime.Now });
                        }
                        if (model.lstHealthRegistration == null || model.lstHealthRegistration.Count() == 0)
                        {
                            model.lstHealthRegistration.Add(new DAL.CareSupportPlanHealthRegistrationGet_Result { AppointmentDate = DateTime.Now });
                        }
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Completed", Value = "1" });
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Scheduled", Value = "2" });
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Rescheduled", Value = "3" });

                        model.lstAppointmentType.Add(new NameValuePair { Name = "Dental", Value = "1" });
                        model.lstAppointmentType.Add(new NameValuePair { Name = "Optician", Value = "2" });
                        model.lstAppointmentType.Add(new NameValuePair { Name = "GP Registration", Value = "3" });

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 5).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        model.CareSupportPlanDetails.NameOfChild = UserSession.Current.Name;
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
        //[SessionAuthorize]
        public ActionResult Add(CareSupportPlanAddModel model)
        {
            string message = "";
            bool status = false;
            int result = 0;
            //var model = new CareSupportPlanAddModel();
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var careSupportPlanBLL = scope.Resolve<ICareSupportPlanBLL>();
                    model.CareSupportPlanDetails.LocalAuthorityCareID = model.LocalAthorityCareID.Value;
                    if (model.lstTargetDetails != null && model.lstTargetDetails.Any())
                    {
                        foreach (var details in model.lstTargetDetails)
                        {
                            if (!details.ThreeMonthTarget.HasValue)
                                details.ThreeMonthTarget = 0;
                            if (!details.ScoreAtPlacement.HasValue)
                                details.ScoreAtPlacement = 0;
                        }
                    }
                    result = careSupportPlanBLL.AddUpdate(model, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        status = true;
                        //return RedirectToAction("List", new { LocalAuthorityCareID = model.LocalAthorityCareID });
                    }
                }
            }
            catch (Exception ex)
            {
                status = false;
                message = ex.Message;
            }
            return Json(new { status = true, message = message, id = result });
        }

        [SessionAuthorize]
        public JsonResult AddInfo(CareSupportPlanAddModel model)
        {
            //var model = new CareSupportPlanAddModel();
            var result = 0;
            string message = "";
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var careSupportPlanBLL = scope.Resolve<ICareSupportPlanBLL>();
                    result = careSupportPlanBLL.AddtionalInformationAdd(model);
                    message = Resources.Resources.InformationAddedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return Json(new { data = result, message = message });
        }


        [HttpPost]
        [SessionAuthorize]
        public async Task<bool> SendReport(EmailSendModel model, List<EmailSendModel> ModelList = null)
        {
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var careSupportPlanBLL = scope.Resolve<ICareSupportPlanBLL>();
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                    var activityLog = scope.Resolve<IActivityLogBLL>();
                    var mailServerDetails = scope.Resolve<IMailServerDetailsBLL>();

                    Guid? LocalAuthortyCareID = null;
                    var result = false;
                    var emailtemple = emailTemplateBLL.Get(null, 7).FirstOrDefault();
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
                            //byte[] attachment = null;

                            if (1 == 1)
                            {
                                var CareSupportPlanDetails = careSupportPlanBLL.Get(UserSession.userDetails.ID, data.ID, null).FirstOrDefault();
                                if (CareSupportPlanDetails == null)
                                    CareSupportPlanDetails = new DAL.CareSupportPlanGet_Result() { LocalAuthorityCareID = data.LocalAuthorityCareID, PlanDate = DateTime.Now };

                                body = body.Replace("{InitialCarePlan}", CareSupportPlanDetails.InitialCarePlan);
                                body = body.Replace("{UpdatedCarePlan}", CareSupportPlanDetails.UpdatedCarePlan);
                                body = body.Replace("{NameOfChild}", UserSession.Current.Name);
                                body = body.Replace("{PlanCreatedBy}", CareSupportPlanDetails.PlanCreatedBy);
                                body = body.Replace("{PlanDate}", CareSupportPlanDetails.PlanDate.ToString("d"));
                                body = body.Replace("{PlacementDate}", CareSupportPlanDetails.PlacementDate.ToString("d"));
                                body = body.Replace("{PossibleLengthOfPlacement}", CareSupportPlanDetails.PossibleLengthOfPlacement);
                                body = body.Replace("{InformationAboutChild}", CareSupportPlanDetails.InformationAboutChild);
                                body = body.Replace("{AdditionalInformation}", CareSupportPlanDetails.AdditionalInformation);
                                //body = body.Replace("{IsInitital1}", CareSupportPlanDetails.IsInitital1.ToString());
                                //body = body.Replace("{IsInitital2}", CareSupportPlanDetails.IsInitital2.ToString());
                                //body = body.Replace("{IsInitital3}", CareSupportPlanDetails.IsInitital3.ToString());
                                //body = body.Replace("{IsUpdated1}", CareSupportPlanDetails.IsUpdated1.ToString());
                                //body = body.Replace("{IsUpdated2}", CareSupportPlanDetails.IsUpdated2.ToString());
                                //body = body.Replace("{IsUpdated3}", CareSupportPlanDetails.IsUpdated3.ToString());
                                body = body.Replace("{PlacementOverview}", CareSupportPlanDetails.PlacementOverview);
                                body = body.Replace("{IsPublish}", CareSupportPlanDetails.IsPublish.HasValue ? CareSupportPlanDetails.IsPublish.Value.ToString() : "");
                                body = body.Replace("{ReportDueDate}", CareSupportPlanDetails.ReportDueDate.HasValue ? CareSupportPlanDetails.ReportDueDate.Value.ToString("d") : "");


                                string url = "";
                                if (CareSupportPlanDetails.ID == 0)
                                {
                                    subject = "Care Support Template";
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", @ID = CareSupportPlanDetails.ID, LocalAuthorityCareID = CareSupportPlanDetails.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.CareSupportPlan) });
                                }
                                else
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "CareSupportPlan", new { area = "TeamDashboard", LocalAuthorityCareID = CareSupportPlanDetails.LocalAuthorityCareID, viewType = "view", ID = CareSupportPlanDetails.ID });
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

                                //var progressionTargetDetails = new progressionTargets.Get(model.ID);
                                var progressionTargetDetails = careSupportPlanBLL.GetTargetDetails(UserSession.userDetails.ID, CareSupportPlanDetails.ID, CareSupportPlanDetails.LocalAuthorityCareID);
                                if (progressionTargetDetails == null)
                                {
                                    progressionTargetDetails = new List<DAL.CareSupportPlanTargetDetailsGet_Result>();
                                }

                                foreach (var targets in progressionTargetDetails)
                                {
                                    if (targets.ProgressionTargetsTypeID == 1)
                                    {
                                        body = body.Replace("{PersonalHygieneDescription}", targets.Description);
                                        body = body.Replace("{PersonalHygieneScoreOutOf10}", targets.ScoreAtPlacement.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                        body = body.Replace("{PersonalHygieneScoreNextThreeMonth}", targets.ThreeMonthTarget.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                    }
                                    else if (targets.ProgressionTargetsTypeID == 2)
                                    {
                                        body = body.Replace("{CookingBudgetingDescription}", targets.Description);
                                        body = body.Replace("{CookingBudgetingScoreOutOf10}", targets.ScoreAtPlacement.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                        body = body.Replace("{CookingBudgetingScoreNextThreeMonth}", targets.ThreeMonthTarget.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                    }
                                    else if (targets.ProgressionTargetsTypeID == 3)
                                    {
                                        body = body.Replace("{EmotionalWellbeingDescription}", targets.Description);
                                        body = body.Replace("{EmotionalWellbeingScoreOutOf10}", targets.ScoreAtPlacement.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                        body = body.Replace("{EmotionalWellbeingNextThreeMonth}", targets.ThreeMonthTarget.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                    }
                                    else if (targets.ProgressionTargetsTypeID == 4)
                                    {
                                        body = body.Replace("{SocialInteractionDescription}", targets.Description);
                                        body = body.Replace("{SocialInteractionScoreOutOf10}", targets.ScoreAtPlacement.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                        body = body.Replace("{SocialInteractionScoreNextThreeMonth}", targets.ThreeMonthTarget.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                    }
                                    else if (targets.ProgressionTargetsTypeID == 5)
                                    {
                                        body = body.Replace("{PhysicalHealthDescription}", targets.Description);
                                        body = body.Replace("{PhysicalHealthScoreOutOf10}", targets.ScoreAtPlacement.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                        body = body.Replace("{PhysicalHealthScoreNextThreeMonth}", targets.ThreeMonthTarget.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                    }
                                    else if (targets.ProgressionTargetsTypeID == 6)
                                    {
                                        body = body.Replace("{EmploymentDescription}", targets.Description);
                                        body = body.Replace("{EmploymentScoreOutOf10}", targets.ScoreAtPlacement.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                        body = body.Replace("{EmploymentScoreNextThreeMonth}", targets.ThreeMonthTarget.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                    }
                                    else if (targets.ProgressionTargetsTypeID == 7)
                                    {
                                        body = body.Replace("{KnowledgeOfLocalResourcesDescription}", targets.Description);
                                        body = body.Replace("{KnowledgeOfLocalResourcesScoreOutOf10}", targets.ScoreAtPlacement.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                        body = body.Replace("{KnowledgeOfLocalResourcesScoreNextThre}", targets.ThreeMonthTarget.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                    }
                                    else if (targets.ProgressionTargetsTypeID == 8)
                                    {
                                        body = body.Replace("{EducationTrainingDescription}", targets.Description);
                                        body = body.Replace("{EducationTrainingScoreOutOf10}", targets.ScoreAtPlacement.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                        body = body.Replace("{EducationTrainingScoreNextThreeMonth}", targets.ThreeMonthTarget.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                    }
                                    else if (targets.ProgressionTargetsTypeID == 9)
                                    {
                                        body = body.Replace("{EducatonTrainingAttendanceDescription}", targets.Description);
                                        body = body.Replace("{EducatonTrainingAttendanceScoreOutOf10}", targets.ScoreAtPlacement.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                        body = body.Replace("{EducatonTrainingAttendanceScoreNextThreeMonth}", targets.ThreeMonthTarget.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                    }
                                    else if (targets.ProgressionTargetsTypeID == 10)
                                    {
                                        body = body.Replace("{AppointmentAttendanceDescription}", targets.Description);
                                        body = body.Replace("{AppointmentAttendanceScoreOutOf10}", targets.ScoreAtPlacement.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                        body = body.Replace("{AppointmentAttendanceScoreNextThreeMonth}", targets.ThreeMonthTarget.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                    }
                                    else if (targets.ProgressionTargetsTypeID == 11)
                                    {
                                        body = body.Replace("{CoOperationAndCompilanceDescription}", targets.Description);
                                        body = body.Replace("{CoOperationAndCompilanceScoreOutOf10}", targets.ScoreAtPlacement.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                        body = body.Replace("{CoOperationAndCompilanceScoreNextThreeMonth}", targets.ThreeMonthTarget.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                    }
                                    else if (targets.ProgressionTargetsTypeID == 12)
                                    {
                                        body = body.Replace("{GenenralBudgetingDescription}", targets.Description);
                                        body = body.Replace("{GenenralBudgetingScoreOutOf10}", targets.ScoreAtPlacement.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                        body = body.Replace("{GenenralBudgetingScoreNextThreeMonth}", targets.ThreeMonthTarget.HasValue ? targets.ScoreAtPlacement.Value.ToString() : "");
                                    }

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
                                    MultipleContent += "<b style='color:red'>Date : </b> " + CareSupportPlanDetails.PlanDate.ToString("d") + "<br />";
                                    MultipleContent += url + "<br /><br />";
                                }
                                body = body.Replace("{ChildName}", localAuthority.Name);
                                body = body.Replace("{CompanyName}", UserSession.ClientName);
                                subject = subject.Replace("{ChildName}", UserSession.Current.Name);
                                MultipleDate += CareSupportPlanDetails.PlanDate.ToString("d") + ",";
                                LocalAuthortyCareID = localAuthority.NewID;
                                attachment.Add(new MultipleAttachment()
                                {
                                    AttachmentFile = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.CareSupportPlan), CareSupportPlanDetails.LocalAuthorityCareID, NewID: CareSupportPlanDetails.ID, UserID: UserSession.userDetails.ID),
                                    FileName = CareSupportPlanDetails.PlanDate.ToString("d") + ".pdf"
                                });
                                LocalAuthortyCareID = CareSupportPlanDetails.LocalAuthorityCareID;
                            }

                        }
                        if (body.Contains("{Dates}"))
                        {
                            body = body.Replace("{Dates}", MultipleContent);
                        }
                        subject = subject.Replace("{Dates}", MultipleDate);
                        var serverdetails = mailServerDetails.Get();
                        result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "Care Support Plans", _attachments: attachment);
                        activityLog.Add(ModuleID, Convert.ToInt32(Activities.Email), UserSession.userDetails.ID, "", "", to, subject, LocalAuthorityCareID: LocalAuthortyCareID);
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return false;
        }

        [SessionAuthorize]
        public ActionResult Delete(int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var careSupportPlanBLL = scope.Resolve<ICareSupportPlanBLL>();
                var result = careSupportPlanBLL.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
                if (result > 0)
                {
                    TempData["SuccessMsg"] = "Report deleted successfully!";
                }
                return Content(result.ToString());
            }
        }

        [SessionAuthorize]
        public ActionResult DownloadFile(Guid? LocalAuthorityCareID, int ID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var careSupportPlanBLL = scope.Resolve<ICareSupportPlanBLL>();
                var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();
                var model = new CareSupportPlanAddModel();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {

                        if (ID > 0)
                            model.CareSupportPlanDetails = careSupportPlanBLL.Get(UserSession.userDetails.ID, ID, LocalAuthorityCareID).FirstOrDefault();
                        var progressionTargetDetails = progressionTargets.Get(LocalAuthorityCareID.Value);
                        if (model.CareSupportPlanDetails != null && model.CareSupportPlanDetails.ID > 0)
                        {
                            //if ((viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString())) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString()))
                            {
                                model.lstTargetDetails = careSupportPlanBLL.GetTargetDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID, LocalAuthorityCareID);
                                model.lstEducationEntrollment = careSupportPlanBLL.GetEducationEntrollemntDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID);
                                model.lstHealthRegistration = careSupportPlanBLL.GetHealthRegistrationDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID);
                                if (progressionTargetDetails.Count() > 0)
                                {
                                    model.IsTargetExist = true;
                                }
                                else
                                {
                                    model.IsTargetExist = false;
                                }
                            }
                            //else
                            //{
                            //    return RedirectToAction("Index", "Home", new { area = "" });
                            //}
                        }
                        else
                            model.CareSupportPlanDetails = new CareSupportPlanGet_Result();

                        model.LocalAthorityCareID = LocalAuthorityCareID;

                        if (model.lstEducationEntrollment == null || model.lstEducationEntrollment.Count() == 0)
                        {
                            model.lstEducationEntrollment.Add(new DAL.CareSupportPlanEducationEntrollmentGet_Result { AppointmentDate = DateTime.Now });
                        }
                        if (model.lstHealthRegistration == null || model.lstHealthRegistration.Count() == 0)
                        {
                            model.lstHealthRegistration.Add(new DAL.CareSupportPlanHealthRegistrationGet_Result { AppointmentDate = DateTime.Now });
                        }
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Completed", Value = "1" });
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Scheduled", Value = "2" });
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Rescheduled", Value = "3" });

                        model.lstAppointmentType.Add(new NameValuePair { Name = "Dental", Value = "1" });
                        model.lstAppointmentType.Add(new NameValuePair { Name = "Optician", Value = "2" });
                        model.lstAppointmentType.Add(new NameValuePair { Name = "GP Registration", Value = "3" });



                    }
                }
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/CareSupportPlan/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "CareSupportPlan.pdf");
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
            //Session["__LocalAuthority__"] = userSession;
        }

        public ActionResult PrintPDF(Guid? LocalAuthorityCareID, string viewType, int? ID, bool IsProfilePage = false)
        {
            //if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
            if (1 == 1)
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var careSupportPlanBLL = scope.Resolve<ICareSupportPlanBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();

                    var progressionTargets = scope.Resolve<IProgressionTargetsBLL>();


                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new CareSupportPlanAddModel();
                        model.localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        if (model != null && model.localAuthorityDetails != null && model.localAuthorityDetails.IsEndedPlacement)
                            UserSession.Current.IsEndedPlacement = true;
                        var progressionTargetDetails = progressionTargets.Get(LocalAuthorityCareID.Value);
                        //if (model.CareSupportPlanDetails != null && model.CareSupportPlanDetails.ID > 0)
                        if (ID.HasValue && ID > 0)
                        {
                            model.CareSupportPlanDetails = careSupportPlanBLL.Get(UserSession.userDetails.ID, ID.Value, LocalAuthorityCareID).FirstOrDefault();
                            //if ((viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID)) //ChiragRathod
                            if (1 == 1)
                            {
                                model.lstTargetDetails = careSupportPlanBLL.GetTargetDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID, LocalAuthorityCareID);
                                model.lstEducationEntrollment = careSupportPlanBLL.GetEducationEntrollemntDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID);
                                model.lstHealthRegistration = careSupportPlanBLL.GetHealthRegistrationDetails(UserSession.userDetails.ID, model.CareSupportPlanDetails.ID);
                                model.IsTargetExist = true;
                                //if (progressionTargetDetails.Count() > 0)
                                //{
                                //    model.IsTargetExist = true;
                                //}
                                //else
                                //{
                                //    model.IsTargetExist = false;
                                //}
                                //model.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod
                            }
                            else
                            {
                                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                            model.type = viewType;
                        }
                        else
                        {
                            //if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                            if (1 == 1)
                            {
                                model.CareSupportPlanDetails = new DAL.CareSupportPlanGet_Result();
                                var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID).FirstOrDefault();
                                if (localAuthorityDetails != null)
                                {
                                    model.CareSupportPlanDetails.NameOfChild = localAuthorityDetails.Name;
                                    model.CareSupportPlanDetails.PlanDate = localAuthorityDetails.DateOfBirth.HasValue ? localAuthorityDetails.DateOfBirth.Value : DateTime.Now;
                                    model.CareSupportPlanDetails.PlacementDate = localAuthorityDetails.PlacementStartDate.HasValue ? localAuthorityDetails.PlacementStartDate.Value : DateTime.Now;
                                }
                                //if (progressionTargetDetails.Count() > 0)
                                if (model == null)
                                {
                                    //var targetDetails = new progressionTargets.ProgressionTargetTypesGet(LocalAuthorityCareID);
                                    progressionTargetDetails.ForEach(c =>
                                    {
                                        model.lstTargetDetails.Add(new DAL.CareSupportPlanTargetDetailsGet_Result { ProgressionTargetsTypeID = c.TypeID, Name = c.Name, ScoreAtPlacement = c.ScoreAtPlacement, ThreeMonthTarget = c.ThreeMonthTarget });
                                    });
                                    model.IsTargetExist = true;
                                }
                                else
                                {
                                    var targetDetails = progressionTargets.ProgressionTargetTypesGet(null);
                                    targetDetails.ForEach(c =>
                                    {
                                        model.lstTargetDetails.Add(new DAL.CareSupportPlanTargetDetailsGet_Result { ProgressionTargetsTypeID = c.ID, Name = c.Name });
                                    });
                                    model.IsTargetExist = true;
                                }

                            }
                            else
                            {
                                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
                                return RedirectToAction("Index", "Home", new { area = "" });
                            }
                            model.type = "";
                        }
                        model.LocalAthorityCareID = LocalAuthorityCareID;
                        //model.CareSupportPlanDetails.PlacementDate = model.CareSupportPlanDetails.PlanDate = DateTime.Now;

                        if (model.lstEducationEntrollment == null || model.lstEducationEntrollment.Count() == 0)
                        {
                            model.lstEducationEntrollment.Add(new DAL.CareSupportPlanEducationEntrollmentGet_Result { AppointmentDate = DateTime.Now });
                        }
                        if (model.lstHealthRegistration == null || model.lstHealthRegistration.Count() == 0)
                        {
                            model.lstHealthRegistration.Add(new DAL.CareSupportPlanHealthRegistrationGet_Result { AppointmentDate = DateTime.Now });
                        }
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Completed", Value = "1" });
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Scheduled", Value = "2" });
                        model.lstAppintmentStatus.Add(new NameValuePair { Name = "Rescheduled", Value = "3" });

                        model.lstAppointmentType.Add(new NameValuePair { Name = "Dental", Value = "1" });
                        model.lstAppointmentType.Add(new NameValuePair { Name = "Optician", Value = "2" });
                        model.lstAppointmentType.Add(new NameValuePair { Name = "GP Registration", Value = "3" });


                        var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 5).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        model.CareSupportPlanDetails.NameOfChild = model.localAuthorityDetails.Name;
                        return View("Add", model);
                    }
                }

            }
            else
            {
                TempData["ErrorMsg"] = Resources.Resources.AccessDenied;
            }
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        public ActionResult Access(int ViewType, Guid LocalAuthorityCareID)
        {
            return View();
        }
    }
}