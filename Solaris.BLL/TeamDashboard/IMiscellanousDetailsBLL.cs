using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.TeamDashboard
{
    public interface IMiscellanousDetailsBLL
    {
        int AddUpdateNew(MisceliniourReportAddModel model, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        List<MiscellanousDetailsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null);
        MisceliniourReportAddModel GetByID(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null);
    }
}