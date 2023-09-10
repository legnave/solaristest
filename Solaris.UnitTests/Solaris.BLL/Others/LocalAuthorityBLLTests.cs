using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class LocalAuthorityBLLTests
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfLocalAuthorityGet_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var localAuthorityBLL = fixture.LocalAuthorityBLL;

                    var userId = Guid.NewGuid();
                    var newId = Guid.NewGuid();
                    var id = 1;
                    var isActive = false;
                    var isSelected = false;
                    var isShowActivity = false;
                    var localAuthorityCareId = Guid.NewGuid();

                    var result = localAuthorityBLL.Get(id, newId, isActive, isSelected, userId, isShowActivity);

                    Assert.IsType<List<LocalAuthorityGet_Result>>(result);
                }
            }

        }

        [Fact]
        public async Task GetWithUsers_WhenCalled_ShouldReturnListOfLocalAuthorityInUsersGet_Result()
        {
            {
                using (var fixture = await SolarisFixture.CreateAsync())
                {
                    var localAuthorityBLL = fixture.LocalAuthorityBLL;

                    var userId = Guid.NewGuid();

                    var result = localAuthorityBLL.GetWithUsers(userId);

                    Assert.IsType<List<LocalAuthorityInUsersGet_Result>>(result);
                }
            }

        }


        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var localAuthorityBLL = fixture.LocalAuthorityBLL;

                var data = new LocalAuthorityGet_Result();
                var userId = Guid.NewGuid();

                var result = localAuthorityBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var localAuthorityBLL = fixture.LocalAuthorityBLL;

                var id = 1;
                var userId = Guid.NewGuid();

                var result = localAuthorityBLL.Delete(id, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
