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
    public class MisssingAbsentLogBLL : IMisssingAbsentLogBLL
    {
        public List<MissingAbsentLogGet_Result> Get(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID, int? month = null, int? year = null, DateTime? date = null, bool IsShowActivity = true)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                if (IsShowActivity)
                    new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.MissingAbsentLog), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return context.MissingAbsentLogGet(ID, LocalAuthorityCareID, month, year, date).ToList();
            }
        }

        public int AddUpdate(MissingAbsentLogGet_Result data, Guid UserID, bool IsAdd)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.MissingAbsentLogAddUpdate(data.ID, data.LocalAuthorityCareID, data.LogDate, data.Status, data.IsMissing, data.MissingReference, data.MissingPoliceCADNumber, data.IsSleptAtUnit, data.IsUnAuthoriseAbsence, data.UnAuthoriseAbsenceReference, data.UnAuthoriseAbsencePoliceCAD, data.IsAuthoriseAbsence, data.ReturnDate, data.MissingType, data.IsReturned, data.ReturnTime, data.IsFit, false, data.AuthorisedBy, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.MissingAbsentLog), (IsAdd ? Convert.ToInt32(Activities.Add) : Convert.ToInt32(Activities.Edit)), UserID, Convert.ToString(result), Convert.ToString(data.LogDate), LocalAuthorityCareID: data.LocalAuthorityCareID);
                return result;
            }
        }

        public int Delete(Guid ID, Guid UserID, Guid? LocalAuthorityCareID = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.MissingAbsentLogDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }

                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.MissingAbsentLog), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LocalAuthorityCareID);
                return result;
            }
        }
        public List<int?> YearDetailsGet(Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.MissingAbsentLogYearDetailsGet(LocalAuthorityCareID).ToList();
            }
        }
    }
}
