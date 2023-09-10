using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.BLL.Admin
{
    public class ActivityLogBLL : IActivityLogBLL
    {
        public int Add(int ModuleID, int ActivityID, Guid UserID, string ObjectID, string ObjectName, string Email = "", string Subject = "", Guid? LocalAuthorityCareID = null)
        {
            try
            {
                if (ActivityID != 4 && ActivityID != 7 && ActivityID != 8)
                {
                    using (SolarisDataContext context = new SolarisDataContext())
                    {
                        var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                        context.ActivityLogAdd(ModuleID, ActivityID, LocalAuthorityCareID, UserID, ObjectID, ObjectName, Email, Subject, objParam);
                        return Convert.ToInt32(objParam.Value);
                    }
                }
            }
            catch (Exception ex) { }
            return 0;
        }

        public List<ActivityLogWithPagination_Result> Get(int? ActivityID, int Page, int PageSize, out int Total)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var data = context.ActivityLogWithPagination(ActivityID, Page, PageSize, objParam).ToList();
                Total = Convert.ToInt32(objParam.Value);
                return data;
            }
        }

        public List<ActivityEmailLogWithPagination_Result> GetEmailLog(int? ActivityID, int Page, int PageSize, out int Total)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var data = context.ActivityEmailLogWithPagination(ActivityID, Page, PageSize, objParam).ToList();
                Total = Convert.ToInt32(objParam.Value);
                return data;
            }
        }
    }

}
