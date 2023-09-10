using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.BLL
{
    public interface IWeeklyReportBLL
    {
        int AddUpdate(WeeklyReportModels model, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        WeeklyReportGetWithFilter_Result Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, DateTime? FromDate = null, DateTime? ToDate = null);
        WeeklyReportModels Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, DateTime? FromDate = null, DateTime? ToDate = null, DateTime? GetDate = null, bool IsShowActivity = true);
        List<WeeklyReportsGetByMonthYear_Result> Get(int? ID, Guid? LocalAuthorityCareID, int? month, int? year);
        WeeklyReportModels GetDetails(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, DateTime? FromDate = null, DateTime? ToDate = null);
        WeeklyReportsLatestCreatedGet_Result LatestGet(Guid? LocalAuthorityCareID);
        List<int?> MonthDetailsGet(Guid? LocalAuthorityCareID, int Year);
        List<GetWeeklyAttendanceDetails_Result> WeeklyAttendanceScoreGet(Guid LocalAuthorityCareID, int ID);
        List<int?> YearDetailsGet(Guid? LocalAuthorityCareID);
    }
}