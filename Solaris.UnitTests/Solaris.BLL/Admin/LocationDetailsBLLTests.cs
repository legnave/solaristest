using Xunit;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;


namespace Solaris.UnitTests.Solaris.BLL.Admin
{
    public class LocationDetailsBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfLocationDetailsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var locationDetailsDLL = fixture.LocationDetailsBLL;

                var result = locationDetailsDLL.Get(0);
                Assert.IsType<List<LocationDetailsGet_Result>>(result);
            }
        }

        [Fact]
        public async Task Add_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var locationDetailsDLL = fixture.LocationDetailsBLL;

                var data = new LocationDetailsGet_Result();

                var result = locationDetailsDLL.Add(data);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
