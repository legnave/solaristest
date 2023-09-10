using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL
{
    public interface IDailyLogBLL
    {
        int AddReturnContent(int ID, Guid LocalAuthorityCareID, string content);
        int AddUpdate(DailyLogsGet_Result model, Guid UserID);
        List<DailyLogsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, DateTime? logDate);
        List<DailyLogsMonthWiseGet_Result> Get(Guid? LocalAuthorityCareID, int? Month, int? Year);
        List<DailyLogsGetRelaventToWeeklyReport_Result> GetReleventToWeeklyReport(Guid LocalCareAuthorityID, DateTime? StartDate = null, DateTime? EndDate = null);
    }
}