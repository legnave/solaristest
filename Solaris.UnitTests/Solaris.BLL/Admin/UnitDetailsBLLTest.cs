using Solaris.BLL.Admin;
using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Solaris.UnitTests.Solaris.BLL.Admin
{
    public class UnitDetailsBLLTest
    {

        [Fact]
        public async Task AddImages_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var unitDetailsBLL = fixture.UnitDetailsBLL;
                var data = new List<UnitDetailsImagesGet_Result>();
                var result = unitDetailsBLL.AddImages(0, data);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }


        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var unitDetailsBLL = fixture.UnitDetailsBLL;
                var data = new UnitDetailsGet_Result();
                var data2 = new Guid();
                var result = unitDetailsBLL.AddUpdate(data, data2);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }


        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var unitDetailsBLL = fixture.UnitDetailsBLL;
                var data = new Guid();
                var result = unitDetailsBLL.Delete(0, 0, data);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }


        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfUnitDetailsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var unitDetailsBLL = fixture.UnitDetailsBLL;
                var data2 = new Guid();
                var result = unitDetailsBLL.Get(data2, 0, data2);

                Assert.IsType<List<UnitDetailsGet_Result>> (result);
            }
        }

        [Fact]
        public async Task ImageDetailsGet_WhenCalled_ShouldReturnListOfUnitDetailsImagesGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var unitDetailsBLL = fixture.UnitDetailsBLL;
                var result = unitDetailsBLL.ImageDetailsGet(0);

                Assert.IsType<List<UnitDetailsImagesGet_Result>>(result);
            }
        }
    }
}
