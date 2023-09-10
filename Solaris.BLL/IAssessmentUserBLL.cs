using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL
{
    public interface IAssessmentUserBLL
    {
        int AddUpdate(AssessmentUser data, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCareID);
        AssessmentUserGet_Result GetAssessmentUser(Guid UserID, int? UID, Guid? NewID = null, Guid? LocalAuthorityCareID = null);
        List<AssessmentUserGet_Result> GetAssessmentUserList(Guid? LocalAuthorityCareID);
    }
}