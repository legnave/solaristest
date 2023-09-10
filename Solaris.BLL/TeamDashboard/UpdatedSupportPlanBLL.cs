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
    public class UpdatedSupportPlanBLL : IUpdatedSupportPlanBLL
    {
        public List<UpdatedSupportPlanDetailsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.UpdatedSupportPlanDetailsGet(ID, LocalAuthorityCareID).ToList();
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.UpdatedSupportPlan), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return data;
            }
        }

        public List<UpdatedSupportPlanTargetDetailsGet_Result> GetTargetDetails(Guid UserID, int? ID, Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.UpdatedSupportPlanTargetDetailsGet(ID, LocalAuthorityCareID).ToList();
                return data;
            }
        }

        public int AddUpdate(UpdatedSupportPlanAddModel model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                DataTable targetTable = model.lstTargetDetails.ToDataTable();
                targetTable.Columns.Remove("Name");
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@ID", Value=model.UpdatedSupportPlanDetails.ID ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareID", Value=model.UpdatedSupportPlanDetails.LocalAuthorityCareID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@IsPublish", Value=model.UpdatedSupportPlanDetails.IsPublish,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@CreatedUserID", Value=UserID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@UpdatedSupportPlanTargetDetails",Value=targetTable,SqlDbType = SqlDbType.Structured,TypeName="UpdatedSupportPlanTargetDetailsType"},
                      objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "UpdatedSupportPlanDetailsAddUpdate");
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.UpdatedSupportPlan), (model.UpdatedSupportPlanDetails.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(model.UpdatedSupportPlanDetails.CreatedDate), LocalAuthorityCareID: model.UpdatedSupportPlanDetails.LocalAuthorityCareID);
                return result;

            }

        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.UpdatedSupportPlanDetailsDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.UpdatedSupportPlan), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(result), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }
    }
}
