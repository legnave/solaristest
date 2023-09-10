using System;
using Solaris.DAL;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;
using Solaris.Modal.Models;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class MonthlyReportsNewBLLMock : IMonthlyReportsNewBLL
    {
        public int AddUpdate(MonthlyReporsNewModel model, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public MonthlyReporsNewModel Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, DateTime? FromDate = null, DateTime? ToDate = null, DateTime? GetDate = null, bool IsShowActivity = true)
        {
            return new MonthlyReporsNewModel();
        }

        public MonthlyReporsNewModel GetDetails(int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, DateTime? FromDate = null, DateTime? ToDate = null)
        {
            return new MonthlyReporsNewModel();
        }

        public List<int?> MonthDetailsGet(Guid? LocalAuthorityCareID, int Year)
        {
            return new List<int?>();
        }

        public List<GetMonthlyReportNewAttendanceDetails_Result> MonthlyAttendanceScoreGet(Guid LocalAuthorityCareID, int ID)
        {
            return new List<GetMonthlyReportNewAttendanceDetails_Result>();
        }

        public List<int?> YearDetailsGet(Guid? LocalAuthorityCareID)
        {
            return new List<int?>();
        }
    }

}
