using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using System.Data.Entity.Core.Objects;

namespace Solaris.BLL.TeamDashboard
{
    public class MonthyReportBLL : IMonthyReportBLL
    {
        public List<Solaris.DAL.MothlyReportDetailsGet_Result> Get(Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.MothlyReportDetailsGet(null, ID, LocalAuthorityCareID).ToList();
                return data;
            }
        }

        public int AddUpdate(MothlyReportDetailsGet_Result model)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.MothlyReportDetailsAddUpdate(model.ID1, model.ID, model.LocalAuthorityCareID, model.CreatedBy, model.Month, model.Year, model.Overview, model.Achievements, model.SkillInNeedOfSupport, model.PlanedActionForImprovements, model.IsPublish, model.ReportDueDate, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                return result;
            }
        }

        public List<GetMonthlyProgressionDetails_Result> GetMontlyProgressionDetails(Guid LocalAuthorityCareID, int Month, int Year)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var result = context.GetMonthlyProgressionDetails(Month, Year, LocalAuthorityCareID).ToList();
                return result;
            }
        }

        public List<GetWeeklyAttendanceDetails_Result> MonthlyAttendanceScoreGet(Guid LocalAuthorityCareID, int ID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.GetWeeklyAttendanceDetails(LocalAuthorityCareID, ID).ToList();
                return data;
            }
        }
        public List<GetMonthlyAttendanceProgressionDetails_Result> GetMontlyAttendanceProgressionDetails(Guid LocalAuthorityCareID, int Month, int Year)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var result = context.GetMonthlyAttendanceProgressionDetails(Month, Year, LocalAuthorityCareID).ToList();
                return result;
            }
        }

        public int Delete(int ID, int LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.MothlyReportDetailsDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    return Convert.ToInt32(objParam.Value);
                }
                return 0;
            }
        }
    }
}
