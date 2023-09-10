using Moq;
using Solaris.BLL.Admin;
using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.UnitTests.Solaris.BLL.Admin.Mock
{
    public class CommandCenterReportsBLLMock : ICommandCenterReportsBLL
    {
        public Mock<ICommandCenterReportsBLL> MockCommandCenterReportsBLL { get; } = new Mock<ICommandCenterReportsBLL>();

        public int AddUpdate(CommandCenterReportsViewModel model, Guid UserID)
        {
            return 1;
        }

        public int AddUpdate(Guid LocalAuthorityCareID, int StaffID, int ReportType, DateTime? ReportDueDate)
        {
            return 1;
        }

        public List<CommandCenterBulkReportDetailsGet_Result> BulkGet(Guid UserID, Guid? LocalAuthorityCareID = null)
        {
            return new List<CommandCenterBulkReportDetailsGet_Result>();
        }

        public List<CommandCenterReportDetailsGet_Result> Get(Guid UserID, Guid LocalAuthorityCareID, int? ReportType = null)
        {
            return new List<CommandCenterReportDetailsGet_Result>();
        }
    }
}
