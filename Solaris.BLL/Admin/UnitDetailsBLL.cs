using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using System.Data.Entity.Core.Objects;
using System.Data;
using System.Data.SqlClient;

namespace Solaris.BLL.Admin
{
    public class UnitDetailsBLL : IUnitDetailsBLL
    {
        public List<UnitDetailsGet_Result> Get(Guid UserID, int? ID = null, Guid? NewID = null, bool IsShowActivity = false)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                if (IsShowActivity)
                    new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Units), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID));
                return context.UnitDetailsGet(ID, NewID).ToList();
            }
        }

        public int AddUpdate(UnitDetailsGet_Result data, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                int result = context.UnitDetailsAddUpdate(data.ID, data.Name, data.Postcode, data.RemoveResidents, data.NumberOfBedrooms, data.NumberOfVacantRooms, data.Description, objParam);
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Units), (data.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(data.Name));
                return result;


            }
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.UnitDetailsDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Units), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "");
                return result;
            }
        }
        public List<UnitDetailsImagesGet_Result> ImageDetailsGet(int UnitID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.UnitDetailsImagesGet(null, UnitID).ToList();
            }
        }
        public int AddImages(int UnitID, List<UnitDetailsImagesGet_Result> data)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                DataTable reportTable = data.ToDataTable();
                reportTable.Columns.Remove("CreatedDate");
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@UnitID", Value=UnitID,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@UnitDetailsImageType",Value=reportTable,SqlDbType = SqlDbType.Structured,TypeName="UnitDetailsImageType"},
                        objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "UnitDetailsImagesAdd");
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                return result;

            }
        }
    }
}
