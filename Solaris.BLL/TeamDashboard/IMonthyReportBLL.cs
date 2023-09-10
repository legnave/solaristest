using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.TeamDashboard
{
    public interface IMonthyReportBLL
    {
        int AddUpdate(MothlyReportDetailsGet_Result model);
        int Delete(int ID, int LocalAuthorityCareID);
        List<MothlyReportDetailsGet_Result> Get(Guid? ID, Guid? LocalAuthorityCareID);
        List<GetMonthlyAttendanceProgressionDetails_Result> GetMontlyAttendanceProgressionDetails(Guid LocalAuthorityCareID, int Month, int Year);
        List<GetMonthlyProgressionDetails_Result> GetMontlyProgressionDetails(Guid LocalAuthorityCareID, int Month, int Year);
        List<GetWeeklyAttendanceDetails_Result> MonthlyAttendanceScoreGet(Guid LocalAuthorityCareID, int ID);
    }
}