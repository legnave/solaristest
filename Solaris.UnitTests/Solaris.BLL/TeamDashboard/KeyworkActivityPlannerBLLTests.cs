using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;
using Solaris.Modal.Models;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class KeyworkActivityPlannerBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfKeyworkActivityPlannerGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var keyworkActivityPlannerBLL = fixture.KeyworkActivityPlannerBLL;

                var userId = Guid.NewGuid();
                var id = Guid.NewGuid();
                var keyPlannerId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();


                var result = keyworkActivityPlannerBLL.Get(userId, id, localAuthorityCareId);

                Assert.IsType<List<KeyworkActivityPlannerGet_Result>>(result);
            }
        }

        [Fact]
        public async Task GetActivityDetails_WhenCalled_ShouldReturnListOfKeyworkActivityInKeyworkActivityPlannerGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var keyworkActivityPlannerBLL = fixture.KeyworkActivityPlannerBLL;

                var userId = Guid.NewGuid();
                var id = Guid.NewGuid();
                var keyPlannerId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();


                var result = keyworkActivityPlannerBLL.GetActivityDetails(keyPlannerId);

                Assert.IsType<List<KeyworkActivityInKeyworkActivityPlannerGet_Result>>(result);
            }
        }



        [Fact]
        public async Task GetDiscussionDetails_WhenCalled_ShouldReturnListOfKeyworkActivityDiscussionInKeyworkActivityPlannerGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var keyworkActivityPlannerBLL = fixture.KeyworkActivityPlannerBLL;

                var userId = Guid.NewGuid();
                var id = Guid.NewGuid();
                var keyPlannerId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();


                var result = keyworkActivityPlannerBLL.GetDiscussionDetails(keyPlannerId);

                Assert.IsType<List<KeyworkActivityDiscussionInKeyworkActivityPlannerGet_Result>>(result);
            }
        }

        [Fact]
        public async Task SelectedKeyworkActivities_WhenCalled_ShouldReturnListOfKeyworkActivityCountByLocalAuthorityCare_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var keyworkActivityPlannerBLL = fixture.KeyworkActivityPlannerBLL;

                var userId = Guid.NewGuid();
                var id = Guid.NewGuid();
                var keyPlannerId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();


                var result = keyworkActivityPlannerBLL.SelectedKeyworkActivities(keyPlannerId, 0);

                Assert.IsType<List<KeyworkActivityCountByLocalAuthorityCare_Result>>(result);
            }
        }

        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var keyworkActivityPlannerBLL = fixture.KeyworkActivityPlannerBLL;

                var data = new KeyworkActivtiyPlannerAddModel();
                var userId = Guid.NewGuid();

                var result = keyworkActivityPlannerBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var keyworkActivityPlannerBLL = fixture.KeyworkActivityPlannerBLL;

                var userId = Guid.NewGuid();
                var id = Guid.NewGuid();
                var keyPlannerId = Guid.NewGuid();
                var localAuthorityCareId = 1;

                var result = keyworkActivityPlannerBLL.Delete(id, localAuthorityCareId, userId, keyPlannerId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

    }
}
