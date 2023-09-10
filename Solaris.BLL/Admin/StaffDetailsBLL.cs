using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using System.Data.Entity.Core.Objects;

namespace Solaris.BLL.Admin
{
    public class StaffDetailsBLL : IStaffDetailsBLL
    {
        public List<StaffDetailsGet_Result> Get(Guid UserID, int? ID, Guid? NewID = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.StaffManagement), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID));
                return context.StaffDetailsGet(ID, NewID).ToList();
            }
        }

        public int AddUpdate(StaffDetailsGet_Result data, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.UniqueIdentifier);
                var result = context.StaffDetailsAddUpdate(data.ID, data.FullName, data.BirthDate, data.PhonoNo, data.MobileNo, data.EmailID, data.Address, data.PostCode, data.City, objParam);
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.StaffManagement), (data.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(objParam.Value), Convert.ToString(data.FullName));
                return Convert.ToInt32(objParam.Value);
            }
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.StaffDetailsDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.StaffManagement), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "");
                return result;
            }
        }
    }
}
