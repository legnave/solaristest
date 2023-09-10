using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class LacNotesBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfLacNotesGet_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var lacNotesBLL = fixture.LacNotesBLL;

                    var userId = Guid.NewGuid();
                    var id = 1;
                    var localAuthorityCareId = Guid.NewGuid();

                    var result = lacNotesBLL.Get(userId, id, localAuthorityCareId);

                    Assert.IsType<List<LacNotesGet_Result>>(result);
                }
            }

        }


        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var lacNotesBLL = fixture.LacNotesBLL;

                var data = new LacNotesGet_Result();
                var userId = Guid.NewGuid();

                var result = lacNotesBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var lacNotesBLL = fixture.LacNotesBLL;

                var id = 1;
                var localAuthorityCareId = 1;
                var userId = Guid.NewGuid();

                var result = lacNotesBLL.Delete(id, localAuthorityCareId, userId, null);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
