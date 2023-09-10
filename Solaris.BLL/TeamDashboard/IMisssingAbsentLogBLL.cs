using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.TeamDashboard
{
    public interface IMisssingAbsentLogBLL
    {
        int AddUpdate(MissingAbsentLogGet_Result data, Guid UserID, bool IsAdd);
        int Delete(Guid ID, Guid UserID, Guid? LocalAuthorityCareID = null);
        List<MissingAbsentLogGet_Result> Get(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID, int? month = null, int? year = null, DateTime? date = null, bool IsShowActivity = true);
        List<int?> YearDetailsGet(Guid? LocalAuthorityCareID);
    }
}