using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;
using Solaris.Modal.Models;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class UpdatedSupportPlanBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfUpdatedSupportPlanDetailsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var updatedSupportPlanBLL = fixture.UpdatedSupportPlanBLL;

                var id = 1;
                var userId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();

                var result = updatedSupportPlanBLL.Get(userId, id, localAuthorityCareId);

                Assert.IsType<List<UpdatedSupportPlanDetailsGet_Result>>(result);
            }
        }

        [Fact]
        public async Task GetTargetDetails_WhenCalled_ShouldReturnListOfUpdatedSupportPlanTargetDetailsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var updatedSupportPlanBLL = fixture.UpdatedSupportPlanBLL;

                var id = 1;
                var userId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();

                var result = updatedSupportPlanBLL.GetTargetDetails(userId, id, localAuthorityCareId);

                Assert.IsType<List<UpdatedSupportPlanTargetDetailsGet_Result>>(result);
            }
        }

        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var updatedSupportPlanBLL = fixture.UpdatedSupportPlanBLL;

                var data = new UpdatedSupportPlanAddModel();
                var userId = Guid.NewGuid();

                var result = updatedSupportPlanBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var updatedSupportPlanBLL = fixture.UpdatedSupportPlanBLL;

                var id = 1;
                var localAuthorityCareId = 1;
                var userId = Guid.NewGuid();
                var lcId = Guid.NewGuid();

                var result = updatedSupportPlanBLL.Delete(id, localAuthorityCareId, userId, lcId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

    }
}
