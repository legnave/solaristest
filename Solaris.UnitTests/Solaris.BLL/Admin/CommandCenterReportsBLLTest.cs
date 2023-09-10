using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Solaris.UnitTests.Solaris.BLL.Admin
{
    public class CommandCenterReportsBLLTest
    {
        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var commandCenterReportsBLL = fixture.CommandCenterReportsBLL;
                    var data = new CommandCenterReportsViewModel();
                    var data2 = new Guid();
                    var result = commandCenterReportsBLL.AddUpdate(data, data2);

                    Assert.IsType<int>(result);
                    Assert.True(result > 0);
                }
            }


            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var commandCenterReportsBLL = fixture.CommandCenterReportsBLL;

                    var localAuthorithyId = new Guid();
                    int staffId = 10, reportType = 20;
                    DateTime reportDueDate = DateTime.Now;

                    var result = commandCenterReportsBLL.AddUpdate(localAuthorithyId, staffId, reportType, reportDueDate);

                    Assert.IsType<int>(result);
                    Assert.True(result > 0);
                }
            }
        }

        [Fact]
        public async Task BulkGet_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var commandCenterReportsBLL = fixture.CommandCenterReportsBLL;
                var data = new Guid();
                var result = commandCenterReportsBLL.BulkGet(data);

                Assert.IsType<List<CommandCenterBulkReportDetailsGet_Result>>(result);
            }
        }

        [Fact]
        public async Task Get_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var commandCenterReportsBLL = fixture.CommandCenterReportsBLL;
                var data = new Guid();
                var result = commandCenterReportsBLL.Get(data, data);


                Assert.IsType<List<CommandCenterReportDetailsGet_Result>>(result);
            }

        }
    }
}
