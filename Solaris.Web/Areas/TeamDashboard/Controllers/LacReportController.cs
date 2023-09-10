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
    public class LacReportController : Controller
    {
        // GET: TeamDashboard/LacReport
        private int ModuleID = 6;
        [SessionAuthorize]
        public ActionResult Add(Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lacReportsBll = scope.Resolve<ILacReportsBLL>();
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new LacReprotAddModel();
                        model.LocalAuthprityCareID = LocalAuthorityCareID.Value;
                        //model.lacReportDetails = lacReportsBll.Get(null, LocalAuthorityCareID).FirstOrDefault();
                        if (model.lacReportDetails != null && model.lacReportDetails.ID > 0)
                        {
                            model.lstMissingChildDates = lacReportsBll.GetMissingChildDates(model.lacReportDetails.ID);
                        }
                        else
                        {
                            model.lacReportDetails = new DAL.LacReportsGet_Result();
                            model.lacReportDetails.CreatedDate = DateTime.UtcNow;
                            model.lacReportDetails.DateOfNextReview = DateTime.UtcNow;
                            model.lacReportDetails.IsAnyInternalOrFixedOfLifeStatus = 1;
                            model.lstMissingChildDates.Add(new LacReportMissingChildDatesDetailsGet_Result());
                            model.lstMissingChildDates.Add(new LacReportMissingChildDatesDetailsGet_Result());
                            model.lacReportDetails.FullName = UserSession.userDetails.FullName;
                            model.lacReportDetails.CreatedDate = DateTime.Now;
                        }

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 6).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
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

        [HttpPost]
        //[SessionAuthorize]
        public ActionResult Add(LacReprotAddModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lacReportsBll = scope.Resolve<ILacReportsBLL>();
                string message = "";
                bool status = false;
                var result = 0;
                try
                {
                    if (model.lacReportDetails.ID <= 0)
                    {
                        model.lacReportDetails.LocalAuthorityCareID = model.LocalAuthprityCareID;
                        model.lacReportDetails.NewID = Guid.NewGuid();
                    }
                    result = lacReportsBll.AddUpdate(model, UserSession.userDetails.ID);
                    if (result > 0)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        status = true;
                        //return RedirectToAction("List", new { LocalAuthorityCareID = model.LocalAuthprityCareID });
                    }
                    else if (result == -401)
                    {
                        //TempData["ErrorMsg"] = Resources.Resources.PreviousRecordNotCompleted;
                        message = Resources.Resources.PreviousRecordNotCompleted;
                        status = false;
                    }
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                    status = false;
                }
                return Json(new { status = status, message = message, id = result }, JsonRequestBehavior.AllowGet);
                //return RedirectToAction("Add", new { LocalAuthorityCareID = model.LocalAuthprityCareID });
            }
        }

        [SessionAuthorize]
        public ActionResult Edit(Guid? ID, Guid? LocalAuthorityCareID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lacReportsBll = scope.Resolve<ILacReportsBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue && ID.HasValue)
                    {
                        var model = new LacReprotAddModel();
                        model.LocalAuthprityCareID = LocalAuthorityCareID.Value;
                        model.lacReportDetails = lacReportsBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID).FirstOrDefault();
                        if (model.lacReportDetails != null && model.lacReportDetails.ID > 0)
                        {
                            model.lstMissingChildDates = lacReportsBll.GetMissingChildDates(model.lacReportDetails.ID);
                            model.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod
                            if (string.IsNullOrEmpty(model.lacReportDetails.FullName))
                                model.lacReportDetails.FullName = UserSession.userDetails.FullName;
                        }
                        else
                        {
                            model.lacReportDetails = new DAL.LacReportsGet_Result();
                            model.lstMissingChildDates.Add(new LacReportMissingChildDatesDetailsGet_Result());
                            model.lstMissingChildDates.Add(new LacReportMissingChildDatesDetailsGet_Result());
                        }

                        var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 5).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        model.viewType = viewType;
                        if (UserSession.userDetails.IsGuestUser == true && viewType == "view" && (model.lacReportDetails.IsPublish == null || model.lacReportDetails.IsPublish == false))
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            return RedirectToAction("List", "LacReport", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
                        }
                        else if (UserSession.FromProfilePage == true && viewType == "view" && (model.lacReportDetails.IsPublish == null || model.lacReportDetails.IsPublish == false))
                        {
                            TempData["ErrorMsg"] = Resources.Resources.ReportINotPublished;
                            return RedirectToAction("List", "LacReport", new { area = "TeamDashboard", LocalAuthorityCareID = LocalAuthorityCareID });
                        }
                        else
                        {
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
        }

        [SessionAuthorize]
        public ActionResult ViewReport(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lacReportsBll = scope.Resolve<ILacReportsBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue && ID.HasValue)
                    {
                        var model = new LacReprotAddModel();
                        model.lacReportDetails = lacReportsBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID).FirstOrDefault();
                        if (model.lacReportDetails != null && model.lacReportDetails.ID > 0)
                        {
                            model.lstMissingChildDates = lacReportsBll.GetMissingChildDates(model.lacReportDetails.ID);
                            return View(model);
                        }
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
        public ActionResult List(Guid? LocalAuthorityCareID, string viewtype)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lacReportsBll = scope.Resolve<ILacReportsBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue)
                    {
                        LacReprotViewModel model = new LacReprotViewModel();
                        model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                        model.lstYears = lacReportsBll.YearDetailsGet(LocalAuthorityCareID);
                        model.lstLacReports = lacReportsBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID);
                        model.ViewType = viewtype;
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
                var lacReportsBll = scope.Resolve<ILacReportsBLL>();
                var result = lacReportsBll.Delete(ID, UserSession.Current.LocalAuthorityCareID, UserSession.userDetails.ID, UserSession.Current.NewID);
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
                var lacReportsBll = scope.Resolve<ILacReportsBLL>();
                var model = new LacReprotAddModel();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue && ID.HasValue)
                    {
                        model.LocalAuthprityCareID = LocalAuthorityCareID.Value;
                        model.lacReportDetails = lacReportsBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID).FirstOrDefault();
                        if (model.lacReportDetails != null && model.lacReportDetails.ID > 0)
                        {
                            model.lstMissingChildDates = lacReportsBll.GetMissingChildDates(model.lacReportDetails.ID);
                        }
                        model.viewType = viewType;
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
                    var lacReportsBll = scope.Resolve<ILacReportsBLL>();


                    Guid? LocalAuthorityCareID = null;
                    bool result = false;
                    var emailtemple = emailTemplateBLL.Get(null, 13).FirstOrDefault();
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
                                var details = lacReportsBll.Get(UserSession.userDetails.ID, (model.NewID.HasValue ? (int?)null : data.ID), null, (data.ID == 0 ? data.NewID : (Guid?)null)).FirstOrDefault();
                                details = details == null ? new LacReportsGet_Result() { LocalAuthorityCareID = data.LocalAuthorityCareID, CreatedDate = DateTime.Now } : details;
                                body = body.Replace("{CreatedBy}", details.CreatedBy);
                                body = body.Replace("{CreatedDate}", details.CreatedDate.ToString("d"));
                                body = body.Replace("{DateOfNextReview}", details.DateOfNextReview.ToString("d"));
                                body = body.Replace("{AllocatedKeyWorker}", details.AllocatedKeyWorker);
                                body = body.Replace("{LacReview}", details.LacReview);
                                body = body.Replace("{PregressInPlacement}", details.PregressInPlacement);
                                body = body.Replace("{StabilityOfPlacement}", details.StabilityOfPlacement);
                                body = body.Replace("{IsYoungPersonMissing}", details.IsYoungPersonMissing.ToString());
                                body = body.Replace("{RelationshipWithOtherUnit}", details.RelationshipWithOtherUnit);
                                body = body.Replace("{BehaiourAtPlacement}", details.BehaiourAtPlacement);
                                body = body.Replace("{ViewsFromKeyworkSession}", details.ViewsFromKeyworkSession);
                                body = body.Replace("{KnowledgeOfCommunityResources}", details.KnowledgeOfCommunityResources);
                                body = body.Replace("{IsHealthPlanActionTaken}", details.IsHealthPlanActionTaken.ToString());
                                body = body.Replace("{GeneralStateOfPhysicalHealth}", details.GeneralStateOfPhysicalHealth);
                                body = body.Replace("{LastDateOfHospitalAppointment}", details.LastDateOfHospitalAppointment.HasValue ? details.LastDateOfDentalAppointment.Value.ToString("d") : "");
                                body = body.Replace("{LastDateOfOpticalAppointment}", details.LastDateOfOpticalAppointment.HasValue ? details.LastDateOfOpticalAppointment.Value.ToString("d") : "");
                                body = body.Replace("{EmotionalWellbeing}", details.EmotionalWellbeing);
                                body = body.Replace("{LatestPepDate}", details.LatestPepDate.HasValue ? details.LatestPepDate.Value.ToString("d") : "");
                                body = body.Replace("{IsPEPtargetReached}", details.IsPEPtargetReached.ToString());
                                body = body.Replace("{BarriersPreventing}", details.BarriersPreventing);
                                body = body.Replace("{WhatActionWereTaken}", details.WhatActionWereTaken);
                                body = body.Replace("{PEPTargetReachedList}", details.PEPTargetReachedList);
                                body = body.Replace("{LastParentEveningDate}", details.LastParentEveningDate.HasValue ? details.LastParentEveningDate.Value.ToString("d") : "");
                                body = body.Replace("{WhoAttended}", details.WhoAttended);
                                body = body.Replace("{IsAnyInternalOrFixedOfEducation}", details.IsAnyInternalOrFixedOfEducation.ToString());
                                body = body.Replace("{InternalOrFixedDetails}", details.InternalOrFixedDetails);
                                body = body.Replace("{ContactArrangement}", details.ContactArrangement);
                                body = body.Replace("{IsAnyInternalOrFixedOfLife}", details.IsAnyInternalOrFixedOfLife.ToString());
                                body = body.Replace("{IsAnyInternalOrFixedOfLifeStatus}", details.IsAnyInternalOrFixedOfLifeStatus.ToString());
                                body = body.Replace("{WorkUndertakenWithYoungPerson}", details.WorkUndertakenWithYoungPerson);
                                body = body.Replace("{ProgressMadeOfIndependantSkill}", details.ProgressMadeOfIndependantSkill);
                                body = body.Replace("{ActionOfIndependentSkill}", details.ActionOfIndependentSkill);
                                body = body.Replace("{AchievedActions}", details.AchievedActions);
                                body = body.Replace("{WhereSavingHeld}", details.WhereSavingHeld);
                                body = body.Replace("{MoneyPaid}", details.MoneyPaid.HasValue ? details.MoneyPaid.Value.ToString() : "");
                                body = body.Replace("{TotalMoneyPaid}", details.TotalMoneyPaid.HasValue ? details.TotalMoneyPaid.Value.ToString() : "");
                                body = body.Replace("{IsBookedHoliday}", details.IsBookedHoliday.HasValue ? details.IsBookedHoliday.Value.ToString() : "");
                                body = body.Replace("{WhoWith}", details.WhoWith);
                                body = body.Replace("{HolidayDestination}", details.HolidayDestination);
                                body = body.Replace("{DepartureDate}", details.DepartureDate.HasValue ? details.DepartureDate.Value.ToString("d") : "");
                                body = body.Replace("{ReturnDate}", details.ReturnDate.HasValue ? details.ReturnDate.Value.ToString("d") : "");
                                body = body.Replace("{SupervisingSocialWorker}", details.SupervisingSocialWorker);
                                body = body.Replace("{ReportDueDate}", details.ReportDueDate.HasValue ? details.ReportDueDate.Value.ToString("d") : "");
                                body = body.Replace("{YoungPersonsThroughtAndFeedback}", details.YoungPersonsThroughtAndFeedback);
                                body = body.Replace("{KnowRiskAssociatesWithYoungPerson}", details.KnowRiskAssociatesWithYoungPerson);
                                body = body.Replace("{CurrentStandardOfCompilations}", details.CurrentStandardOfCompilations);

                                string url = "";
                                if (details.NewID == Guid.Empty)
                                {
                                    subject = "Lac Report Template";
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("GeneratePDF", "Print", new { area = "", ID = details.NewID, LocalAuthorityCareID = details.LocalAuthorityCareID, type = Convert.ToInt32(enumReportType.LacReport) });
                                }
                                else
                                    url = System.Configuration.ConfigurationManager.AppSettings["url"] + Url.Action("Print", "LACReport", new { area = "TeamDashboard", ID = details.NewID, LocalAuthorityCareID = details.LocalAuthorityCareID });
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

                                //var model1 = new Solaris.Modal.Models.LacReprotAddModel();
                                //model1.lacReportDetails = details;

                                //var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/LacReport/print.cshtml", model1);
                                //attachment = CommonExtensions.ConvertToPdf(html);
                                attachment.Add(new MultipleAttachment()
                                {
                                    AttachmentFile = await PDFModel.GeneratePDf(Convert.ToInt32(enumReportType.LacReport), details.LocalAuthorityCareID, details.NewID, UserID: UserSession.userDetails.ID),
                                    FileName = details.CreatedDate.ToString("d") + ".pdf"
                                });
                                LocalAuthorityCareID = details.LocalAuthorityCareID;
                            }
                        }
                        if (body.Contains("{Dates}"))
                        {
                            body = body.Replace("{Dates}", MultipleContent);
                        }
                        subject = subject.Replace("{Dates}", MultipleDate);
                        var serverdetails = mailServerDetails.Get();
                        result = common.SentMail(serverdetails.ReplyToAddress, to, cc, subject, body, serverdetails.ServerName, serverdetails.UserName, serverdetails.Password, serverdetails.Port, serverdetails.RequireAuthentication, false, "LAC Reports", _attachments: attachment);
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
        public ActionResult DownloadFile(Guid? ID, Guid? LocalAuthorityCareID)
        {

            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var lacReportsBll = scope.Resolve<ILacReportsBLL>();
                var model = new LacReprotAddModel();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID)) //ChiragRathod
                {
                    if (LocalAuthorityCareID.HasValue && ID.HasValue)
                    {
                        model.LocalAuthprityCareID = LocalAuthorityCareID.Value;
                        model.lacReportDetails = lacReportsBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID).FirstOrDefault();
                        if (model.lacReportDetails != null && model.lacReportDetails.ID > 0)
                        {
                            model.lstMissingChildDates = lacReportsBll.GetMissingChildDates(model.lacReportDetails.ID);
                        }
                    }
                }
                var html = HMTLHelperExtensions.RenderPartialToString(this, "~/Areas/TeamDashboard/Views/LacReport/_PrintPDF.cshtml", model);
                var data = CommonExtensions.ConvertToPdfWithoutBase(html);
                return File(data, "application/pdf", "LacReport.pdf");
            }
        }

        public ActionResult PrintPDF(Guid? ID, Guid? LocalAuthorityCareID, string viewType)
        {
            //if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString(), LocalAuthorityCareID) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString(), LocalAuthorityCareID))) //ChiragRathod
            if (1 == 1)
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var lstSettingDetails = scope.Resolve<ISettingDetailsBLL>();
                    var lacReportsBll = scope.Resolve<ILacReportsBLL>();
                    var localAuthorityCareListBll = scope.Resolve<ILocalAuthorityCareListBLL>();


                    var logo = lstSettingDetails.Get(enumSettingKeys.Logo.ToString()).FirstOrDefault().Value;
                    logo = string.IsNullOrEmpty(logo) ? "logo.png" : logo;
                    Session["ClientLogo"] = logo;
                    if (LocalAuthorityCareID.HasValue)
                    {
                        var model = new LacReprotAddModel();
                        model.LocalAuthprityCareID = LocalAuthorityCareID.Value;
                        if (ID.HasValue && ID != Guid.Empty)
                        {
                            model.lacReportDetails = lacReportsBll.Get(UserSession.userDetails.ID, null, LocalAuthorityCareID, ID).FirstOrDefault();
                        }
                        if (model.lacReportDetails != null && model.lacReportDetails.ID > 0)
                        {
                            model.lstMissingChildDates = lacReportsBll.GetMissingChildDates(model.lacReportDetails.ID);
                            model.viewType = viewType;
                            //model.AllowDelete = CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Delete.ToString(), LocalAuthorityCareID); //ChiragRathod
                        }
                        else
                        {
                            model.lacReportDetails = new DAL.LacReportsGet_Result() { CreatedDate = DateTime.Now, DateOfNextReview = DateTime.Now };
                            model.lstMissingChildDates.Add(new LacReportMissingChildDatesDetailsGet_Result());
                            model.lstMissingChildDates.Add(new LacReportMissingChildDatesDetailsGet_Result());
                            model.viewType = "";
                        }

                        var userDetailsBll = scope.Resolve<IUserDetailsBLL>();

                        var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 5).FirstOrDefault();
                        if (userDetails != null)
                        {
                            model.IsPublish = userDetails.IsPublish;
                        }
                        var localAuthorityDetails = localAuthorityCareListBll.Get(null, null, null, LocalAuthorityCareID.Value).FirstOrDefault();
                        if (localAuthorityDetails != null)
                        {
                            UserSession.Current.Name = localAuthorityDetails.Name;
                            UserSession.Current.IsEndedPlacement = localAuthorityDetails.IsEndedPlacement;
                        }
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
    }
}