using Xunit;
using Solaris.DAL;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard
{
    public class AssessmentTests
    {
        [Fact]
        public async Task GetQuestionType_WhenCalled_ShouldReturnListOfQuestionTypeGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var assessment = fixture.Assessment;

                var result = assessment.GetQuestionType();

                Assert.IsType<List<QuestionTypeGet_Result>>(result);
            }
        }

        [Fact]
        public async Task GetQuestionCategory_WhenCalled_ShouldReturnListOfQuestionTypeGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var assessment = fixture.Assessment;

                var result = assessment.GetQuestionCategory();

                Assert.IsType<List<QuestionCategoryGet_Result>>(result);
            }
        }


        [Fact]
        public async Task GetAnswer_WhenCalled_ShouldReturnListOfAnswerGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var assessment = fixture.Assessment;

                var aridId = 1;

                var result = assessment.GetAnswer(aridId);

                Assert.IsType<List<AnswerGet_Result>>(result);
            }
        }


        [Fact]
        public async Task GetAnswerRequired_WhenCalled_ShouldReturnListOfAnswerRequiredGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var assessment = fixture.Assessment;

                var qCID = 1;
                var qTID = 1;

                var result = assessment.GetAnswerRequired(qCID, qTID);

                Assert.IsType<List<AnswerRequiredGet_Result>>(result);
            }
        }

        [Fact]
        public async Task GetSubAnswer_WhenCalled_ShouldReturnListOfSubAnswerGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var assessment = fixture.Assessment;

                var aId = 1;

                var result = assessment.GetSubAnswer(aId);

                Assert.IsType<List<SubAnswerGet_Result>>(result);
            }
        }

        [Fact]
        public async Task GetUserAnswer_WhenCalled_ShouldReturnListOfUserAnswerGet_Result()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var assessment = fixture.Assessment;

                var aId = 1;

                var result = assessment.GetUserAnswer(aId);

                Assert.IsType<List<UserAnswerGet_Result>>(result);
            }
        }

        [Fact]
        public async Task AddUpdate_WhenCalled_ShouldReturnAnInteger()
        {
            using (var fixture = await SolarisFixture.CreateAsync())
            {
                var assessment = fixture.Assessment;

                var data = new UserAnswer();

                var result = assessment.AddUpdate(data);

                Assert.IsType<int>(result);
                Assert.True(result > 0);
            }
        }


    }
}
