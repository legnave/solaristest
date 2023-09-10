using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.TeamDashboard
{
    public interface IBehaviourStatisticsBLL
    {
        int AddUpdate(BehaviourStatisticsGet_Result data);
        List<BehaviourStatisticsGet_Result> Get(int? ID, Guid? LocalAuthorityCareID, int? weeklyReportID);
    }
}