using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.BLL
{
    public interface ILacReportsBLL
    {
        int AddUpdate(LacReprotAddModel model, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        List<LacReportsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null);
        List<LacReportMissingChildDatesDetailsGet_Result> GetMissingChildDates(int LacReportID);
        List<int?> YearDetailsGet(Guid? LocalAuthorityCareID);
    }
}