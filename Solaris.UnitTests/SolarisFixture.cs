using System;
using Solaris.BLL;
using System.Reflection;
using Solaris.BLL.Admin;
using Solaris.BLL.Account;
using System.Threading.Tasks;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;
using Microsoft.Extensions.Hosting;
using Solaris.UnitTests.Solaris.BLL;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Solaris.UnitTests
{
    internal sealed class SolarisFixture : IDisposable
    {
        private readonly IHost _host;
        private Assembly ThisAssembly => typeof(SolarisFixture).Assembly;

        private IConfiguration Configuration = default;
        internal ISettingDetailsBLL SettingDetailsBLL { get; }
        internal IUserDetailsBLL UserDetailsBLL { get; }
        internal ILocationDetailsBLL LocationDetailsBLL { get; }
        internal IStaffDetailsBLL StaffDetailsBLL { get; }
        internal IUnitDetailsBLL UnitDetailsBLL { get; }
        internal IActivityLogBLL ActivityLogBLL { get; }
        internal ICommandCenterReportsBLL CommandCenterReportsBLL { get; }
        internal IAccidentReportBLL AccidentReportBLL { get; }
        internal IAppointmentsBLL AppointmentsBLL { get; }
        internal IBehaviourStatisticsBLL BehaviourStatisticsBLL { get; }
        internal ICareSupportPlanBLL CareSupportPlanBLL { get; }
        internal IEmailTemplatesBLL EmailTemplatesBLL { get; }
        internal IKeyworkActivityPlannerReviewBLL KeyworkActivityPlannerReviewBLL { get; }
        internal IKeyworkActivityPlannerBLL KeyworkActivityPlannerBLL { get; }
        internal IMailServerDetailsBLL MailServerDetailsBLL { get; }
        internal IMiscellanousDetailsBLL MiscellanousDetailsBLL { get; }
        internal IMissingChildResourcesBLL MissingChildResourcesBLL { get; }
        internal IMisssingAbsentLogBLL MisssingAbsentLogBLL { get; }
        internal IMonthlyReportsNewBLL MonthlyReportsNewBLL { get; }
        internal IMonthyReportBLL MonthyReportBLL { get; }
        internal IPEPReportDetailsBLL PEPReportDetailsBLL { get; }
        internal IUpdatedSupportPlanBLL UpdatedSupportPlanBLL { get; }
        internal IAssessment Assessment { get; }
        internal IProgressionTargetsBLL ProgressionTargets { get; }
        internal IRiskAssessmentBLL RiskAssessmentBLL { get; }
        internal ISafetyPlanBLL SafetyPlanBLL { get; }
        internal IWeeklyReportBLL WeeklyReportBLL { get; }
        internal IAssessmentUserBLL AssessmentUserBLL { get; }
        internal IDailyLogBLL DailyLogBLL { get; }
        internal ILacNotesBLL LacNotesBLL { get; }
        internal IIncidentReportBLL IncidentReportBLL { get; }
        internal ILacReportsBLL LacReportsBLL { get; }
        internal ILocalAuthorityBLL LocalAuthorityBLL { get; }
        internal ILocalAuthorityCareListBLL LocalAuthorityCareListBLL { get; }


        public SolarisFixture()
        {
            var configuration = new Dictionary<string, string>
            {
                { "ConnectionStrings:SolarisContext", "Server=localdb" }
            };

            _host = Host.CreateDefaultBuilder()
                    .ConfigureAppConfiguration(config =>
                    {
                        config.AddJsonFile("appsettings.json");
                        config.AddInMemoryCollection(configuration);
                        Configuration = config.Build();

                    }).ConfigureServices((context, services) =>
                    {
                        services.AddSolarisBLL();
                    })
                    .Build();


            SettingDetailsBLL = _host.Services.GetRequiredService<ISettingDetailsBLL>();
            UserDetailsBLL = _host.Services.GetRequiredService<IUserDetailsBLL>();
            LocationDetailsBLL = _host.Services.GetRequiredService<ILocationDetailsBLL>();
            StaffDetailsBLL = _host.Services.GetRequiredService<IStaffDetailsBLL>();
            UnitDetailsBLL = _host.Services.GetRequiredService<IUnitDetailsBLL>();
            ActivityLogBLL = _host.Services.GetRequiredService<IActivityLogBLL>();
            CommandCenterReportsBLL = _host.Services.GetRequiredService<ICommandCenterReportsBLL>();
            AccidentReportBLL = _host.Services.GetRequiredService<IAccidentReportBLL>();
            AppointmentsBLL = _host.Services.GetRequiredService<IAppointmentsBLL>();
            BehaviourStatisticsBLL = _host.Services.GetRequiredService<IBehaviourStatisticsBLL>();
            CareSupportPlanBLL = _host.Services.GetRequiredService<ICareSupportPlanBLL>();
            EmailTemplatesBLL = _host.Services.GetRequiredService<IEmailTemplatesBLL>();
            KeyworkActivityPlannerReviewBLL = _host.Services.GetRequiredService<IKeyworkActivityPlannerReviewBLL>();
            KeyworkActivityPlannerBLL = _host.Services.GetRequiredService<IKeyworkActivityPlannerBLL>();
            MailServerDetailsBLL = _host.Services.GetRequiredService<IMailServerDetailsBLL>();
            MiscellanousDetailsBLL = _host.Services.GetRequiredService<IMiscellanousDetailsBLL>();
            MissingChildResourcesBLL = _host.Services.GetRequiredService<IMissingChildResourcesBLL>();
            MisssingAbsentLogBLL = _host.Services.GetRequiredService<IMisssingAbsentLogBLL>();
            MonthlyReportsNewBLL = _host.Services.GetRequiredService<IMonthlyReportsNewBLL>();
            MonthyReportBLL = _host.Services.GetRequiredService<IMonthyReportBLL>();
            PEPReportDetailsBLL = _host.Services.GetRequiredService<IPEPReportDetailsBLL>();
            UpdatedSupportPlanBLL = _host.Services.GetRequiredService<IUpdatedSupportPlanBLL>();
            Assessment = _host.Services.GetRequiredService<IAssessment>();
            ProgressionTargets = _host.Services.GetRequiredService<IProgressionTargetsBLL>();
            RiskAssessmentBLL = _host.Services.GetRequiredService<IRiskAssessmentBLL>();
            SafetyPlanBLL = _host.Services.GetRequiredService<ISafetyPlanBLL>();
            WeeklyReportBLL = _host.Services.GetRequiredService<IWeeklyReportBLL>();
            AssessmentUserBLL = _host.Services.GetRequiredService<IAssessmentUserBLL>();
            DailyLogBLL = _host.Services.GetRequiredService<IDailyLogBLL>();
            LacNotesBLL = _host.Services.GetRequiredService<ILacNotesBLL>();
            IncidentReportBLL = _host.Services.GetRequiredService<IIncidentReportBLL>();
            LacReportsBLL = _host.Services.GetRequiredService<ILacReportsBLL>();
            LocalAuthorityBLL = _host.Services.GetRequiredService<ILocalAuthorityBLL>();
            LocalAuthorityCareListBLL = _host.Services.GetRequiredService<ILocalAuthorityCareListBLL>();

        }

        public static async Task<SolarisFixture> CreateAsync()
        {
            var fixture = new SolarisFixture();
            await fixture.SetupAsync();

            return fixture;
        }

        private async Task SetupAsync()
            => await _host.StartAsync();

        private async Task StopAsync()
            => await _host.StopAsync();

        public void Dispose()
            => _host?.Dispose();
    }
}
