using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.BLL
{
    public class Assessment : IAssessment
    {
        public List<QuestionTypeGet_Result> GetQuestionType()
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.QuestionTypeGet().ToList();
            }
        }

        public List<QuestionCategoryGet_Result> GetQuestionCategory()
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.QuestionCategoryGet().ToList();
            }
        }

        public List<AnswerGet_Result> GetAnswer(int ARID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.AnswerGet(ARID).ToList();
            }
        }

        public List<AnswerRequiredGet_Result> GetAnswerRequired(int QCID = 0, int QTID = 0, bool All = true)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.AnswerRequiredGet(QCID, QTID, All).ToList();
            }
        }

        public List<SubAnswerGet_Result> GetSubAnswer(int AID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.SubAnswerGet(AID).ToList();
            }
        }

        public int AddUpdate(UserAnswer data)
        {
            using (SolarisDataContext context = new DAL.SolarisDataContext())
            {
                var result = context.UserAnswerAddUpdate(data.UAID, data.QCID, data.QTID, data.AID, data.SAID, data.UserID);
                return result;
            }
        }

        public List<UserAnswerGet_Result> GetUserAnswer(int UID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.UserAnswerGet(UID).ToList();
            }
        }

        public void DeleteUserAnswer(int UID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                context.UserAnswerDelete(UID);
            }
        }

    }
}
