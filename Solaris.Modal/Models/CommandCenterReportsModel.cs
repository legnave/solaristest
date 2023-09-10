using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using System.Web.Mvc;

namespace Solaris.Modal.Models
{
    public class CommandCenterReportsViewModel
    {      
        public string viewType { get; set; }
        public Guid LocalAuthorityCareID { get; set; }
        public IEnumerable<SelectListItem> lstStaffDetails { get; set; } = new List<SelectListItem>();
        public List<CommandCenterReportDetailsGet_Result> lstReportDetails { get; set; } = new List<CommandCenterReportDetailsGet_Result>();
    }
}
