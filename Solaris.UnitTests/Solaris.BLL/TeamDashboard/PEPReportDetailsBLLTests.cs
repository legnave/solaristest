using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class PEPReportDetailsBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfPEPReportDetailsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var pEPReportDetailsBLL = fixture.PEPReportDetailsBLL;

                var id = 1;
                var userId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();

                var result = pEPReportDetailsBLL.Get(userId, id, localAuthorityCareId);

                Assert.IsType<List<PEPReportDetailsGet_Result >>(result);
            }
        }

        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var pEPReportDetailsBLL = fixture.PEPReportDetailsBLL;

                var data = new PEPReportDetailsGet_Result();
                var userId = Guid.NewGuid();

                var result = pEPReportDetailsBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task ImageInsert_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var pEPReportDetailsBLL = fixture.PEPReportDetailsBLL;

                var data = new PEPReportImagesGET_Result();

                var result = pEPReportDetailsBLL.ImageInsert(data);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }


        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var pEPReportDetailsBLL = fixture.PEPReportDetailsBLL;

                var id = 1;
                var localAuthorityCareId = 1;
                var userId = Guid.NewGuid();
                var lcId = Guid.NewGuid();

                var result = pEPReportDetailsBLL.Delete(id, localAuthorityCareId, userId, lcId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

    }
}
