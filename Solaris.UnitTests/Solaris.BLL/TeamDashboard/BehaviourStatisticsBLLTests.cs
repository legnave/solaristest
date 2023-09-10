using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class BehaviourStatisticsBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfBehaviourStatisticsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var behaviourStatisticsBLL = fixture.BehaviourStatisticsBLL;

                var id =   1;
                var weeklyReportId = 1;
                var lacalAuthorityCareId = Guid.NewGuid();

                var result = behaviourStatisticsBLL.Get(id, lacalAuthorityCareId, weeklyReportId);

                Assert.IsType<List<BehaviourStatisticsGet_Result>>(result);
            }
        }

        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var behaviourStatisticsBLL = fixture.BehaviourStatisticsBLL;

                var data = new BehaviourStatisticsGet_Result();

                var result = behaviourStatisticsBLL.AddUpdate(data);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
