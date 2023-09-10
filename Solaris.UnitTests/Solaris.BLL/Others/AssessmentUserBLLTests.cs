using Xunit;
using System;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class AssessmentUserBLLTests
    {
        [Fact]
        public async Task GetAssessmentUser_WhenCalled_ShouldReturnAssessmentUserGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var assessmentUserBLL = fixture.AssessmentUserBLL;

                var userId = Guid.NewGuid();
                var uId = 1;
                var result = assessmentUserBLL.GetAssessmentUser(userId, uId);

                Assert.IsType<AssessmentUserGet_Result>(result);
            }
        }

        [Fact]
        public async Task GetAssessmentUserList_WhenCalled_ShouldReturnListOfAssessmentUserGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var assessmentUserBLL = fixture.AssessmentUserBLL;

                var localAuthorityId = Guid.NewGuid();

                var result = assessmentUserBLL.GetAssessmentUserList(localAuthorityId);

                Assert.IsType<List<AssessmentUserGet_Result>>(result);
            }
        }
        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var assessmentUserBLL = fixture.AssessmentUserBLL;

                var data = new AssessmentUser();
                var userId = Guid.NewGuid();

                var result = assessmentUserBLL.AddUpdate(data, userId);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var assessmentUserBLL = fixture.AssessmentUserBLL;

                var userId = Guid.NewGuid();
                var localAuthorityId = 1;
                var id = 1;

                var result = assessmentUserBLL.Delete(id, localAuthorityId, userId, null);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }


    }
}
