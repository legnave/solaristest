using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.TeamDashboard
{
    public interface IAppointmentsBLL
    {
        int AddUpdate(AppointmentsGet_Result data, Guid UserID, bool IsAdd);
        int Delete(Guid ID, Guid UserID, Guid? LocalAuthorityCareID = null);
        List<AppointmentsGet_Result> Get(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID, int? month = null, int? year = null, DateTime? date = null, DateTime? StartDate = null, DateTime? EndDate = null, int? AppType = null, bool IsShowActivity = true);
        List<AppointmentsGetForAlerts_Result> GetForAlerts(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID, DateTime? date = null, DateTime? StartDate = null, DateTime? EndDate = null, int? AppType = null);
    }
}