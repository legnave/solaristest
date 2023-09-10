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
    public class KeyworkActivityPlannerReviewBLL : IKeyworkActivityPlannerReviewBLL
    {
        public List<KeyworkActivityPlannerSessionReviewGet_Result> Get(Guid UserID, Guid? ID, Guid? KeyworkPlannerID, Guid LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                //var model = new WeeklyReportModels();
                var KeyworkPlannerList = context.KeyworkActivityPlannerSessionReviewGet(KeyworkPlannerID, ID).ToList();
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.KeyworkActivityPlanner), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return KeyworkPlannerList;
            }
        }

        public int AddUpdate(KeyworkActivtiyPlannerAddModel model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                DataTable ActivityDiscussionDetails = model.lstKeyworkActivityPlanActivityDiscussion1.ToDataTable();
                ActivityDiscussionDetails.Columns.Remove("Name");
                DataTable ActivityDetails = model.lstKeyworkActivityPlanActivity1.ToDataTable();
                ActivityDetails.Columns.Remove("Name");
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@ID", Value=model.KeyworkActivityPlanReviewDetails.ID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareID", Value=model.KeyworkActivityPlanDetails.LocalAthorityCareID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@KeyworkPlannerID", Value=model.KeyworkActivityPlanReviewDetails.KeyworkActivityPlannerID,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@DeleveredBy", Value=model.KeyworkActivityPlanReviewDetails.DeleveredBy?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsDiscussionDelivered", Value=model.KeyworkActivityPlanReviewDetails.IsDiscussionDelivered ?? (object)DBNull.Value,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@IsActivityDelivered", Value=model.KeyworkActivityPlanReviewDetails.IsActivityDelivered?? (object)DBNull.Value ,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@IsPublish", Value=model.KeyworkActivityPlanReviewDetails.IsPublish,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@CreatedUserID", Value=model.KeyworkActivityPlanReviewDetails.CreatedUserID,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@KeyworkActivityDiscussionInKeyworkActivityPlanner",Value=ActivityDiscussionDetails,SqlDbType = SqlDbType.Structured,TypeName="KeyworkActivityDiscussionInKeyworkActivityPlannerType"},
                        new SqlParameter { ParameterName = "@KeyworkActivityInKeyworkActivityPlanner",Value=ActivityDetails,SqlDbType = SqlDbType.Structured,TypeName="KeyworkActivityInKeyworkActivityPlannerType"},

                    objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "KeyworkActivityPlannerReviewAddUpdate");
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
                var result = context.KeyworkActivityPlannerReviewDelete(null, ID, objParam);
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
