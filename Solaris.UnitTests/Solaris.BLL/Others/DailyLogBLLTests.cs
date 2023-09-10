using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class DailyLogBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfDailyLogsGet_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var dailyLogBLL = fixture.DailyLogBLL;

                    var userId = Guid.NewGuid();
                    var id = 1;
                    var localAuthorityCareId = Guid.NewGuid();

                    var result = dailyLogBLL.Get(userId, id, localAuthorityCareId, DateTime.Now);

                    Assert.IsType<List<DailyLogsGet_Result>>(result);
                }
            }

            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var dailyLogBLL = fixture.DailyLogBLL;

                    var localAuthorityCareId = Guid.NewGuid();
                    var month = 09;
                    var year = 2023;
                    var userId = Guid.NewGuid();

                    var result = dailyLogBLL.Get(localAuthorityCareId, month, year);

                    Assert.IsType<List<DailyLogsMonthWiseGet_Result>>(result);
                }
            }
            
        }


        [Fact]
        public async Task GetReleventToWeeklyReport_WhenCalled_ShouldReturnListOfDailyLogsGetRelaventToWeeklyReport_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var dailyLogBLL = fixture.DailyLogBLL;

                var localAuthorityCareId = Guid.NewGuid();

                var result = dailyLogBLL.GetReleventToWeeklyReport(localAuthorityCareId, DateTime.Now, DateTime.Now);

                Assert.IsType<List<DailyLogsGetRelaventToWeeklyReport_Result>>(result);
            }
        }



        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var dailyLogBLL = fixture.DailyLogBLL;

                var data = new DailyLogsGet_Result();
                var userId = Guid.NewGuid();

                var result = dailyLogBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }


        [Fact]
        public async Task AddReturnContent_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var dailyLogBLL = fixture.DailyLogBLL;

                var id = 1;
                var localAuthorityId = Guid.NewGuid();
                var content = "test";

                var result = dailyLogBLL.AddReturnContent(id, localAuthorityId, content);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
