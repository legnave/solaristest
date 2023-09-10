using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
    public class WeeklyReportModels
    {
        public bool IsFirst { get; set; }
        public Guid LocalAuthorityCareID { get; set; }
        public LocalAuthorityCareListGet_Result localAuthorityDetails { get; set; }
        public WeeklyReportsGet_Result weeklyReport { get; set; }
        public List<WeeklyReportsGet_Result> lstWeeklyReport { get; set; } = new List<WeeklyReportsGet_Result>();
        public List<AppointmentAttandanceDetailsGet_Result> lstAppointment { get; set; } = new List<AppointmentAttandanceDetailsGet_Result>();
        public List<AppointmentAttandanceDetailsGet_Result> lstEducationAttendance { get; set; } = new List<AppointmentAttandanceDetailsGet_Result>();
        public List<AppointmentAttandanceDetailsGet_Result> lstAppointmentAttendance { get; set; } = new List<AppointmentAttandanceDetailsGet_Result>();
        public BehaviourStatisticsGet_Result statisticBehavioursDetails { get; set; } = new BehaviourStatisticsGet_Result();
        public List<GetWeeklyAttendanceDetails_Result> lstWeeklyAttendanceScore { get; set; } = new List<GetWeeklyAttendanceDetails_Result>();
        public List<DailyLogsGetRelaventToWeeklyReport_Result> lstRelaventDailyLogs { get; set; } = new List<DailyLogsGetRelaventToWeeklyReport_Result>();
        public List<AppointmentsGet_Result> AppointmentList = new List<AppointmentsGet_Result>();
        public bool IsPublish { get; set; } = false;
        public string ToEmail { get; set; }
        public string viewType { get; set; }
        public bool AllowDelete { get; set; } = false;
        public bool IsWeeklyReportMonthlyView { get; set; } = false;

        public WeeklyReportGetWithFilter_Result weeklyReportMonthlyView = new WeeklyReportGetWithFilter_Result();
        public DateTime MonthlyViewStartDate { get; set; }
        public DateTime MonthlyViewEndDate { get; set; }
        public List<ProgressionTargetsGet_Result> lstProgressionTargets { get; set; } = new List<ProgressionTargetsGet_Result>();
        public CSPSViewModel CSPSDetails { get; set; } = new CSPSViewModel();
    }

    public class WeeklyReportViewModel
    {
        public string ViewType { get; set; }
        public Guid LocalAuthorityCareID { get; set; }
        public List<int?> lstYears { get; set; } = new List<int?>(); 
        public List<WeeklyReportsGet_Result> lstWeeklyReport { get; set; } = new List<WeeklyReportsGet_Result>();
    }
}
