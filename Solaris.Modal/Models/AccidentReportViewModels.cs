using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
   public class AccidentReportViewModels
    {
        public string viewType { get; set; }
        public string actionType { get; set; }
        public Guid LocalAuthorityCareID { get; set; }
        public LocalAuthorityCareListGet_Result localAuthorityDetails { get; set; }
        public Solaris.DAL.AccidentReportDetailsGet_Result accidentReportDetails { get; set; } = new DAL.AccidentReportDetailsGet_Result();
        public List<Solaris.DAL.AccidentReportDetailsGet_Result> lstAccidentReports { get; set; } = new List<DAL.AccidentReportDetailsGet_Result>();
        public bool IsPublish { get; set; } = false;

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string ToEmail { get; set; }
    }
}
