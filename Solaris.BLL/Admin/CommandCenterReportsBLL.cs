using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using System.Data;
using Solaris.Modal.Models;
using System.Data.SqlClient;
using System.Data.Entity.Core.Objects;

namespace Solaris.BLL.Admin
{
    public class CommandCenterReportsBLL : ICommandCenterReportsBLL
    {
        public List<CommandCenterReportDetailsGet_Result> Get(Guid UserID, Guid LocalAuthorityCareID, int? ReportType = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.CommandCenter), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ReportType), Convert.ToString(ReportType));
                return context.CommandCenterReportDetailsGet(null, LocalAuthorityCareID, null, ReportType).ToList();
            }
        }

        public List<CommandCenterBulkReportDetailsGet_Result> BulkGet(Guid UserID, Guid? LocalAuthorityCareID = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.CommandCenter), Convert.ToInt32(Activities.View), UserID, Convert.ToString(LocalAuthorityCareID), Convert.ToString(LocalAuthorityCareID));
                return context.CommandCenterBulkReportDetailsGet(LocalAuthorityCareID).ToList();
            }
        }

        public int AddUpdate(CommandCenterReportsViewModel model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                DataTable reportTable = model.lstReportDetails.ToDataTable();
                reportTable.Columns.Remove("Name");
                reportTable.Columns.Remove("ReportType");
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@LocalAuthorityCareID", Value=model.LocalAuthorityCareID,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@CommandCenterReportDetails",Value=reportTable,SqlDbType = SqlDbType.Structured,TypeName="CommandCenterReportDetailsType"},
                        objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "CommandCenterReportDetailsAddUpdate");
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.AssignedTask), Convert.ToInt32(Activities.Edit), UserID, Convert.ToString(result), "");
                return result;

            }

        }

        public int AddUpdate(Guid LocalAuthorityCareID, int StaffID, int ReportType, DateTime? ReportDueDate)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.UniqueIdentifier);
                var result = context.CommandCenterReportDetailsInStaffAddUpdate(LocalAuthorityCareID, ReportType, StaffID, ReportDueDate, objParam);
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                return result;
            }
        }

    }
}
