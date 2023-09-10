using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.DAL;
using Solaris.BLL.TeamDashboard;
using Solaris.Modal.Models;
using Solaris.Web.Helpers;
using Solaris.Web.Extension;
using Solaris.Common;
using Solaris.BLL.Account;
using Autofac;

namespace Solaris.Web.Areas.TeamDashboard.Controllers
{
    public class EmailTemplatesController : Controller
    {
        private int ModuleID = 19;
        // GET: TeamDashboard/EmailTemplates
        [SessionAuthorize]
        public ActionResult List()
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                if (CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString()))
                {
                    var model = emailTemplateBLL.Get(null);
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
        public ActionResult Add(int ID, string viewType = "")
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                if ((ID > 0 && viewType != "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Edit.ToString())) || (viewType == "view" && CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.View.ToString())) || CommonExtensions.AuthenticateUserPermission(ModuleID, enumPermissionType.Add.ToString()))
                {
                    var model = new EmailTemplateViewModel();
                    model.templateDetails = emailTemplateBLL.Get(ID).FirstOrDefault();
                    model.EmailBody = model.templateDetails.Body;
                    if (model.templateDetails.TemplateType == 1)
                    {
                        model.lstFields = Enum.GetNames(typeof(AuthorisedCommentFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 2)
                    {
                        model.lstFields = Enum.GetNames(typeof(DailyLogFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 3)
                    {
                        model.lstFields = Enum.GetNames(typeof(ForgotPasswordFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 4)
                    {
                        model.lstFields = Enum.GetNames(typeof(IncidentReportFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 5)
                    {
                        model.lstFields = Enum.GetNames(typeof(ChildProfileFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 6)
                    {
                        model.lstFields = Enum.GetNames(typeof(WeeklyReportFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 7)
                    {
                        model.lstFields = Enum.GetNames(typeof(CareSupportPlanFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 8)
                    {
                        model.lstFields = Enum.GetNames(typeof(miscelliniousReportFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 9)
                    {
                        model.lstFields = Enum.GetNames(typeof(pepReportFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 10)
                    {
                        model.lstFields = Enum.GetNames(typeof(missingChildResourcesReportFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 11)
                    {
                        model.lstFields = Enum.GetNames(typeof(riskAssessmentReportFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 12)
                    {
                        model.lstFields = Enum.GetNames(typeof(lacNotesReportFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 13)
                    {
                        model.lstFields = Enum.GetNames(typeof(lacReportsReportFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 14)
                    {
                        model.lstFields = Enum.GetNames(typeof(WeeklyReportFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 15)
                    {
                        model.lstFields = Enum.GetNames(typeof(SafetyPlanReportFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 16)
                    {
                        model.lstFields = new List<KeyValueClass>();
                    }
                    else if (model.templateDetails.TemplateType == 17)
                    {
                        model.lstFields = Enum.GetNames(typeof(MissingAbsentLogFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 18)
                    {
                        model.lstFields = Enum.GetNames(typeof(AppointmentsFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 19)
                    {
                        model.lstFields = Enum.GetNames(typeof(AppointmentsDairyFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 20)
                    {
                        model.lstFields = Enum.GetNames(typeof(IndependentLivingSkillAssessmentFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    else if (model.templateDetails.TemplateType == 22 || model.templateDetails.TemplateType == 23)
                    {
                        model.lstFields = Enum.GetNames(typeof(IndependentLivingSkillAssessmentFields)).Select(c => new KeyValueClass { Key = c.ToString() }).ToList();
                    }
                    model.viewType = viewType;

                    var userDetails = userDetailsBll.UsersPermissionGet(UserSession.userDetails.ID, 19).FirstOrDefault();
                    if (userDetails != null)
                    {
                        model.IsPublish = userDetails.IsPublish;
                    }
                    return View(model);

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
        public ActionResult Add(EmailTemplateViewModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var emailTemplateBLL = scope.Resolve<IEmailTemplatesBLL>();
                model.templateDetails.Body = HttpUtility.HtmlDecode(model.EmailBody);
                var result = emailTemplateBLL.Insert(model.templateDetails, UserSession.userDetails.ID);
                if (result == -1)
                {
                    TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                    return RedirectToAction("List", "EmailTemplates");
                }
                return View(model);
            }
        }
    }
}