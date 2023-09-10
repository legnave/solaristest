using System;
using Solaris.DAL;
using Solaris.Modal.Models;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class UpdatedSupportPlanBLLMock : IUpdatedSupportPlanBLL
    {
        public int AddUpdate(UpdatedSupportPlanAddModel model, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public List<UpdatedSupportPlanDetailsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID)
        {
            return new List<UpdatedSupportPlanDetailsGet_Result>();
        }

        public List<UpdatedSupportPlanTargetDetailsGet_Result> GetTargetDetails(Guid UserID, int? ID, Guid? LocalAuthorityCareID)
        {
            return new List<UpdatedSupportPlanTargetDetailsGet_Result>();
        }
    }
}
