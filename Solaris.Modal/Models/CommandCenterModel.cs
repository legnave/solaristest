using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Solaris.Modal.Models
{
    public class CommandCenterDataModel
    {
        public int ReportType { get; set; }
        public int StaffID { get; set; }
        public Guid LocalAuthorityCareID { get; set; }
        public int DueDays { get; set; }
        public DateTime? ReportDueDate { get; set; }
        public IEnumerable<SelectListItem> lstStaff { get; set; } = new List<SelectListItem>();
        public List<Solaris.DAL.LocalAuthorityCareListGet_Result> lstLocalAuthorityCareList { get; set; }

        public List<Solaris.DAL.CommandCenterBulkReportDetailsGet_Result> lstReportData { get; set; }
    }

    public class CommandCenterReportDetails {
        public int ID { get; set; }
        public int LocalAuthorityCareID { get; set; }
        public int ReportType { get; set; }
        public DateTime? ReportDueDate { get; set; }
    }
}
