using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.TeamDashboard
{
    public interface IKeyworkActivityPlannerReviewBLL
    {
        int AddUpdate(KeyworkActivtiyPlannerAddModel model, Guid UserID);
        int Delete(Guid ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        List<KeyworkActivityPlannerSessionReviewGet_Result> Get(Guid UserID, Guid? ID, Guid? KeyworkPlannerID, Guid LocalAuthorityCareID);
    }
}