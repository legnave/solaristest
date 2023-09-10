using Solaris.BLL;
using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.UnitTests.Solaris.BLL.Others.Mock
{
    public class WeeklyReportMock : IWeeklyReportBLL
    {
        public int AddUpdate(WeeklyReportModels model, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public WeeklyReportGetWithFilter_Result Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, DateTime? FromDate = null, DateTime? ToDate = null)
        {
            return new WeeklyReportGetWithFilter_Result();
        }

        public WeeklyReportModels Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, DateTime? FromDate = null, DateTime? ToDate = null, DateTime? GetDate = null, bool IsShowActivity = true)
        {
            return new WeeklyReportModels();
        }

        public List<WeeklyReportsGetByMonthYear_Result> Get(int? ID, Guid? LocalAuthorityCareID, int? month, int? year)
        {
            return new List<WeeklyReportsGetByMonthYear_Result>();
        }

        public WeeklyReportModels GetDetails(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, DateTime? FromDate = null, DateTime? ToDate = null)
        {
            return new WeeklyReportModels();
        }

        public WeeklyReportsLatestCreatedGet_Result LatestGet(Guid? LocalAuthorityCareID)
        {
            return new WeeklyReportsLatestCreatedGet_Result();
        }

        public List<int?> MonthDetailsGet(Guid? LocalAuthorityCareID, int Year)
        {
           return new List<int?>();
        }

        public List<GetWeeklyAttendanceDetails_Result> WeeklyAttendanceScoreGet(Guid LocalAuthorityCareID, int ID)
        {
            return new List<GetWeeklyAttendanceDetails_Result>();
        }

        public List<int?> YearDetailsGet(Guid? LocalAuthorityCareID)
        {
            return new List<int?>();
        }
    }
}
