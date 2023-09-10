using Moq;
using Solaris.BLL.Admin;
using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.UnitTests.Solaris.BLL.Admin.Mock
{
    public class ActivityLogBLLMock : IActivityLogBLL
    {
        public Mock<IActivityLogBLL> MockActivityLogBLLL { get; } = new Mock<IActivityLogBLL>();
        public int Add(int ModuleID, int ActivityID, Guid UserID, string ObjectID, string ObjectName, string Email = "", string Subject = "", Guid? LocalAuthorityCareID = null)
        {
            return 1;
        }

        public List<ActivityLogWithPagination_Result> Get(int? ActivityID, int Page, int PageSize, out int Total)
        {
            Total = 1;
            return new List<ActivityLogWithPagination_Result>();
        }

        public List<ActivityEmailLogWithPagination_Result> GetEmailLog(int? ActivityID, int Page, int PageSize, out int Total)
        {
            Total = 1;
            return new List<ActivityEmailLogWithPagination_Result>();
        }
    }
}
