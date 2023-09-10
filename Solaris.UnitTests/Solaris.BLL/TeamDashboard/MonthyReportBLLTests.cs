using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class MonthyReportBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfMothlyReportDetailsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var monthyReportBLL = fixture.MonthyReportBLL;

                var id = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();


                var result = monthyReportBLL.Get(id, localAuthorityCareId);

                Assert.IsType<List<MothlyReportDetailsGet_Result>>(result);
            }
        }


        [Fact]
        public async Task GetMontlyProgressionDetails_WhenCalled_ShouldReturnListOfGetMonthlyProgressionDetails_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var monthyReportBLL = fixture.MonthyReportBLL;

                var id = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();
                int month = 10, year = 2000;
                

                var result = monthyReportBLL.GetMontlyProgressionDetails(localAuthorityCareId, month, year);

                Assert.IsType<List<GetMonthlyProgressionDetails_Result>>(result);
            }
        }

        [Fact]
        public async Task GetMontlyAttendanceProgressionDetails_WhenCalled_ShouldReturnListOfGetMonthlyAttendanceProgressionDetails_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var monthyReportBLL = fixture.MonthyReportBLL;

                var id = Guid.NewGuid();
                var localAuthorityCareId = Guid.NewGuid();
                int month = 10, year = 2000;


                var result = monthyReportBLL.GetMontlyAttendanceProgressionDetails(localAuthorityCareId, month, year);

                Assert.IsType<List<GetMonthlyAttendanceProgressionDetails_Result>>(result);
            }
        }




        [Fact]
        public async Task MonthlyAttendanceScoreGet_WhenCalled_ShouldReturnListOfGetWeeklyAttendanceDetails_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var monthyReportBLL = fixture.MonthyReportBLL;

                var localAuthorityCareId = Guid.NewGuid();
                int id = 10;


                var result = monthyReportBLL.MonthlyAttendanceScoreGet(localAuthorityCareId, id);

                Assert.IsType<List<GetWeeklyAttendanceDetails_Result>>(result);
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
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var monthyReportBLL = fixture.MonthyReportBLL;

                var data = new MothlyReportDetailsGet_Result();

                var result = monthyReportBLL.AddUpdate(data);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }


        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var monthyReportBLL = fixture.MonthyReportBLL;


                var id = 1;
                var localAuthorityCareId = 1;

                var result = monthyReportBLL.Delete(id, localAuthorityCareId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

    }
}
