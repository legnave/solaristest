using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.TeamDashboard
{
    public interface IPEPReportDetailsBLL
    {
        int AddUpdate(PEPReportDetailsGet_Result data, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        List<PEPReportDetailsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null);
        int ImageInsert(PEPReportImagesGET_Result data);
    }
}