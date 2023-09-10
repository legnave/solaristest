using System;
using Solaris.DAL;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class MisssingAbsentLogBLLMock : IMisssingAbsentLogBLL
    {
        public int AddUpdate(MissingAbsentLogGet_Result data, Guid UserID, bool IsAdd)
        {
            return 1;
        }

        public int Delete(Guid ID, Guid UserID, Guid? LocalAuthorityCareID = null)
        {
            return 1;
        }

        public List<MissingAbsentLogGet_Result> Get(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID, int? month = null, int? year = null, DateTime? date = null, bool IsShowActivity = true)
        {
            return new List<MissingAbsentLogGet_Result>();
        }

        public List<int?> YearDetailsGet(Guid? LocalAuthorityCareID)
        {
            return new List<int?>();
        }
    }

}
