using System;
using Solaris.DAL;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class MonthyReportBLLMock : IMonthyReportBLL
    {
        public int AddUpdate(MothlyReportDetailsGet_Result model)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID)
        {
            return 1;
        }

        public List<MothlyReportDetailsGet_Result> Get(Guid? ID, Guid? LocalAuthorityCareID)
        {
            return new List<MothlyReportDetailsGet_Result>();
        }

        public List<GetMonthlyAttendanceProgressionDetails_Result> GetMontlyAttendanceProgressionDetails(Guid LocalAuthorityCareID, int Month, int Year)
        {
            return new List<GetMonthlyAttendanceProgressionDetails_Result>();
        }

        public List<GetMonthlyProgressionDetails_Result> GetMontlyProgressionDetails(Guid LocalAuthorityCareID, int Month, int Year)
        {
            return new List<GetMonthlyProgressionDetails_Result>();
        }

        public List<GetWeeklyAttendanceDetails_Result> MonthlyAttendanceScoreGet(Guid LocalAuthorityCareID, int ID)
        {
            return new List<GetWeeklyAttendanceDetails_Result>();
        }
    }

}
