using Solaris.BLL;
using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.Others.Mock
{
    internal class IncidentReportBLLMock : IIncidentReportBLL
    {
        public int AddUpdate(IncidentReportDetailsGet_Result data, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public List<IncidentReportDetailsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, bool IsShowActivity = true)
        {
            return new List<IncidentReportDetailsGet_Result>();
        }

        public List<IncidentReportDetailsLatestPublishedGet_Result> PublishedGet(int? ID, Guid? LocalAuthorityCareID)
        {
            return new List<IncidentReportDetailsLatestPublishedGet_Result>();
        }
    }
}
