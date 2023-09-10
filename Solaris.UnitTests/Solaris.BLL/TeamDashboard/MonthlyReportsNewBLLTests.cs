using Xunit;
using System;
using Solaris.DAL;
using Solaris.Modal.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class MonthlyReportsNewBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnMonthlyReporsNewModel()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var monthlyReportsNewBLL = fixture.MonthlyReportsNewBLL;

                var userId = Guid.NewGuid();
                var id = 1;
                var newId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();


                var result = monthlyReportsNewBLL.Get(userId, id, localAuthorityCareId);

                Assert.IsType<MonthlyReporsNewModel>(result);
            }
        }


        [Fact]
        public async Task GetDetails_WhenCalled_ShouldReturnMonthlyReporsNewModel()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var monthlyReportsNewBLL = fixture.MonthlyReportsNewBLL;

                var userId = Guid.NewGuid();
                var id = 1;
                var newId = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();


                var result = monthlyReportsNewBLL.GetDetails(id, localAuthorityCareId);

                Assert.IsType<MonthlyReporsNewModel>(result);
            }
        }

        [Fact]
        public async Task YearDetailsGet_WhenCalled_ShouldReturnListOfIntegers()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var monthlyReportsNewBLL = fixture.MonthlyReportsNewBLL;

                var localAuthorityCareId = Guid.NewGuid();

                var result = monthlyReportsNewBLL.YearDetailsGet(localAuthorityCareId);

                Assert.IsType<List<int?>>(result);
            }
        }


        [Fact]
        public async Task MonthDetailsGet_WhenCalled_ShouldReturnListOfIntegers()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var monthlyReportsNewBLL = fixture.MonthlyReportsNewBLL;

                var localAuthorityCareId = Guid.NewGuid();
                var year = 2000;

                var result = monthlyReportsNewBLL.MonthDetailsGet(localAuthorityCareId, year);

                Assert.IsType<List<int?>>(result);
            }
        }


        [Fact]
        public async Task MonthlyAttendanceScoreGet_WhenCalled_ShouldReturnListOfGetMonthlyReportNewAttendanceDetails_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var monthlyReportsNewBLL = fixture.MonthlyReportsNewBLL;

                var localAuthorityCareId = Guid.NewGuid();
                var id = 1;

                var result = monthlyReportsNewBLL.MonthlyAttendanceScoreGet(localAuthorityCareId, id);

                Assert.IsType<List<GetMonthlyReportNewAttendanceDetails_Result>>(result);
            }
        }

        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var monthlyReportsNewBLL = fixture.MonthlyReportsNewBLL;

                var data = new MonthlyReporsNewModel();
                var userId = Guid.NewGuid();

                var result = monthlyReportsNewBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }


        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var monthlyReportsNewBLL = fixture.MonthlyReportsNewBLL;


                var userId = Guid.NewGuid();
                var lcId = Guid.NewGuid();
                var id = 1;
                var localAuthorityCareId = 1;

                var result = monthlyReportsNewBLL.Delete(id, localAuthorityCareId, userId, lcId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

    }
}
