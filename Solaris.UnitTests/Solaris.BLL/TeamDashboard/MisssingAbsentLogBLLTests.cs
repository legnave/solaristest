using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class MisssingAbsentLogBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfMissingAbsentLogGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var misssingAbsentLogBLL = fixture.MisssingAbsentLogBLL;

                var userId = Guid.NewGuid();
                var id = Guid.NewGuid();
                var newId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();


                var result = misssingAbsentLogBLL.Get(userId, id, localAuthorityCareId);

                Assert.IsType<List<MissingAbsentLogGet_Result>>(result);
            }
        }

        [Fact]
        public async Task YearDetailsGet_WhenCalled_ShouldReturnListOfIntegers()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var misssingAbsentLogBLL = fixture.MisssingAbsentLogBLL;

                var localAuthorityCareId = Guid.NewGuid();

                var result = misssingAbsentLogBLL.YearDetailsGet(localAuthorityCareId);

                Assert.IsType<List<int?>>(result);
            }
        }

        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var misssingAbsentLogBLL = fixture.MisssingAbsentLogBLL;

                var data = new MissingAbsentLogGet_Result();
                var userId = Guid.NewGuid();

                var result = misssingAbsentLogBLL.AddUpdate(data, userId, true);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }


        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var misssingAbsentLogBLL = fixture.MisssingAbsentLogBLL;

                var userId = Guid.NewGuid();
                var id = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();

                var result = misssingAbsentLogBLL.Delete(id, userId, localAuthorityCareId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
