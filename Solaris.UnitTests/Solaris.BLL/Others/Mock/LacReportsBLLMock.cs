using Solaris.BLL;
using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.Others.Mock
{
    internal class LacReportsBLLMock : ILacReportsBLL
    {
        public int AddUpdate(LacReprotAddModel model, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public List<LacReportsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null)
        {
            return new List<LacReportsGet_Result>();
        }

        public List<LacReportMissingChildDatesDetailsGet_Result> GetMissingChildDates(int LacReportID)
        {
            return new List<LacReportMissingChildDatesDetailsGet_Result>();
        }

        public List<int?> YearDetailsGet(Guid? LocalAuthorityCareID)
        {
            return new List<int?>();
        }
    }
}
