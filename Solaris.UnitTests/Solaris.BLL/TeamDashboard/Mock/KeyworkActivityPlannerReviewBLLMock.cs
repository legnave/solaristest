using System;
using Solaris.DAL;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;
using Solaris.Modal.Models;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class KeyworkActivityPlannerReviewBLLMock : IKeyworkActivityPlannerReviewBLL
    {
        public int AddUpdate(KeyworkActivtiyPlannerAddModel model, Guid UserID)
        {
            return 1;
        }

        public int Delete(Guid ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public List<KeyworkActivityPlannerSessionReviewGet_Result> Get(Guid UserID, Guid? ID, Guid? KeyworkPlannerID, Guid LocalAuthorityCareID)
        {
            return new List<KeyworkActivityPlannerSessionReviewGet_Result>();
        }
    }

}
