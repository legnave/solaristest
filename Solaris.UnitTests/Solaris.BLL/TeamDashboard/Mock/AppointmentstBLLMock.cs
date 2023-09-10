using System;
using Solaris.DAL;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class AppointmentstBLLMock : IAppointmentsBLL
    {
        public int AddUpdate(AppointmentsGet_Result data, Guid UserID, bool IsAdd)
        {
            return 1;
        }

        public int Delete(Guid ID, Guid UserID, Guid? LocalAuthorityCareID = null)
        {
            return 1;
        }

        public List<AppointmentsGet_Result> Get(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID, int? month = null, int? year = null, DateTime? date = null, DateTime? StartDate = null, DateTime? EndDate = null, int? AppType = null, bool IsShowActivity = true)
        {
            return new List<AppointmentsGet_Result>();
        }

        public List<AppointmentsGetForAlerts_Result> GetForAlerts(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID, DateTime? date = null, DateTime? StartDate = null, DateTime? EndDate = null, int? AppType = null)
        {
            return new List<AppointmentsGetForAlerts_Result>();
        }
    }
}
