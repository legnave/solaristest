using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using System.Data.Entity.Core.Objects;
using Solaris.BLL.Admin;

namespace Solaris.BLL
{
    public class LocalAuthorityBLL : ILocalAuthorityBLL
    {
        public List<LocalAuthorityGet_Result> Get(int? ID, Guid? NewID, bool? IsActive, bool? IsSelected = null, Guid? UserID = null, bool IsShowActivity = true)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                if (IsShowActivity)
                    new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.LocalAuthorities), Convert.ToInt32(Activities.View), (UserID.HasValue ? UserID.Value : new Guid()), Convert.ToString(ID), Convert.ToString(ID));
                return context.LocalAuthorityGet(ID, NewID, IsActive, IsSelected, UserID).ToList();
            }
        }

        public int AddUpdate(LocalAuthorityGet_Result data, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                int result = context.LocalAuthorityInsertUpdate(data.ID, data.Name, data.PhoneNo, data.EmailID, data.Logo, data.OriginalFileName, data.Active, objParam);
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.LocalAuthorities), (data.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(data.Name));
                return result;


            }
        }

        public int Delete(int ID, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                int result = context.LocalAuthorityDelete(ID, objParam);
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.LocalAuthorities), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "");
                return result;
            }
        }
        public List<LocalAuthorityInUsersGet_Result> GetWithUsers(Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.LocalAuthorityInUsersGet(UserID).ToList();
            }
        }
    }
}
