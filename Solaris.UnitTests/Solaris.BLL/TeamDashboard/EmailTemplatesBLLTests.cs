using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class EmailTemplatesBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfEmailTemplatesGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var emailTemplatesBLL = fixture.EmailTemplatesBLL;

                var id = 1;
                var templateId = 1;

                var result = emailTemplatesBLL.Get(id, templateId);

                Assert.IsType<List<EmailTemplatesGet_Result>>(result);
            }
        }

        [Fact]
        public async Task Insert_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var emailTemplatesBLL = fixture.EmailTemplatesBLL;

                var data = new EmailTemplatesGet_Result();
                var userId = Guid.NewGuid();

                var result = emailTemplatesBLL.Insert(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

    }
}
