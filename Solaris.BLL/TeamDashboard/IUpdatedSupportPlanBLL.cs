using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.TeamDashboard
{
    public interface IUpdatedSupportPlanBLL
    {
        int AddUpdate(UpdatedSupportPlanAddModel model, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        List<UpdatedSupportPlanDetailsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID);
        List<UpdatedSupportPlanTargetDetailsGet_Result> GetTargetDetails(Guid UserID, int? ID, Guid? LocalAuthorityCareID);
    }
}