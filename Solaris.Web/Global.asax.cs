using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Solaris.Common;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Solaris.BLL.Account;
using Solaris.BLL.Admin;
using Solaris.BLL.TeamDashboard;
using Solaris.BLL;

namespace Solaris.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            //EO.Pdf.Mvc.MVCToPDF.RegisterFilter(typeof(GlobalFilters));
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            ModelBinders.Binders.Add(typeof(DateTime), new CustomDateModelBinder());
            ModelBinders.Binders.Add(typeof(DateTime?), new CustomDateModelBinder());
            ConfigureServices();
            
        }

        private void ConfigureServices()
        {
            var services = new ServiceCollection();
            // add Services here for DI..

            services.AddTransient<ISettingDetailsBLL, SettingDetailsBLL>();
            services.AddTransient<IUserDetailsBLL, UserDetailsBLL>();
            services.AddTransient<ILocationDetailsBLL, LocationDetailsBLL>();
            services.AddTransient<IStaffDetailsBLL, StaffDetailsBLL>();
            services.AddTransient<IUnitDetailsBLL, UnitDetailsBLL>();
            services.AddTransient<IActivityLogBLL, ActivityLogBLL>();
            services.AddTransient<ICommandCenterReportsBLL, CommandCenterReportsBLL>();
            services.AddTransient<IAccidentReportBLL, AccidentReportBLL>();
            services.AddTransient<IAppointmentsBLL, AppointmentsBLL>();
            services.AddTransient<IBehaviourStatisticsBLL, BehaviourStatisticsBLL>(); 
            services.AddTransient<ICareSupportPlanBLL, CareSupportPlanBLL>();
            services.AddTransient<IEmailTemplatesBLL, EmailTemplatesBLL>();
            services.AddTransient<IKeyworkActivityPlannerReviewBLL, KeyworkActivityPlannerReviewBLL>();
            services.AddTransient<IKeyworkActivityPlannerBLL, KeyworkActivityPlannerBLL>();
            services.AddTransient<IMailServerDetailsBLL, MailServerDetailsBLL>();
            services.AddTransient<IMiscellanousDetailsBLL, MiscellanousDetailsBLL>();
            services.AddTransient<IMissingChildResourcesBLL, MissingChildResourcesBLL>();
            services.AddTransient<IMisssingAbsentLogBLL, MisssingAbsentLogBLL>();
            services.AddTransient<IMonthlyReportsNewBLL, MonthlyReportsNewBLL>();
            services.AddTransient<IMonthyReportBLL, MonthyReportBLL>();
            services.AddTransient<IPEPReportDetailsBLL, PEPReportDetailsBLL>();
            services.AddTransient<IUpdatedSupportPlanBLL, UpdatedSupportPlanBLL>();
            services.AddTransient<IAssessment, Assessment>();
            services.AddTransient<IProgressionTargetsBLL, ProgressionTargetsBLL>();
            services.AddTransient<IRiskAssessmentBLL, RiskAssessmentBLL>();
            services.AddTransient<ISafetyPlanBLL, SafetyPlanBLL>();
            services.AddTransient<IWeeklyReportBLL, WeeklyReportBLL>();

            services.AddTransient<IAssessmentUserBLL, AssessmentUserBLL>();
            services.AddTransient<IDailyLogBLL, DailyLogBLL>();
            services.AddTransient<ILacNotesBLL, LacNotesBLL>();
            services.AddTransient<IIncidentReportBLL, IncidentReportBLL>();
            services.AddTransient<ILacReportsBLL, LacReportsBLL>();
            services.AddTransient<ILocalAuthorityBLL, LocalAuthorityBLL>();
            services.AddTransient<ILocalAuthorityCareListBLL, LocalAuthorityCareListBLL>();


            var builder = new ContainerBuilder();
            builder.Populate(services);
            ServiceCompositionRoot.Set(builder.Build());
        }


    }

    public class CustomDateModelBinder : DefaultModelBinder
    {
        public override object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);

            if (value != null)
            {
                DateTime date;
                if (DateTime.TryParse(value.AttemptedValue, System.Globalization.CultureInfo.CurrentCulture, DateTimeStyles.None, out date))
                {
                    return date;
                }
                else
                {
                    bindingContext.ModelState.AddModelError(bindingContext.ModelName, string.Format("{0} is an invalid date format", value.AttemptedValue));
                }
            }

            return base.BindModel(controllerContext, bindingContext);
        }
    }
}
