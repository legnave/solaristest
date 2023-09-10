using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Solaris.Modal.Models
{
    public class DailyLogAddModel
    {
        public string Logo { get; set; }
        public string Photo { get; set; }
        public string Name { get; set; }
        public Guid? LocalAuthorityCareID { get; set; }
        public string UnitName { get; set; }
        public string StaffOnDuty { get; set; }
        public DateTime searchDate { get; set; } = DateTime.Now;
        public DailyLogsGet_Result dailyLog { get; set; } = new DailyLogsGet_Result();
        public List<DailyLogsGet_Result> lstDailyLog { get; set; } = new List<DailyLogsGet_Result>();
        public IEnumerable<SelectListItem> LocalAuthorityCareList { get; set; } = new List<SelectListItem>();
        public LocalAuthorityCareListGet_Result LocalAuthorityDetails { get; set; } = new LocalAuthorityCareListGet_Result();
        public bool IsPublish { get; set; } = false;

        [Required]
        //[EmailAddress(ErrorMessage = "Invalid email address")]
        [RegularExpression("^ *[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6} *$", ErrorMessage = "Invalid email address")]
        public string ToEmail { get; set; }
        public int ID { get; set; }
        public string logDate{ get; set; }
        public bool IsDaySearch { get; set; }
        public bool IsPrint { get; set; } = false;
        public bool IsCurrentAppointments { get; set; } = false;
        public Guid? AppintmentID { get; set; }
        public bool IsCurrentMissingLog { get; set; } = false;
        public Guid? MissingLogID { get; set; }
    }


}
