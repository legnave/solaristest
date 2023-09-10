using Xunit;
using System;
using Solaris.DAL;
using Solaris.Modal.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class KeyworkActivityPlannerReviewBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfKeyworkActivityPlannerSessionReviewGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var keyworkActivityPlannerReviewBLL = fixture.KeyworkActivityPlannerReviewBLL;

                var userId = Guid.NewGuid();
                var id = Guid.NewGuid();
                var keyPlannerId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();


                var result = keyworkActivityPlannerReviewBLL.Get(userId, id, keyPlannerId, localAuthorityCareId);

                Assert.IsType<List<KeyworkActivityPlannerSessionReviewGet_Result>>(result);
            }
        }

        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var keyworkActivityPlannerReviewBLL = fixture.KeyworkActivityPlannerReviewBLL;

                var data = new KeyworkActivtiyPlannerAddModel();
                var userId = Guid.NewGuid();

                var result = keyworkActivityPlannerReviewBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var keyworkActivityPlannerReviewBLL = fixture.KeyworkActivityPlannerReviewBLL;

                var userId = Guid.NewGuid();
                var id = Guid.NewGuid();
                var keyPlannerId = Guid.NewGuid();
                var localAuthorityCareId = 1;

                var result = keyworkActivityPlannerReviewBLL.Delete(id, localAuthorityCareId, userId, keyPlannerId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

    }
}
