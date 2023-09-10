using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.TeamDashboard
{
    public interface IKeyworkActivityPlannerBLL
    {
        int AddUpdate(KeyworkActivtiyPlannerAddModel model, Guid UserID);
        int Delete(Guid ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        List<KeyworkActivityPlannerGet_Result> Get(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID);
        List<KeyworkActivityInKeyworkActivityPlannerGet_Result> GetActivityDetails(Guid? ActivityPlannerID);
        List<KeyworkActivityDiscussionInKeyworkActivityPlannerGet_Result> GetDiscussionDetails(Guid? ActivityPlannerID);
        List<KeyworkActivityCountByLocalAuthorityCare_Result> SelectedKeyworkActivities(Guid LocalAuthorityCareID, int Type);
    }
}