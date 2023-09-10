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
    public class WeeklyReportTest
    {
        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var weeklyPlan = fixture.WeeklyReportBLL;

                var dt = new Guid();
                var dt2 = new WeeklyReportModels();
                var result = weeklyPlan.AddUpdate(dt2, dt);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Get_WhenCalled_ShouldReturnWeeklyReportModels()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var weeklyPlan = fixture.WeeklyReportBLL;

                var dt = new Guid();
                var date = new DateTime();
                var check = new bool();
                var result = weeklyPlan.Get(dt, 0, dt, dt, date, date, date, check);

                Assert.IsType<WeeklyReportModels>(result);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var weeklyPlan = fixture.WeeklyReportBLL;

                var dt = new Guid();
                var result = weeklyPlan.Delete(0, 0, dt, dt);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task GetDetails_WhenCalled_ShouldReturnWeeklyReportModels()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var weeklyPlan = fixture.WeeklyReportBLL;

                var dt = new Guid();
                var date = new DateTime();
                var result = weeklyPlan.GetDetails(dt, 0, dt, dt, date, date);

                Assert.IsType<WeeklyReportModels>(result);
            }
        }

        [Fact]
        public async Task LatestGet_WhenCalled_ShouldReturnWeeklyReportsLatestCreatedGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var weeklyPlan = fixture.WeeklyReportBLL;

                var dt = new Guid();
                var result = weeklyPlan.LatestGet(dt);

                Assert.IsType<WeeklyReportsLatestCreatedGet_Result>(result);
            }
        }

        [Fact]
        public async Task MonthDetailsGet_WhenCalled_ShouldReturnListInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var weeklyPlan = fixture.WeeklyReportBLL;

                var dt = new Guid();
                var result = weeklyPlan.MonthDetailsGet(dt, 0);

                Assert.IsType<List<int?>>(result);
            }
        }

        [Fact]
        public async Task WeeklyAttendanceScoreGet_WhenCalled_ShouldReturnListGetWeeklyAttendanceDetails_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var weeklyPlan = fixture.WeeklyReportBLL;

                var dt = new Guid();
                var result = weeklyPlan.WeeklyAttendanceScoreGet(dt, 0);

                Assert.IsType<List<GetWeeklyAttendanceDetails_Result>>(result);
            }
        }

        [Fact]
        public async Task YearDetailsGet_WhenCalled_ShouldReturnListGetWeeklyAttendanceDetails_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var weeklyPlan = fixture.WeeklyReportBLL;

                var dt = new Guid();
                var result = weeklyPlan.WeeklyAttendanceScoreGet(dt, 0);

                Assert.IsType<List<GetWeeklyAttendanceDetails_Result>>(result);
            }
        }

    }
}
