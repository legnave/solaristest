using Xunit;
using System;
using Solaris.DAL;
using Solaris.Modal.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class MiscellanousDetailsBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfMiscellanousDetailsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var miscellanousDetailsBLL = fixture.MiscellanousDetailsBLL;

                var userId = Guid.NewGuid();
                var id = 0;
                var newId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();


                var result = miscellanousDetailsBLL.Get(userId, id, localAuthorityCareId, newId);

                Assert.IsType<List<MiscellanousDetailsGet_Result>>(result);
            }
        }

        [Fact]
        public async Task GetByID_WhenCalled_ShouldReturnMisceliniourReportAddModel()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var miscellanousDetailsBLL = fixture.MiscellanousDetailsBLL;

                var userId = Guid.NewGuid();
                var id = 0;
                var newId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();


                var result = miscellanousDetailsBLL.GetByID(userId, id, localAuthorityCareId, newId);

                Assert.IsType<MisceliniourReportAddModel>(result);
            }
        }

        [Fact]
        public async Task AddUpdateNew_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var miscellanousDetailsBLL = fixture.MiscellanousDetailsBLL;

                var data = new MisceliniourReportAddModel();
                var userId = Guid.NewGuid();

                var result = miscellanousDetailsBLL.AddUpdateNew(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var miscellanousDetailsBLL = fixture.MiscellanousDetailsBLL;

                var userId = Guid.NewGuid();
                var id = 0;
                var keyPlannerId = Guid.NewGuid();
                var localAuthorityCareId = 1;

                var result = miscellanousDetailsBLL.Delete(id, localAuthorityCareId, userId, keyPlannerId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

    }
}
