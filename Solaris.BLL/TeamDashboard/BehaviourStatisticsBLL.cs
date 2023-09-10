using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using Solaris.BLL.Admin;

namespace Solaris.BLL.TeamDashboard
{
    public class BehaviourStatisticsBLL : IBehaviourStatisticsBLL
    {
        public List<BehaviourStatisticsGet_Result> Get(int? ID, Guid? LocalAuthorityCareID, int? weeklyReportID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.BehaviourStatisticsGet(ID, LocalAuthorityCareID, weeklyReportID).ToList();
                return data;
            }
        }

        public int AddUpdate(BehaviourStatisticsGet_Result data)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var result = context.BehaviourStatisticsAddUpdate(data.ID, data.LocalAuthorityCareID, data.weeklyReportID, data.ClientName, data.BullyingOnce, data.BullyingMultiple,
                    data.FireSettingOnce, data.FireSettingMutiple, data.CriminalOnce, data.CriminalMultiple, data.PropertyOnce,
                    data.PropertyMultiple, data.IndoreOnce, data.IndoreMultiple, data.GrugDealingOnce, data.GrugDealingMultiple,
                    data.RacialAbuseonce, data.RacialAbuseMultiple, data.VerbalAbuseOnce, data.VerbalAbuseMultiple, data.ArgumentOnce,
                    data.ArgumentMultiple, data.AssaultOnce, data.AssaultMutiple, data.NonCoOperationOnce, data.NonCoOperationMutiple,
                    data.UnAthorisedAbsenceOnce, data.UnAthorisedAbsenceMultiple, data.SexulisedOnce, data.SexulisedMultiple, data.IncitingTerroristOnce, data.IncitingTerroristMultiple, data.SelfHarmOnce, data.SelfHarmMultiple, data.SuicidalOnce,
                    data.SuicidalMultiple, data.TheftOnce, data.TheftMultiple, data.IsPublish, data.DrugSubstanceUseOnce, data.DrugSubstanceUseMultiple);
                return result;
            }
        }

    }
}
