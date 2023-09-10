using Xunit;
using System;
using Solaris.DAL;
using Solaris.Modal.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.Account
{
    public class UserDetailsBLLTests
    {
        [Fact]
        public async Task GetModuleDetails_WhenCalled_ShouldReturnListOfModuleDetails()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var userDetailsBLL = fixture.UserDetailsBLL;

                var result = userDetailsBLL.GetModuleDetails();

                Assert.NotNull(result);
                Assert.IsType<List<ModuleDetailsGet_Result>>(result);
            }
        }

        [Fact]
        public async Task AuthenticateUser_WhenCalled_ShouldReturnAuthenticateUser_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var userDetailsBLL = fixture.UserDetailsBLL;

                var loginModel = new LoginModal() { UserName = "Test" };

                var result = userDetailsBLL.AuthenticateUser(loginModel);

                Assert.NotNull(result);
                Assert.IsType<AuthenticateUser_Result>(result);
            }
        }

        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListOfUserDetailsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var userDetailsBLL = fixture.UserDetailsBLL;

                var userId = Guid.NewGuid();
                var id = Guid.NewGuid();
                var username = "test";

                var result = userDetailsBLL.Get(userId, id, username);

                Assert.NotNull(result);
                Assert.IsType<List<UserDetailsGet_Result>>(result);
            }
        }

        [Fact]
        public async Task NewGet_WhenCalled_ShouldReturnListOfUserDetailsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var userDetailsBLL = fixture.UserDetailsBLL;

                var userId = Guid.NewGuid();
                var id = Guid.NewGuid();
                var username = "test";

                var result = userDetailsBLL.Get(userId, id, username);

                Assert.NotNull(result);
                Assert.IsType<List<UserDetailsGet_Result>>(result);
            }
        }

        [Fact]
        public async Task UsersPermissionGet_WhenCalled_ShouldReturnListOfUserDetailsWithPermissionGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var userDetailsBLL = fixture.UserDetailsBLL;

                var localAuthorityCardId = Guid.NewGuid();
                var id = Guid.NewGuid();
                var moduleId = 12;

                var result = userDetailsBLL.UsersPermissionGet(id, moduleId, localAuthorityCardId);

                Assert.NotNull(result);
                Assert.IsType<List<UserDetailsWithPermissionGet_Result>>(result);
            }
        }

        [Fact]
        public async Task Add_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var userDetailsBLL = fixture.UserDetailsBLL;

                var userId = Guid.NewGuid();
                var userDetailsModel = new UserDetailsModel();

                var result = userDetailsBLL.Add(userDetailsModel, userId);

                Assert.NotNull(result);
                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Update_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var userDetailsBLL = fixture.UserDetailsBLL;

                var userId = Guid.NewGuid();
                var userDetailsModel = new UserDetailsModel();

                var result = userDetailsBLL.Update(userDetailsModel, userId);

                Assert.NotNull(result);
                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var userDetailsBLL = fixture.UserDetailsBLL;

                var userId = Guid.NewGuid();
                var id = Guid.NewGuid();
                int localAuthorityCareId = 10;

                var result = userDetailsBLL.Delete(id, localAuthorityCareId, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
