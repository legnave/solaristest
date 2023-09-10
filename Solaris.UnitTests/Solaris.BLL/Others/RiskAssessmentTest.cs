using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Solaris.UnitTests.Solaris.BLL.Others
{
    public class RiskAssessmentTest
    {
        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnListProgressionTargetsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var riskAssessment = fixture.RiskAssessmentBLL;

                var dt = new Guid();
                var dt2 = new RiskAssessmentGet_Result();
                var result = riskAssessment.AddUpdate(dt2, dt);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnListProgressionTargetsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var riskAssessment = fixture.RiskAssessmentBLL;

                var dt = new Guid();
                var result = riskAssessment.Delete(dt, 0, dt, dt);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task DetailsAddUpdate_WhenCalled_ShouldReturnListProgressionTargetsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var riskAssessment = fixture.RiskAssessmentBLL;

                var dt = new Guid();
                var dt2 = new RiskAssessmentViewModel();
                var result = riskAssessment.DetailsAddUpdate(dt2, dt);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListProgressionTargetsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var riskAssessment = fixture.RiskAssessmentBLL;

                var dt = new Guid();
                var result = riskAssessment.Get(dt, 0, dt);

                Assert.IsType<List<RiskAssessmentGet_Result>>(result);
            }
        }

        [Fact]
        public async Task GetAccomodationDetails_WhenCalled_ShouldReturnListProgressionTargetsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var riskAssessment = fixture.RiskAssessmentBLL;

                var dt = new Guid();
                var result = riskAssessment.GetAccomodationDetails(0, dt, dt);

                Assert.IsType<List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result>>(result);
            }
        }

        [Fact]
        public async Task GetDetails_WhenCalled_ShouldReturnListProgressionTargetsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var riskAssessment = fixture.RiskAssessmentBLL;

                var dt = new Guid();
                var result = riskAssessment.GetDetails(dt, dt, dt);

                Assert.IsType<List<RiskAssessmentDetailsGet_Result>>(result);
            }
        }
    }
}
