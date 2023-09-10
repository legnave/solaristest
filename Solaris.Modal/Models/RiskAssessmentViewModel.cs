using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;

namespace Solaris.Modal.Models
{
    public class RiskAssessmentViewModel
    {
        public string type { get; set; }
        public Guid? LocalAthorityCareID { get; set; }
        public RiskAssessmentDetailsGet_Result RiskAssessmentDetails { get; set; }
        public LocalAuthorityCareListGet_Result localAuthorityDetails { get; set; }

        public List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result> lstRiskToSelf{ get; set; } = new List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result>();


        public List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result> lstRiskToOthers { get; set; } = new List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result>();


        public List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result> lstRiskFormOthers { get; set; } = new List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result>();
        public List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result> lstRiskFormOthers1 { get; set; } = new List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result>();


        public List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result> lstRiskAccomodation { get; set; } = new List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result>();


    }
}
