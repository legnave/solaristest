using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL
{
    public interface ISafetyPlanBLL
    {
        int AddUpdate(SafetyPlanGet_Result model, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        List<SafetyPlanGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID);
    }
}