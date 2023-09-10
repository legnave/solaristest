using System;
using Solaris.DAL;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class PEPReportDetailsBLLMock : IPEPReportDetailsBLL
    {
        public int AddUpdate(PEPReportDetailsGet_Result data, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public List<PEPReportDetailsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null)
        {
            return new List<PEPReportDetailsGet_Result>();
        }

        public int ImageInsert(PEPReportImagesGET_Result data)
        {
            return 1;
        }
    }
}
