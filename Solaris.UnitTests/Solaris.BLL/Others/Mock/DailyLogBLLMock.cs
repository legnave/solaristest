using Solaris.BLL;
using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.Others.Mock
{
    internal class DailyLogBLLMock : IDailyLogBLL
    {
        public int AddReturnContent(int ID, Guid LocalAuthorityCareID, string content)
        {
            return 1;
        }

        public int AddUpdate(DailyLogsGet_Result model, Guid UserID)
        {
            return 1;
        }

        public List<DailyLogsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, DateTime? logDate)
        {
            return new List<DailyLogsGet_Result>();
        }

        public List<DailyLogsMonthWiseGet_Result> Get(Guid? LocalAuthorityCareID, int? Month, int? Year)
        {
            return new List<DailyLogsMonthWiseGet_Result>();
        }

        public List<DailyLogsGetRelaventToWeeklyReport_Result> GetReleventToWeeklyReport(Guid LocalCareAuthorityID, DateTime? StartDate = null, DateTime? EndDate = null)
        {
            return new List<DailyLogsGetRelaventToWeeklyReport_Result>();
        }
    }
}
