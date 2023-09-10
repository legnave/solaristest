using Xunit;
using System;
using Solaris.DAL;
using Solaris.Modal.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class CareSupportPlanBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfCareSupportPlanGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var careSupportPlanBLL = fixture.CareSupportPlanBLL;

                var id = 1;
                var userId = Guid.NewGuid();
                var lacalAuthorityCareId = Guid.NewGuid();

                var result = careSupportPlanBLL.Get(userId, id, lacalAuthorityCareId);

                Assert.IsType<List<CareSupportPlanGet_Result>>(result);
            }
        }

        [Fact]
        public async Task GetTargetDetails_WhenCalled_ShouldReturnListOfCareSupportPlanTargetDetailsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var careSupportPlanBLL = fixture.CareSupportPlanBLL;

                var id = 1;
                var userId = Guid.NewGuid();
                var lacalAuthorityCareId = Guid.NewGuid();

                var result = careSupportPlanBLL.GetTargetDetails(userId, id, lacalAuthorityCareId);

                Assert.IsType<List<CareSupportPlanTargetDetailsGet_Result>>(result);
            }
        }


        [Fact]
        public async Task GetEducationEntrollemntDetails_WhenCalled_ShouldReturnListOfCareSupportPlanEducationEntrollmentGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var careSupportPlanBLL = fixture.CareSupportPlanBLL;

                var id = 1;
                var userId = Guid.NewGuid();

                var result = careSupportPlanBLL.GetEducationEntrollemntDetails(userId, id);

                Assert.IsType<List<CareSupportPlanEducationEntrollmentGet_Result>>(result);
            }
        }

        [Fact]
        public async Task GetHealthRegistrationDetails_WhenCalled_ShouldReturnListOfCareSupportPlanHealthRegistrationGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var careSupportPlanBLL = fixture.CareSupportPlanBLL;

                var id = 1;
                var userId = Guid.NewGuid();

                var result = careSupportPlanBLL.GetHealthRegistrationDetails(userId, id);

                Assert.IsType<List<CareSupportPlanHealthRegistrationGet_Result>>(result);
            }
        }

        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var careSupportPlanBLL = fixture.CareSupportPlanBLL;

                var data = new CareSupportPlanAddModel();
                var userId = Guid.NewGuid();

                var result = careSupportPlanBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task AddtionalInformationAdd_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var careSupportPlanBLL = fixture.CareSupportPlanBLL;

                var data = new CareSupportPlanAddModel();

                var result = careSupportPlanBLL.AddtionalInformationAdd(data);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var careSupportPlanBLL = fixture.CareSupportPlanBLL;

                var id = 1;
                var userId = Guid.NewGuid();
                var lacalAuthorityCareId = 1;
                var LCId = Guid.NewGuid();

                var result = careSupportPlanBLL.Delete(id, lacalAuthorityCareId, userId, LCId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
