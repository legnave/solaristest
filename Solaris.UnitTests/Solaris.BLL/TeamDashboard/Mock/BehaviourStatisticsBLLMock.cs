using System;
using Solaris.DAL;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class BehaviourStatisticsBLLMock : IBehaviourStatisticsBLL
    {
        public int AddUpdate(BehaviourStatisticsGet_Result data)
        {
            return 1;
        }

        public List<BehaviourStatisticsGet_Result> Get(int? ID, Guid? LocalAuthorityCareID, int? weeklyReportID)
        {
            return new List<BehaviourStatisticsGet_Result>();
        }
    }
}
