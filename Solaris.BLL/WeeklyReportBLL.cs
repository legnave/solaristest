using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using System.Data.SqlClient;
using System.Data;
using Solaris.Modal.Models;
using System.Data.Entity.Core.Objects;
using Solaris.BLL.Admin;

namespace Solaris.BLL
{
    public class WeeklyReportBLL : IWeeklyReportBLL
    {
        public WeeklyReportModels Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, DateTime? FromDate = null, DateTime? ToDate = null, DateTime? GetDate = null, bool IsShowActivity = true)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var model = new WeeklyReportModels();
                model.lstWeeklyReport = context.WeeklyReportsGet(ID, NewID, LocalAuthorityCareID, FromDate, ToDate).ToList();
                if (ID.HasValue || NewID.HasValue)
                {
                    model.lstAppointment = context.AppointmentAttandanceDetailsGet(null, model.lstWeeklyReport.FirstOrDefault().ID, null).ToList();
                }
                if (IsShowActivity)
                    new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.WeeklyReport), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return model;
            }
        }

        public WeeklyReportModels GetDetails(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, DateTime? FromDate = null, DateTime? ToDate = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var model = new WeeklyReportModels();
                model.lstWeeklyReport = context.WeeklyReportsGet(ID, NewID, LocalAuthorityCareID, FromDate, ToDate).ToList();
                //new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.WeeklyReport), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return model;
            }
        }

        public WeeklyReportGetWithFilter_Result Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, DateTime? FromDate = null, DateTime? ToDate = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.WeeklyReportGetWithFilter(ID, LocalAuthorityCareID, FromDate, ToDate).ToList().FirstOrDefault();
                if (data == null)
                    data = new WeeklyReportGetWithFilter_Result();
                //new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.WeeklyReport), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return data;
            }
        }


        public WeeklyReportsLatestCreatedGet_Result LatestGet(Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.WeeklyReportsLatestCreatedGet(LocalAuthorityCareID).FirstOrDefault();
            }
        }

        public List<WeeklyReportsGetByMonthYear_Result> Get(int? ID, Guid? LocalAuthorityCareID, int? month, int? year)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.WeeklyReportsGetByMonthYear(ID, LocalAuthorityCareID, month, year).ToList();
            }
        }

        public int AddUpdate(WeeklyReportModels model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {

                DataTable familyTable = model.lstAppointment.ToDataTable();
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@ID", Value=model.weeklyReport.ID ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@NewID", Value=model.weeklyReport.NewID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareID", Value=model.weeklyReport.LocalAuthorityCareID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@FromDate", Value=model.weeklyReport.FromDate?? (object)DBNull.Value,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@ClientName", Value=model.weeklyReport.ClientName?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ToDate", Value=model.weeklyReport.ToDate?? (object)DBNull.Value ,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@DOB", Value=model.weeklyReport.DOB ?? (object)DBNull.Value,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@CreatedBy", Value=model.weeklyReport.CreatedBy?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@PersonalHygiene", Value=model.weeklyReport.PersonalHygiene?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@PersonalHygieneScore", Value=model.weeklyReport.PersonalHygieneScore ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@CookingScore", Value=model.weeklyReport.CookingScore,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Cooking", Value=model.weeklyReport.Cooking?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmotionalWelbeing", Value=model.weeklyReport.EmotionalWelbeing?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmotionalWelbeingScore", Value=model.weeklyReport.EmotionalWelbeingScore,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@SocialInteraction", Value=model.weeklyReport.SocialInteraction?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@SocialInteractionScore", Value=model.weeklyReport.SocialInteractionScore,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@PhysicalHealth", Value=model.weeklyReport.PhysicalHealth?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@PhysicalHealthScore", Value=model.weeklyReport.PhysicalHealthScore,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@EducationTraining", Value=model.weeklyReport.EducationTraining?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EducationTrainingScore", Value=model.weeklyReport.EducationTrainingScore,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@Employement", Value=model.weeklyReport.Employement?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmployementScore", Value=model.weeklyReport.EmployementScore,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@KeyworkDeleveredBy", Value=model.weeklyReport.KeyworkDeleveredBy?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@HoursAcrossWeek", Value=model.weeklyReport.HoursAcrossWeek ?? (object)DBNull.Value,SqlDbType = SqlDbType.Int },
                        new SqlParameter { ParameterName = "@OutcomeAction", Value=model.weeklyReport.OutcomeAction?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FollowupAction", Value=model.weeklyReport.FollowupAction?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@KeyworkSession", Value=model.weeklyReport.KeyworkSession?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsPublish", Value=model.weeklyReport.IsPublish?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ReportDueDate", Value=model.weeklyReport.ReportDueDate?? (object)DBNull.Value,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@SideNotes", Value=model.weeklyReport.SideNotes?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@GeneralBudgeting", Value=model.weeklyReport.GeneralBudgeting?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@GeneralBudgetingScore", Value=model.weeklyReport.GeneralBudgetingScore?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@CoOperationCompilance", Value=model.weeklyReport.CoOperationCompilance?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@CoOperationCompilanceScore", Value=model.weeklyReport.CoOperationCompilanceScore?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@KnowledgeOfLocalResources", Value=model.weeklyReport.KnowledgeOfLocalResources?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@KnowledgeOfLocalResourcesScore", Value=model.weeklyReport.KnowledgeOfLocalResourcesScore?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@WeeklyReportsAppointmentAttandance",Value=familyTable,SqlDbType = SqlDbType.Structured,TypeName="WeeklyReportsAppointmentAttandance"},
                        objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "WeeklyReportAddUpdate");
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.WeeklyReport), (model.weeklyReport.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(model.weeklyReport.FromDate) + "-" + Convert.ToString(model.weeklyReport.ToDate), LocalAuthorityCareID: model.weeklyReport.LocalAuthorityCareID);
                return result;

            }

        }

        public List<int?> YearDetailsGet(Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.WeeklyReportsYearDetailsGet(LocalAuthorityCareID).ToList();
            }
        }

        public List<int?> MonthDetailsGet(Guid? LocalAuthorityCareID, int Year)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.WeeklyReportsMonthDetailsGet(Year, LocalAuthorityCareID).ToList();
            }
        }

        public List<GetWeeklyAttendanceDetails_Result> WeeklyAttendanceScoreGet(Guid LocalAuthorityCareID, int ID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.GetWeeklyAttendanceDetails(LocalAuthorityCareID, ID).ToList();
                return data;
            }
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.WeeklyReportsDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.WeeklyReport), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }
    }
}
