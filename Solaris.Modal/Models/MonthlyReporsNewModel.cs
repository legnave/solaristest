using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
    public class MonthlyReporsNewModel
    {
        public bool IsFirst { get; set; }
        public Guid LocalAuthorityCareID { get; set; }
        public LocalAuthorityCareListGet_Result localAuthorityDetails { get; set; }
        public MonthlyReportsNewGet_Result monthlyReport{ get; set; }
        public List<MonthlyReportsNewGet_Result> lstMonthlyReport {get; set; } = new List<MonthlyReportsNewGet_Result>();
        public List<MonthlyReportsNewAttandanceDetailsGet_Result> lstAppointment { get; set; } = new List<MonthlyReportsNewAttandanceDetailsGet_Result>();
        public List<MonthlyReportsNewAttandanceDetailsGet_Result> lstEducationAttendance { get; set; } = new List<MonthlyReportsNewAttandanceDetailsGet_Result>();
        public List<MonthlyReportsNewAttandanceDetailsGet_Result> lstAppointmentAttendance { get; set; } = new List<MonthlyReportsNewAttandanceDetailsGet_Result>();
        public BehaviourStatisticsGet_Result statisticBehavioursDetails { get; set; } = new BehaviourStatisticsGet_Result();
        public List<GetMonthlyReportNewAttendanceDetails_Result> lstMonthlyAttendanceScore { get; set; } = new List<GetMonthlyReportNewAttendanceDetails_Result>();
        public List<DailyLogsGetRelaventToWeeklyReport_Result> lstRelaventDailyLogs { get; set; } = new List<DailyLogsGetRelaventToWeeklyReport_Result>();
        public List<ProgressionTargetsGet_Result> lstProgressionTargets { get; set; } = new List<ProgressionTargetsGet_Result>();
        public bool IsPublish { get; set; } = false;
        public string ToEmail { get; set; }
        public string viewType { get; set; }
        public bool AllowDelete { get; set; } = false;
    }

    public class MonthlyReportsNewViewModel
    {
        public string ViewType { get; set; }
        public Guid LocalAuthorityCareID { get; set; }
        public List<int?> lstYears { get; set; } = new List<int?>();
        public List<MonthlyReportsNewGet_Result> lstMonthlyReport { get; set; } = new List<MonthlyReportsNewGet_Result>();
    }
}
