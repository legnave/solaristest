using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
    public class LacReprotAddModel
    {
        public string viewType { get; set; }
        public bool AllowDelete { get; set; }
        public bool IsPublish { get; set; } = false;
        public Guid LocalAuthprityCareID { get; set; }
        public LacReportsGet_Result lacReportDetails { get; set; }
        public List<LacReportMissingChildDatesDetailsGet_Result> lstMissingChildDates { get; set; } = new List<LacReportMissingChildDatesDetailsGet_Result>();
    }

    public class LacReprotViewModel
    {
        public string ViewType { get; set; }
        public Guid LocalAuthorityCareID { get; set; }
        public List<int?> lstYears { get; set; } = new List<int?>();
        public List<LacReportsGet_Result> lstLacReports { get; set; } = new List<LacReportsGet_Result>();
    }
}
