using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Solaris.UnitTests.Solaris.BLL.Admin.Mock
{
    public class ActivityLogBLLTest
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfActivityLogWithPagination_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var activityLogBLL = fixture.ActivityLogBLL;

                var result = activityLogBLL.Get(0, 0, 0, out int total);

                Assert.True(total > 0);
                Assert.IsType<List<ActivityLogWithPagination_Result>>(result);
            }
        }

        [Fact]
        public async Task Add_WhenCalled_ShouldReturnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var activityLogBLL = fixture.ActivityLogBLL;
                var data2 = new Guid();
                var result = activityLogBLL.Add(0, 0, data2, "", "" );

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task GetEmailLog_WhenCalled_ShouldReturnListOfActivityEmailLogWithPagination_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var activityLogBLL = fixture.ActivityLogBLL;

                var data = new LocationDetailsGet_Result();

                var result = activityLogBLL.GetEmailLog(0, 0, 0, out int total);

                Assert.True(total > 0);
                Assert.IsType<List<ActivityEmailLogWithPagination_Result>>(result);
            }
        }
    }
}
