using Solaris.BLL;
using Solaris.BLL.Admin;
using Solaris.BLL.Account;
using Solaris.BLL.TeamDashboard;
using Solaris.UnitTests.Solaris.BLL.Moq;
using Solaris.UnitTests.Solaris.BLL.Admin;
using Solaris.UnitTests.Solaris.BLL.Admin.Mock;
using Microsoft.Extensions.DependencyInjection;
using Solaris.UnitTests.Solaris.BLL.Others.Mock;
using Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock;

namespace Solaris.UnitTests.Solaris.BLL
{
    internal static class Extensions
    {
        public static IServiceCollection AddSolarisBLL(this IServiceCollection services)
        {

            services.AddTransient<ISettingDetailsBLL, SettingsDetailsBLLMock>();
            services.AddTransient<IUserDetailsBLL>(x => { return new UserDetailsBLLMock().MockedUserDetailsBLL.Object; });
            services.AddTransient<ILocationDetailsBLL>(x => { return new LocationDetailsBLLMock().MockLocationDetailBLL.Object; });
            services.AddTransient<IAccidentReportBLL, AccidentReportBLLMock>();
            services.AddTransient<IAppointmentsBLL, AppointmentstBLLMock>();
            services.AddTransient<IBehaviourStatisticsBLL, BehaviourStatisticsBLLMock>();
            services.AddTransient<ICareSupportPlanBLL,  CareSupportPlanBLLMock>();
            services.AddTransient<IEmailTemplatesBLL, EmailTemplatesBLLMock>();
            services.AddTransient<IKeyworkActivityPlannerReviewBLL, KeyworkActivityPlannerReviewBLLMock>();
            services.AddTransient<IStaffDetailsBLL>(x => { return new StaffDetailsBLLMock().MockStaffDetailsBLL.Object; });
            services.AddTransient<IUnitDetailsBLL, UnitDetailsBLLMock>();
            services.AddTransient<IActivityLogBLL,ActivityLogBLLMock>();
            services.AddTransient<ICommandCenterReportsBLL, CommandCenterReportsBLLMock>();
            services.AddTransient<IKeyworkActivityPlannerBLL,KeyworkActivityPlannerBLLMock>();
            services.AddTransient<IMailServerDetailsBLL, MailServerDetailsBLLMock>();
            services.AddTransient<IMiscellanousDetailsBLL, MiscellanousDetailsBLLMock>();
            services.AddTransient<IMissingChildResourcesBLL, MissingChildResourcesBLLMock>();
            services.AddTransient<IMisssingAbsentLogBLL, MisssingAbsentLogBLLMock>();
            services.AddTransient<IMonthlyReportsNewBLL, MonthlyReportsNewBLLMock>();
            services.AddTransient<IMonthyReportBLL, MonthyReportBLLMock>();
            services.AddTransient<IPEPReportDetailsBLL, PEPReportDetailsBLLMock>();
            services.AddTransient<IUpdatedSupportPlanBLL, UpdatedSupportPlanBLLMock>();
            services.AddTransient<IAssessment, AssessmentMock>();
            services.AddTransient<IProgressionTargetsBLL, ProgressionTargetsMock>();
            services.AddTransient<IRiskAssessmentBLL, RiskAssessmentMock>();
            services.AddTransient<ISafetyPlanBLL, SafetyPlanMock>();
            services.AddTransient<IWeeklyReportBLL, WeeklyReportMock>();
            services.AddTransient<IAssessmentUserBLL, AssessmentUserBLLMock>();
            services.AddTransient<IDailyLogBLL, DailyLogBLLMock>();
            services.AddTransient<ILacNotesBLL, LacNotesBLLMock>();
            services.AddTransient<IIncidentReportBLL, IncidentReportBLLMock>();
            services.AddTransient<ILacReportsBLL, LacReportsBLLMock>();
            services.AddTransient<ILocalAuthorityBLL, LocalAuthorityBLLMock>();
            services.AddTransient<ILocalAuthorityCareListBLL, LocalAuthorityCareListBLLMock>();

            return services;
        }
    }
}
