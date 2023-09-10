using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Solaris.UnitTests.Solaris.BLL.Others
{
    public class ProgressionTargetsTest
    {
        [Fact]
        public async Task Get_WhenCalled_ShouldReturnListProgressionTargetsGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var progressionTargets = fixture.ProgressionTargets;

                var dt = new Guid();
                var result = progressionTargets.Get(dt);

                Assert.IsType<List<ProgressionTargetsGet_Result>>(result);
            }
        }

        [Fact]
        public async Task ProgressionTargetTypesGet_WhenCalled_ShouldReturnProgressionTargetsTypesGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var progressionTargets = fixture.ProgressionTargets;

                var result = progressionTargets.ProgressionTargetTypesGet(0);

                Assert.IsType<List<ProgressionTargetsTypesGet_Result>>(result);
            }
        }

        [Fact]
        public async Task Insert_WhenCalled_ShouldReturnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var progressionTargets = fixture.ProgressionTargets;

                var dt = new ProgressionTargetsGet_Result();
                var result = progressionTargets.Insert(dt);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }

        [Fact]
        public async Task Delete_WhenCalled_ShouldReturnListOfQuestionTypeGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var progressionTargets = fixture.ProgressionTargets;

                var dt = new Guid();
                var result = progressionTargets.Delete(dt);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }
    }
}
