using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class AccidentReportBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnAccidentReportDetailsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var accidentReportBLL = fixture.AccidentReportBLL;

                var id = 1;
                var userId = Guid.NewGuid();
                var lacalAuthorityCareId = Guid.NewGuid();
                var newId = Guid.NewGuid();

                var result = accidentReportBLL.Get(id, lacalAuthorityCareId, userId, newId);

                Assert.IsType<List<AccidentReportDetailsGet_Result>>(result);
            }
        }

        [Fact]
        public async Task PublishedGet_WhenCalled_ShouldReturnListOfAccidentReportDetailsLatestPublishedGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var accidentReportBLL = fixture.AccidentReportBLL;

                var id = 1;
                var userId = Guid.NewGuid();
                var lacalAuthorityCareId = Guid.NewGuid();

                var result = accidentReportBLL.PublishedGet(id, lacalAuthorityCareId, userId);

                Assert.IsType<List<AccidentReportDetailsLatestPublishedGet_Result>> (result);
            }
        }

        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var accidentReportBLL = fixture.AccidentReportBLL;

                var data = new AccidentReportDetailsGet_Result();
                var userId = Guid.NewGuid();

                var result = accidentReportBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var accidentReportBLL = fixture.AccidentReportBLL;

                var id = 1;
                var userId = Guid.NewGuid();
                var newId = Guid.NewGuid();
                var lacalAuthorityCareId = 1;

                var result = accidentReportBLL.Delete(id, lacalAuthorityCareId, userId, newId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
