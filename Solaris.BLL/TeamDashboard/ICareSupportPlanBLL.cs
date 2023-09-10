using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.TeamDashboard
{
    public interface ICareSupportPlanBLL
    {
        int AddtionalInformationAdd(CareSupportPlanAddModel model);
        int AddUpdate(CareSupportPlanAddModel model, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        List<CareSupportPlanGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID);
        List<CareSupportPlanEducationEntrollmentGet_Result> GetEducationEntrollemntDetails(Guid UserID, int? CareSupportPlanID);
        List<CareSupportPlanHealthRegistrationGet_Result> GetHealthRegistrationDetails(Guid UserID, int? CareSupportPlanID);
        List<CareSupportPlanTargetDetailsGet_Result> GetTargetDetails(Guid UserID, int? CareSupportPlanID, Guid? LocalAuthorityCareID);
    }
}