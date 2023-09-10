using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class MailServerDetailsBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnMailServerDetailsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var mailServerDetailsBLL = fixture.MailServerDetailsBLL;

                var result = mailServerDetailsBLL.Get();

                Assert.IsType<MailServerDetailsGet_Result>(result);
            }
        }

        [Fact]
        public async Task insert_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var mailServerDetailsBLL = fixture.MailServerDetailsBLL;

                var data = new MailServerDetailsGet_Result();
                var userId = Guid.NewGuid();

                var result = mailServerDetailsBLL.insert(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
