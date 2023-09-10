using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
    public class ProgressionTargetAddModel
    {
        public int ProgressionType { get; set; } = 1;
        public Guid localAuthorityCareID { get; set; }
        public List<int> lstAchievedScore { get; set; }
        public WeeklyReportsGet_Result weeklyReport { get; set; } = new WeeklyReportsGet_Result();
        public bool IsPublish { get; set; } = false;
        public List<ProgressionTargetsGet_Result> lstProgressionTargets { get; set; } = new List<ProgressionTargetsGet_Result>();
        public List<ProgressionTargetsTypesGet_Result> lstProgressionTypes { get; set; } = new List<ProgressionTargetsTypesGet_Result>();

        public WeeklyReportGetWithFilter_Result weeklyReportScore = new WeeklyReportGetWithFilter_Result();
        public bool AllowDelete { get; set; } = false;

    }

    
}
