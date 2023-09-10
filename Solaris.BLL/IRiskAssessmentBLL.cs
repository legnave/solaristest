using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.BLL
{
    public interface IRiskAssessmentBLL
    {
        int AddUpdate(RiskAssessmentGet_Result data, Guid UserID);
        int Delete(Guid ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        int DetailsAddUpdate(RiskAssessmentViewModel model, Guid UserID);
        List<RiskAssessmentGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID);
        List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result> GetAccomodationDetails(int? ID, Guid? RiskID, Guid? LocalAuthorityCareID);
        List<RiskAssessmentDetailsGet_Result> GetDetails(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID);
    }
}