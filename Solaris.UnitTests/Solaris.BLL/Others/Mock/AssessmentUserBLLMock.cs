using Solaris.BLL;
using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.Others.Mock
{
    internal class AssessmentUserBLLMock : IAssessmentUserBLL
    {
        public int AddUpdate(AssessmentUser data, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCareID)
        {
            return 1;
        }

        public AssessmentUserGet_Result GetAssessmentUser(Guid UserID, int? UID, Guid? NewID = null, Guid? LocalAuthorityCareID = null)
        {
            return new AssessmentUserGet_Result();
        }

        public List<AssessmentUserGet_Result> GetAssessmentUserList(Guid? LocalAuthorityCareID)
        {
            return new List<AssessmentUserGet_Result>();
        }
    }
}
