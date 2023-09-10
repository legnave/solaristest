using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Solaris.UnitTests.Solaris.BLL.Admin
{
    public class StaffDetailsBLLTests
    {
        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var staffDetailsDLL = fixture.StaffDetailsBLL;
                var data = new StaffDetailsGet_Result();
                var data2 = new Guid();
                var result = staffDetailsDLL.AddUpdate(data, data2);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var staffDetailsDLL = fixture.StaffDetailsBLL;
                var data2 = new Guid();
                var result = staffDetailsDLL.Delete(0, 0, data2);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfStaffDetailsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var staffDetailsDLL = fixture.StaffDetailsBLL;
                var data2 = new Guid();
                var result = staffDetailsDLL.Get(data2, 0, data2);

                Assert.IsType<List<StaffDetailsGet_Result>>(result);
            }
        }
    }
}
