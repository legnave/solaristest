using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Solaris.UnitTests.Solaris.BLL.Others
{
    public class SafetyPlanTest
    {
        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnListProgressionTargetsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var safetyPlan = fixture.SafetyPlanBLL;

                var dt = new Guid();
                var dt2 = new SafetyPlanGet_Result();
                var result = safetyPlan.AddUpdate(dt2, dt);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnListProgressionTargetsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var safetyPlan = fixture.SafetyPlanBLL;

                var dt = new Guid();
                var result = safetyPlan.Delete(0, 0, dt, dt);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListProgressionTargetsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var safetyPlan = fixture.SafetyPlanBLL;

                var dt = new Guid();
                var result = safetyPlan.Get(dt, 0, dt);

                Assert.IsType<List<SafetyPlanGet_Result>>(result);
            }
        }
    }
}
