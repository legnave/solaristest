using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class IncidentReportBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfIncidentReportDetailsGet_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var incidentReportBLL = fixture.IncidentReportBLL;

                    var userId = Guid.NewGuid();
                    var id = 1;
                    var localAuthorityCareId = Guid.NewGuid();

                    var result = incidentReportBLL.Get(userId, id, localAuthorityCareId, null);

                    Assert.IsType<List<IncidentReportDetailsGet_Result>>(result);
                }
            }

        }

        [Fact]
        public async Task PublishedGet_WhenCalled_ShouldReturnListOfIncidentReportDetailsLatestPublishedGet_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var incidentReportBLL = fixture.IncidentReportBLL;

                    var userId = Guid.NewGuid();
                    var id = 1;
                    var localAuthorityCareId = Guid.NewGuid();

                    var result = incidentReportBLL.PublishedGet(id, localAuthorityCareId);

                    Assert.IsType<List<IncidentReportDetailsLatestPublishedGet_Result>>(result);
                }
            }

        }


        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var incidentReportBLL = fixture.IncidentReportBLL;

                var data = new IncidentReportDetailsGet_Result();
                var userId = Guid.NewGuid();

                var result = incidentReportBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var incidentReportBLL = fixture.IncidentReportBLL;

                var id = 1;
                var localAuthorityCareId = 1;
                var userId = Guid.NewGuid();

                var result = incidentReportBLL.Delete(id, localAuthorityCareId, userId, null);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
