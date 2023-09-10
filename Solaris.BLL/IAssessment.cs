using Solaris.DAL;
using System.Collections.Generic;

namespace Solaris.BLL
{
    public interface IAssessment
    {
        int AddUpdate(UserAnswer data);
        void DeleteUserAnswer(int UID);
        List<AnswerGet_Result> GetAnswer(int ARID);
        List<AnswerRequiredGet_Result> GetAnswerRequired(int QCID = 0, int QTID = 0, bool All = true);
        List<QuestionCategoryGet_Result> GetQuestionCategory();
        List<QuestionTypeGet_Result> GetQuestionType();
        List<SubAnswerGet_Result> GetSubAnswer(int AID);
        List<UserAnswerGet_Result> GetUserAnswer(int UID);
    }
}