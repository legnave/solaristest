using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.Admin
{
    public interface ICommandCenterReportsBLL
    {
        int AddUpdate(CommandCenterReportsViewModel model, Guid UserID);
        int AddUpdate(Guid LocalAuthorityCareID, int StaffID, int ReportType, DateTime? ReportDueDate);
        List<CommandCenterBulkReportDetailsGet_Result> BulkGet(Guid UserID, Guid? LocalAuthorityCareID = null);
        List<CommandCenterReportDetailsGet_Result> Get(Guid UserID, Guid LocalAuthorityCareID, int? ReportType = null);
    }
}