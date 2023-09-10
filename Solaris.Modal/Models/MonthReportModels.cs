using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
namespace Solaris.Modal.Models
{
    public class MonthlyReportViewModels
    {
        public bool IsPublish { get; set; } = false;
        public string name { get; set; }
        public Guid LocalAuthorityCareID { get; set; }
        public string type { get; set; }
        public List<GetMonthlyAttendanceProgressionDetails_Result> lstMonthAttendanceProgression { get; set; } = new List<GetMonthlyAttendanceProgressionDetails_Result>();
        public List<ProgressionTargetsGet_Result> lstProgressionTarget = new List<ProgressionTargetsGet_Result>();
        public List<Solaris.DAL.MothlyReportDetailsGet_Result> lstMonthlyReportDetails { get; set; } = new List<MothlyReportDetailsGet_Result>();
        public GetMonthlyProgressionDetails_Result lstMonthlyProgression { get; set; } = new GetMonthlyProgressionDetails_Result();
        public Solaris.DAL.MothlyReportDetailsGet_Result monthlyReportDetails { get; set; } = new MothlyReportDetailsGet_Result();
    }

}
