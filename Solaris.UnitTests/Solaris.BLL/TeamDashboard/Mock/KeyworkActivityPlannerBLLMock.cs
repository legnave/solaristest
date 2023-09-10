using System;
using Solaris.DAL;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;
using Solaris.Modal.Models;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class KeyworkActivityPlannerBLLMock : IKeyworkActivityPlannerBLL
    {
        public int AddUpdate(KeyworkActivtiyPlannerAddModel model, Guid UserID)
        {
            return 1;
        }

        public int Delete(Guid ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public List<KeyworkActivityPlannerGet_Result> Get(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID)
        {
            return new List<KeyworkActivityPlannerGet_Result>();
        }

        public List<KeyworkActivityInKeyworkActivityPlannerGet_Result> GetActivityDetails(Guid? ActivityPlannerID)
        {
            return new List<KeyworkActivityInKeyworkActivityPlannerGet_Result>();
        }

        public List<KeyworkActivityDiscussionInKeyworkActivityPlannerGet_Result> GetDiscussionDetails(Guid? ActivityPlannerID)
        {
            return new List<KeyworkActivityDiscussionInKeyworkActivityPlannerGet_Result>();
        }

        public List<KeyworkActivityCountByLocalAuthorityCare_Result> SelectedKeyworkActivities(Guid LocalAuthorityCareID, int Type)
        {
            return new List<KeyworkActivityCountByLocalAuthorityCare_Result>();
        }
    }


}
