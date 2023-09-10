using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.TeamDashboard
{
    public interface IMonthlyReportsNewBLL
    {
        int AddUpdate(MonthlyReporsNewModel model, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        MonthlyReporsNewModel Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, DateTime? FromDate = null, DateTime? ToDate = null, DateTime? GetDate = null, bool IsShowActivity = true);
        MonthlyReporsNewModel GetDetails(int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, DateTime? FromDate = null, DateTime? ToDate = null);
        List<int?> MonthDetailsGet(Guid? LocalAuthorityCareID, int Year);
        List<GetMonthlyReportNewAttendanceDetails_Result> MonthlyAttendanceScoreGet(Guid LocalAuthorityCareID, int ID);
        List<int?> YearDetailsGet(Guid? LocalAuthorityCareID);
    }
}