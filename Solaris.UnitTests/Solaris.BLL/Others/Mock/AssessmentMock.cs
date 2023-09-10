using Solaris.BLL;
using Solaris.DAL;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.Others.Mock
{
    internal class AssessmentMock : IAssessment
    {
        public int AddUpdate(UserAnswer data)
        {
            return 1;
        }

        public void DeleteUserAnswer(int UID)
        {
            
        }

        public List<AnswerGet_Result> GetAnswer(int ARID)
        {
            return new List<AnswerGet_Result>();
        }

        public List<AnswerRequiredGet_Result> GetAnswerRequired(int QCID = 0, int QTID = 0, bool All = true)
        {
            return new List<AnswerRequiredGet_Result>();
        }

        public List<QuestionCategoryGet_Result> GetQuestionCategory()
        {
            return new List<QuestionCategoryGet_Result>();
        }

        public List<QuestionTypeGet_Result> GetQuestionType()
        {
            return new List<QuestionTypeGet_Result>();
        }

        public List<SubAnswerGet_Result> GetSubAnswer(int AID)
        {
            return new List<SubAnswerGet_Result>();
        }

        public List<UserAnswerGet_Result> GetUserAnswer(int UID)
        {
            return new List<UserAnswerGet_Result>();
        }
    }
}
