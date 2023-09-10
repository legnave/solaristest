using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class AppointmentsBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfAppointmentsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var appointmentsBLL = fixture.AppointmentsBLL;

                var id = Guid.NewGuid();
                var userId = Guid.NewGuid();
                var lacalAuthorityCareId = Guid.NewGuid();

                var result = appointmentsBLL.Get(userId, id, lacalAuthorityCareId, 8, 2023, DateTime.Now, DateTime.Now.AddDays(-1), DateTime.Now.AddDays(1), null, true);

                Assert.IsType<List<AppointmentsGet_Result>>(result);
            }
        }

        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var appointmentsBLL = fixture.AppointmentsBLL;

                var data = new AppointmentsGet_Result();
                var userId = Guid.NewGuid();

                var result = appointmentsBLL.AddUpdate(data, userId, true);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var appointmentsBLL = fixture.AppointmentsBLL;

                var id = Guid.NewGuid(); ;
                var userId = Guid.NewGuid();
                var lacalAuthorityCareId = Guid.NewGuid();

                var result = appointmentsBLL.Delete(id, userId, lacalAuthorityCareId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
