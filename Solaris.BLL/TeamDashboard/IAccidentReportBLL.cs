using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.TeamDashboard
{
    public interface IAccidentReportBLL
    {
        int AddUpdate(AccidentReportDetailsGet_Result data, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        List<AccidentReportDetailsGet_Result> Get(int? ID, Guid? LocalAuthorityCareID, Guid UserID, Guid? NewID = null);
        List<AccidentReportDetailsLatestPublishedGet_Result> PublishedGet(int? ID, Guid? LocalAuthorityCareID, Guid UserID);
    }
}