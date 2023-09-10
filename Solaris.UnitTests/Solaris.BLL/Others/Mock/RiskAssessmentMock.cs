using Solaris.BLL;
using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.UnitTests.Solaris.BLL.Others.Mock
{
    public class RiskAssessmentMock : IRiskAssessmentBLL
    {
        public int AddUpdate(RiskAssessmentGet_Result data, Guid UserID)
        {
            return 1;
        }

        public int Delete(Guid ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public int DetailsAddUpdate(RiskAssessmentViewModel model, Guid UserID)
        {
            return 1;
        }

        public List<RiskAssessmentGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID)
        {
            return new List<RiskAssessmentGet_Result>();
        }

        public List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result> GetAccomodationDetails(int? ID, Guid? RiskID, Guid? LocalAuthorityCareID)
        {
            return new List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result>();
        }

        public List<RiskAssessmentDetailsGet_Result> GetDetails(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID)
        {
            return new List<RiskAssessmentDetailsGet_Result>();
        }
    }
}
