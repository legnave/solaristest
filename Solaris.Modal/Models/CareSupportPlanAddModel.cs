using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
namespace Solaris.Modal.Models
{
    public class CareSupportPlanAddModel
    {
        public string type { get; set; }
        public Guid? LocalAthorityCareID { get; set; }
        public bool IsTargetExist { get; set; }
        public LocalAuthorityCareListGet_Result localAuthorityDetails { get; set; }
        public List<CareSupportPlanGet_Result> lstCareSupportPlan { get; set; } = new List<CareSupportPlanGet_Result>();
        public CareSupportPlanGet_Result CareSupportPlanDetails { get; set; } = new CareSupportPlanGet_Result();
        public List<CareSupportPlanTargetDetailsGet_Result> lstTargetDetails { get; set; } = new List<CareSupportPlanTargetDetailsGet_Result>();
        public List<CareSupportPlanEducationEntrollmentGet_Result> lstEducationEntrollment { get; set; } = new List<CareSupportPlanEducationEntrollmentGet_Result>();
        public List<CareSupportPlanHealthRegistrationGet_Result> lstHealthRegistration { get; set; } = new List<CareSupportPlanHealthRegistrationGet_Result>();
        public List<NameValuePair> lstAppointmentType { get; set; } = new List<NameValuePair>();
        public List<NameValuePair> lstAppintmentStatus { get; set; } = new List<NameValuePair>();
        public bool IsPublish { get; set; } = false;
        public bool AllowDelete { get; set; } = false;
        public string ToEmail { get; set; }
        public CSPSViewModel CSPSDetails = new CSPSViewModel();
    }

    public class NameValuePair {
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
