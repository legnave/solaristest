using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.Account
{
    public class SettingDetailsBLLTests
    {
        [Fact]
        public async Task Get_WhenCalledWithEmptykeyValue_ShouldReturnEmptyListOfSettings()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var settingDetailsBLL = fixture.SettingDetailsBLL;

                var result = settingDetailsBLL.Get();

                Assert.Empty(result);
            }
        }

        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfSettings()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var settingDetailsBLL = fixture.SettingDetailsBLL;
                var key = "test";

                var result = settingDetailsBLL.Get(key);

                Assert.NotNull(result);
                Assert.IsType<List<SettingDetailsGet_Result>>(result);
            }
        }

        [Fact]
        public async Task Update_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var settingDetailsBLL = fixture.SettingDetailsBLL;
                var data = new SettingDetailsGet_Result()
                {
                    ID = 1,
                    KeyName = "Test",
                    Description = "Test",
                    Value = "Test"
                };
                var userId = Guid.NewGuid();

                var result = settingDetailsBLL.Update(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
