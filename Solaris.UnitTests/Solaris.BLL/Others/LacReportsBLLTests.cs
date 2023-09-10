using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;
using Solaris.Modal.Models;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class LacReportsBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfLacReportsGet_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var lacReportsBLL = fixture.LacReportsBLL;

                    var userId = Guid.NewGuid();
                    var id = 1;
                    var localAuthorityCareId = Guid.NewGuid();

                    var result = lacReportsBLL.Get(userId, id, localAuthorityCareId);

                    Assert.IsType<List<LacReportsGet_Result>>(result);
                }
            }

        }

        [Fact]
        public async Task GetMissingChildDates_WhenCalled_ShouldReturnListOfLacReportMissingChildDatesDetailsGet_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var lacReportsBLL = fixture.LacReportsBLL;

                    var id = 1;

                    var result = lacReportsBLL.GetMissingChildDates(id);

                    Assert.IsType<List<LacReportMissingChildDatesDetailsGet_Result>>(result);
                }
            }

        }


        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var lacReportsBLL = fixture.LacReportsBLL;

                var data = new LacReprotAddModel();
                var userId = Guid.NewGuid();

                var result = lacReportsBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var lacReportsBLL = fixture.LacReportsBLL;

                var id = 1;
                var localAuthorityCareId = 1;
                var userId = Guid.NewGuid();

                var result = lacReportsBLL.Delete(id, localAuthorityCareId, userId, null);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task YearDetailsGet_WhenCalled_ShouldReturnAListOfIntegers()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var lacReportsBLL = fixture.LacReportsBLL;

                var localAuthorityCareId = Guid.NewGuid();

                var result = lacReportsBLL.YearDetailsGet(localAuthorityCareId);

                Assert.IsType<List<int?>>(result);

            }
        }
    }
}
