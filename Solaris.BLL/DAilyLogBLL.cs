using Solaris.BLL.Admin;
using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.BLL
{
    public class DailyLogBLL : IDailyLogBLL
    {
        public List<DailyLogsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, DateTime? logDate)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.DailyLogsGet(ID, LocalAuthorityCareID, logDate).ToList();
                //new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.DailyLog), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID),LocalAuthorityCareID: LocalAuthorityCareID);
                return data;
            }
        }

        public List<DailyLogsMonthWiseGet_Result> Get(Guid? LocalAuthorityCareID, int? Month, int? Year)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.DailyLogsMonthWiseGet(null, LocalAuthorityCareID, Month, Year).ToList();
                return data;
            }
        }

        public int AddUpdate(DailyLogsGet_Result model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                int result = 0;
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var dailyLogDetails = context.DailyLogsGet(model.ID, null, null).FirstOrDefault();
                var data = context.DailyLogsAddUpdate(model.ID, model.LocalAuthorityCareID, model.LogDate, model.LogName, model.IsRelevent, model.Description, model.CreatedDate, model.UpdatedDate, model.StaffOnDuty, model.IsPublish, model.FileName1, model.OriginalFileName1, model.Description1, model.FileName2, model.OriginalFileName2, model.Description2, model.IsMedicalRegistration, model.IsRiskAccessed, model.IsJobReady, model.IsSelfDependent, model.IsInEducatiion, UserID, objParam);
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.DailyLog), (model.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), model.StaffOnDuty, LocalAuthorityCareID: model.LocalAuthorityCareID);
                if (model.ID == 0 && (!string.IsNullOrEmpty(model.FileName1) || !string.IsNullOrEmpty(model.FileName2)))
                {
                    new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.DailyLog), Convert.ToInt32(Activities.ImageUpload), UserID, Convert.ToString(result), model.StaffOnDuty, LocalAuthorityCareID: model.LocalAuthorityCareID);
                }
                if (model.ID > 0)
                {

                    if (dailyLogDetails != null && (!string.IsNullOrEmpty(model.FileName1) || !string.IsNullOrEmpty(model.FileName2)) && (dailyLogDetails.FileName1 != model.FileName1 || dailyLogDetails.FileName2 != model.FileName2))
                        new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.DailyLog), Convert.ToInt32(Activities.ImageUpload), UserID, Convert.ToString(result), model.StaffOnDuty, LocalAuthorityCareID: model.LocalAuthorityCareID);
                }
                return result;
            }
        }

        public List<DailyLogsGetRelaventToWeeklyReport_Result> GetReleventToWeeklyReport(Guid LocalCareAuthorityID, DateTime? StartDate = null, DateTime? EndDate = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.DailyLogsGetRelaventToWeeklyReport(LocalCareAuthorityID, StartDate, EndDate).ToList();
            }
        }

        public int AddReturnContent(int ID, Guid LocalAuthorityCareID, string content)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                int result = 0;
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var data = context.DailyLogsReturnContentAdd(ID, LocalAuthorityCareID, content, objParam);
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                return 1;
            }
        }
    }
}
