using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.Admin
{
    public interface IActivityLogBLL
    {
        int Add(int ModuleID, int ActivityID, Guid UserID, string ObjectID, string ObjectName, string Email = "", string Subject = "", Guid? LocalAuthorityCareID = null);
        List<ActivityLogWithPagination_Result> Get(int? ActivityID, int Page, int PageSize, out int Total);
        List<ActivityEmailLogWithPagination_Result> GetEmailLog(int? ActivityID, int Page, int PageSize, out int Total);
    }
}