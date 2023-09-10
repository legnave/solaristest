using System;
using Solaris.DAL;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class AccidentReportBLLMock : IAccidentReportBLL
    {
        public int AddUpdate(AccidentReportDetailsGet_Result data, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public List<AccidentReportDetailsGet_Result> Get(int? ID, Guid? LocalAuthorityCareID, Guid UserID, Guid? NewID = null)
        {
            return new List<AccidentReportDetailsGet_Result>();
        }

        public List<AccidentReportDetailsLatestPublishedGet_Result> PublishedGet(int? ID, Guid? LocalAuthorityCareID, Guid UserID)
        {
            return new List<AccidentReportDetailsLatestPublishedGet_Result>();
        }
    }
}
