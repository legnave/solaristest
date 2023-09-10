using Solaris.BLL.Admin;
using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.BLL.TeamDashboard
{
    public class AppointmentsBLL : IAppointmentsBLL
    {
        public List<AppointmentsGet_Result> Get(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID, int? month = null, int? year = null, DateTime? date = null, DateTime? StartDate = null, DateTime? EndDate = null, int? AppType = null, bool IsShowActivity = true)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                if (IsShowActivity)
                    new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Appointments), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return context.AppointmentsGet(ID, LocalAuthorityCareID, month, year, date, StartDate, EndDate, AppType).ToList();
            }
        }

        public List<AppointmentsGetForAlerts_Result> GetForAlerts(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID, DateTime? date = null, DateTime? StartDate = null, DateTime? EndDate = null, int? AppType = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                //new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Appointments), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID),LocalAuthorityCareID:LocalAuthorityCareID);
                return context.AppointmentsGetForAlerts(ID, LocalAuthorityCareID, StartDate, EndDate, AppType).ToList();
            }
        }

        public int AddUpdate(AppointmentsGet_Result data, Guid UserID, bool IsAdd)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.AppointmentsAddUpdate(data.ID, data.LocalAuthorityCareID, data.Title, data.Date, data.StaffName, data.AppointmentWithWho, data.Address, data.AccompaniedByWho, data.Notes, data.Type, UserID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                if (!IsAdd)
                {
                    if (data.Type == 1)
                        new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Appointments), Convert.ToInt32(Activities.EditedBooked), UserID, Convert.ToString(data.ID), Convert.ToString(data.Title), LocalAuthorityCareID: data.LocalAuthorityCareID);
                    else if (data.Type == 2)
                        new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Appointments), Convert.ToInt32(Activities.EditedAttended), UserID, Convert.ToString(data.ID), Convert.ToString(data.Title), LocalAuthorityCareID: data.LocalAuthorityCareID);
                    else if (data.Type == 3)
                        new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Appointments), Convert.ToInt32(Activities.EditedMissed), UserID, Convert.ToString(data.ID), Convert.ToString(data.Title), LocalAuthorityCareID: data.LocalAuthorityCareID);
                    else if (data.Type == 4)
                        new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Appointments), Convert.ToInt32(Activities.EditedDeliberatelyMissed), UserID, Convert.ToString(data.ID), Convert.ToString(data.Title), LocalAuthorityCareID: data.LocalAuthorityCareID);
                    else if (data.Type == 5)
                        new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Appointments), Convert.ToInt32(Activities.EdditedCancelled), UserID, Convert.ToString(data.ID), Convert.ToString(data.Title), LocalAuthorityCareID: data.LocalAuthorityCareID);
                }
                else
                    new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Appointments), (!IsAdd ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(data.ID), Convert.ToString(data.Title), LocalAuthorityCareID: data.LocalAuthorityCareID);
                return result;
            }
        }

        public int Delete(Guid ID, Guid UserID, Guid? LocalAuthorityCareID = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.AppointmentsDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Appointments), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LocalAuthorityCareID);
                return result;
            }
        }
    }
}
