using Xunit;
using System;
using Solaris.Modal.Models;
using System.Threading.Tasks;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class MissingChildResourcesBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnMissingChildAddModel()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var missingChildResourcesBLL = fixture.MissingChildResourcesBLL;

                var userId = Guid.NewGuid();
                var id = 0;
                var newId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();


                var result = missingChildResourcesBLL.Get(userId, id, localAuthorityCareId, newId);

                Assert.IsType<MissingChildAddModel>(result);
            }
        }

        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var missingChildResourcesBLL = fixture.MissingChildResourcesBLL;

                var data = new MissingChildAddModel();
                var userId = Guid.NewGuid();

                var result = missingChildResourcesBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var missingChildResourcesBLL = fixture.MissingChildResourcesBLL;

                var userId = Guid.NewGuid();
                var id = 0;
                var keyPlannerId = Guid.NewGuid();
                var localAuthorityCareId = 1;

                var result = missingChildResourcesBLL.Delete(id, localAuthorityCareId, userId, keyPlannerId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

    }
}
