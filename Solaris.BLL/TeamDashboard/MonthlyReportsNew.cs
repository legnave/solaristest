using Solaris.BLL.Admin;
using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.BLL.TeamDashboard
{
    public class MonthlyReportsNewBLL : IMonthlyReportsNewBLL
    {
        public MonthlyReporsNewModel Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, DateTime? FromDate = null, DateTime? ToDate = null, DateTime? GetDate = null, bool IsShowActivity = true)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var model = new MonthlyReporsNewModel();
                model.lstMonthlyReport = context.MonthlyReportsNewGet(ID, NewID, LocalAuthorityCareID, FromDate, ToDate).ToList();
                if (ID.HasValue || NewID.HasValue)
                {
                    model.lstAppointment = context.MonthlyReportsNewAttandanceDetailsGet(null, model.lstMonthlyReport.FirstOrDefault().ID, null).ToList();
                }
                if (IsShowActivity)
                    new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.MonthlyReport), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return model;
            }
        }

        public MonthlyReporsNewModel GetDetails(int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, DateTime? FromDate = null, DateTime? ToDate = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var model = new MonthlyReporsNewModel();
                model.lstMonthlyReport = context.MonthlyReportsNewGet(ID, NewID, LocalAuthorityCareID, FromDate, ToDate).ToList();

                return model;
            }
        }

        //public WeeklyReportGetWithFilter_Result Get(int? ID, Guid? LocalAuthorityCareID, DateTime? FromDate = null, DateTime? ToDate = null)
        //{
        //    using (SolarisDataContext context = new SolarisDataContext())
        //    {
        //        var data = context.Month(ID, LocalAuthorityCareID, FromDate, ToDate).ToList().FirstOrDefault();
        //        if (data == null)
        //            data = new WeeklyReportGetWithFilter_Result();
        //        return data;
        //    }
        //}

        public List<int?> YearDetailsGet(Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.MonthlyReportNewYearDetailsGet(LocalAuthorityCareID).ToList();
            }
        }

        public List<int?> MonthDetailsGet(Guid? LocalAuthorityCareID, int Year)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.MonthlyReportsNewMonthDetailsGet(Year, LocalAuthorityCareID).ToList();
            }
        }

        public int AddUpdate(MonthlyReporsNewModel model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {

                DataTable familyTable = model.lstAppointment.ToDataTable();
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@ID", Value=model.monthlyReport.ID ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@NewID", Value=model.monthlyReport.NewID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareID", Value=model.monthlyReport.LocalAuthorityCareID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@FromDate", Value=model.monthlyReport.FromDate?? (object)DBNull.Value,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@ClientName", Value=model.monthlyReport.ClientName?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ToDate", Value=model.monthlyReport.ToDate?? (object)DBNull.Value ,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@DOB", Value=model.monthlyReport.DOB ?? (object)DBNull.Value,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@CreatedBy", Value=model.monthlyReport.CreatedBy?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@PersonalHygiene", Value=model.monthlyReport.PersonalHygiene?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@PersonalHygieneScore", Value=model.monthlyReport.PersonalHygieneScore ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@CookingScore", Value=model.monthlyReport.CookingScore,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Cooking", Value=model.monthlyReport.Cooking?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmotionalWelbeing", Value=model.monthlyReport.EmotionalWelbeing?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmotionalWelbeingScore", Value=model.monthlyReport.EmotionalWelbeingScore,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@SocialInteraction", Value=model.monthlyReport.SocialInteraction?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@SocialInteractionScore", Value=model.monthlyReport.SocialInteractionScore,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@PhysicalHealth", Value=model.monthlyReport.PhysicalHealth?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@PhysicalHealthScore", Value=model.monthlyReport.PhysicalHealthScore,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@EducationTraining", Value=model.monthlyReport.EducationTraining?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EducationTrainingScore", Value=model.monthlyReport.EducationTrainingScore,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@Employement", Value=model.monthlyReport.Employement?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmployementScore", Value=model.monthlyReport.EmployementScore,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@KeyworkDeleveredBy", Value=model.monthlyReport.KeyworkDeleveredBy?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@HoursAcrossWeek", Value=model.monthlyReport.HoursAcrossWeek ?? (object)DBNull.Value,SqlDbType = SqlDbType.Int },
                        new SqlParameter { ParameterName = "@OutcomeAction", Value=model.monthlyReport.OutcomeAction?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FollowupAction", Value=model.monthlyReport.FollowupAction?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@KeyworkSession", Value=model.monthlyReport.KeyworkSession?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsPublish", Value=model.monthlyReport.IsPublish?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ReportDueDate", Value=model.monthlyReport.ReportDueDate?? (object)DBNull.Value,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@SideNotes", Value=model.monthlyReport.SideNotes?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@GeneralBudgeting", Value=model.monthlyReport.GeneralBudgeting?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@GeneralBudgetingScore", Value=model.monthlyReport.GeneralBudgetingScore?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@CoOperationCompilance", Value=model.monthlyReport.CoOperationCompilance?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@CoOperationCompilanceScore", Value=model.monthlyReport.CoOperationCompilanceScore?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@KnowledgeOfLocalResources", Value=model.monthlyReport.KnowledgeOfLocalResources?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@KnowledgeOfLocalResourcesScore", Value=model.monthlyReport.KnowledgeOfLocalResourcesScore?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@MonthlyReportAttandance",Value=familyTable,SqlDbType = SqlDbType.Structured,TypeName="MonthlyReportsNewAttandanceType"},
                        objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "MonthlyReportsNewAddUpdate");
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.MonthlyReport), (model.monthlyReport.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(model.monthlyReport.FromDate) + "-" + Convert.ToString(model.monthlyReport.ToDate), LocalAuthorityCareID: model.monthlyReport.LocalAuthorityCareID);
                return result;

            }

        }

        public List<GetMonthlyReportNewAttendanceDetails_Result> MonthlyAttendanceScoreGet(Guid LocalAuthorityCareID, int ID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.GetMonthlyReportNewAttendanceDetails(LocalAuthorityCareID, ID).ToList();
                return data;
            }
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.MonthlyReportsNewDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.MonthlyReport), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }
    }
}
