using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL
{
    public interface IIncidentReportBLL
    {
        int AddUpdate(IncidentReportDetailsGet_Result data, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        List<IncidentReportDetailsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, bool IsShowActivity = true);
        List<IncidentReportDetailsLatestPublishedGet_Result> PublishedGet(int? ID, Guid? LocalAuthorityCareID);
    }
}