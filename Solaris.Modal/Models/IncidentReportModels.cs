using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
    public class IncidentReportViewModels
    {
        public string viewType { get; set; }
        public string actionType { get; set; }
        public Guid LocalAuthorityCareID { get; set; }
        public LocalAuthorityCareListGet_Result localAuthorityDetails { get; set; }
        public Solaris.DAL.IncidentReportDetailsGet_Result incidentReportDetails { get; set; } = new DAL.IncidentReportDetailsGet_Result();
        public List<Solaris.DAL.IncidentReportDetailsGet_Result> lstIncidentReports { get; set; } = new List<DAL.IncidentReportDetailsGet_Result>();
        public bool IsPublish { get; set; } = false;

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string ToEmail { get; set; }
    }
}
