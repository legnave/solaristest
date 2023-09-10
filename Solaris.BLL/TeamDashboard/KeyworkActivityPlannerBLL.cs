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
    public class KeyworkActivityPlannerBLL : IKeyworkActivityPlannerBLL
    {
        public List<KeyworkActivityPlannerGet_Result> Get(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                //var model = new WeeklyReportModels();
                var KeyworkPlannerList = context.KeyworkActivityPlannerGet(LocalAuthorityCareID, ID).ToList();
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.KeyworkActivityPlanner), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return KeyworkPlannerList;
            }
        }

        public List<KeyworkActivityCountByLocalAuthorityCare_Result> SelectedKeyworkActivities(Guid LocalAuthorityCareID, int Type)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                //var model = new WeeklyReportModels();
                return context.KeyworkActivityCountByLocalAuthorityCare(LocalAuthorityCareID, Type).ToList();
            }
        }

        public List<KeyworkActivityDiscussionInKeyworkActivityPlannerGet_Result> GetDiscussionDetails(Guid? ActivityPlannerID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                //var model = new WeeklyReportModels();
                var KeyworkPlannerDiscussionList = context.KeyworkActivityDiscussionInKeyworkActivityPlannerGet(ActivityPlannerID).ToList();
                //new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.KeyworkActivityPlanner), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return KeyworkPlannerDiscussionList;
            }
        }

        public List<KeyworkActivityInKeyworkActivityPlannerGet_Result> GetActivityDetails(Guid? ActivityPlannerID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                //var model = new WeeklyReportModels();
                var KeyworkPlannerActivityList = context.KeyworkActivityInKeyworkActivityPlannerGet(ActivityPlannerID).ToList();
                //new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.KeyworkActivityPlanner), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return KeyworkPlannerActivityList;
            }
        }

        public int AddUpdate(KeyworkActivtiyPlannerAddModel model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                model.lstKeyworkActivityPlanActivityDiscussion1.AddRange(model.lstKeyworkActivityPlanActivityDiscussion2);
                DataTable ActivityDiscussionDetails = model.lstKeyworkActivityPlanActivityDiscussion1.ToDataTable();
                ActivityDiscussionDetails.Columns.Remove("Name");
                model.lstKeyworkActivityPlanActivity1.AddRange(model.lstKeyworkActivityPlanActivity2);
                DataTable ActivityDetails = model.lstKeyworkActivityPlanActivity1.ToDataTable();
                ActivityDetails.Columns.Remove("Name");
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@ID", Value=model.KeyworkActivityPlanDetails.ID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareID", Value=model.KeyworkActivityPlanDetails.LocalAthorityCareID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@FromDate", Value=model.KeyworkActivityPlanDetails.FromDate?? (object)DBNull.Value,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@ToDate", Value=model.KeyworkActivityPlanDetails.ToDate?? (object)DBNull.Value ,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@Persons", Value=model.KeyworkActivityPlanDetails.Persons?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ActivityNotes", Value=model.KeyworkActivityPlanDetails.ActivityNotes?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@NameOfPerson", Value=model.KeyworkActivityPlanDetails.NameOfPerson?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@RiskLevel", Value=model.KeyworkActivityPlanDetails.RiskLevel?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@RiskInvolvedInActivity", Value=model.KeyworkActivityPlanDetails.RiskInvolvedInActivity?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@HowWillRiskManaged", Value=model.KeyworkActivityPlanDetails.HowWillRiskManaged?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ApprovedBy", Value=model.KeyworkActivityPlanDetails.ApprovedBy?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@JobTitle", Value=model.KeyworkActivityPlanDetails.JobTitle?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@NameOFPersonDelevering", Value=model.KeyworkActivityPlanDetails.NameOFPersonDelevering?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@RiskLevelForFood", Value=model.KeyworkActivityPlanDetails.RiskLevelForFood?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@RiskInvolvedInFood", Value=model.KeyworkActivityPlanDetails.RiskInvolvedInFood?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@HowWillRiskManagedInFood", Value=model.KeyworkActivityPlanDetails.HowWillRiskManagedInFood?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ApprovedByInFood", Value=model.KeyworkActivityPlanDetails.ApprovedByInFood?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@JobTitleInFood", Value=model.KeyworkActivityPlanDetails.JobTitleInFood?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@NameOfPersonInGardening", Value=model.KeyworkActivityPlanDetails.NameOfPersonInGardening?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@RiskLevelInGardening", Value=model.KeyworkActivityPlanDetails.RiskLevelInGardening?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@RiskInvolvedInGardening", Value=model.KeyworkActivityPlanDetails.RiskInvolvedInGardening?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@HowWillRiskManagedInGardening", Value=model.KeyworkActivityPlanDetails.HowWillRiskManagedInGardening?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ApprovedInGardening", Value=model.KeyworkActivityPlanDetails.ApprovedInGardening?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@JobTitleInGardening", Value=model.KeyworkActivityPlanDetails.JobTitleInGardening?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsPublish", Value=model.KeyworkActivityPlanDetails.IsPublish,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@CreatedUserID", Value=model.KeyworkActivityPlanDetails.CreatedUserID?? (object)DBNull.Value ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@KeyworkActivityDiscussionInKeyworkActivityPlanner",Value=ActivityDiscussionDetails,SqlDbType = SqlDbType.Structured,TypeName="KeyworkActivityDiscussionInKeyworkActivityPlannerType"},
                        new SqlParameter { ParameterName = "@KeyworkActivityInKeyworkActivityPlanner",Value=ActivityDetails,SqlDbType = SqlDbType.Structured,TypeName="KeyworkActivityInKeyworkActivityPlannerType"},

                    objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "KeyworkActivityPlannerAddUpdate");
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.KeyworkActivityPlanner), Convert.ToInt32(Activities.Edit), UserID, Convert.ToString(result), Convert.ToString(model.KeyworkActivityPlanDetails.FromDate) + "-" + Convert.ToString(model.KeyworkActivityPlanDetails.ToDate), LocalAuthorityCareID: model.KeyworkActivityPlanDetails.LocalAthorityCareID);
                return result;

            }

        }

        public int Delete(Guid ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.KeyworkActivityPlannerDelete(ID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.KeyworkActivityPlanner), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }

    }
}
