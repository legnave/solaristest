using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
  public class UpdatedSupportPlanAddModel
    {
        public string type { get; set; }
        public Guid? LocalAthorityCareID { get; set; }
        public bool IsTargetExist { get; set; }
        public LocalAuthorityCareListGet_Result localAuthorityDetails { get; set; }
        public List<UpdatedSupportPlanDetailsGet_Result> lstUpdatedSupportPlan { get; set; } = new List<UpdatedSupportPlanDetailsGet_Result>();
        public UpdatedSupportPlanDetailsGet_Result UpdatedSupportPlanDetails { get; set; } = new UpdatedSupportPlanDetailsGet_Result();
        public List<UpdatedSupportPlanTargetDetailsGet_Result> lstTargetDetails { get; set; } = new List<UpdatedSupportPlanTargetDetailsGet_Result>();
        public WeeklyReportsLatestCreatedGet_Result weeklyReports { get; set; } = new WeeklyReportsLatestCreatedGet_Result();
        public List<GetWeeklyAttendanceDetails_Result> lstWeeklyAttendanceScore { get; set; } = new List<GetWeeklyAttendanceDetails_Result>();
        public List<ProgressionTargetsGet_Result> lstProgressionTargets { get; set; } = new List<ProgressionTargetsGet_Result>();
        public Decimal AppointmentScore { get; set; }
        public bool IsPublish { get; set; } = false;
        public bool AllowDelete { get; set; } = false;
        public string ToEmail { get; set; }
        public CSPSViewModel CSPSDetails { get; set; } = new CSPSViewModel();
    }
}
