using System;
using Solaris.DAL;
using Solaris.Modal.Models;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class MiscellanousDetailsBLLMock : IMiscellanousDetailsBLL
    {
        public int AddUpdateNew(MisceliniourReportAddModel model, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public List<MiscellanousDetailsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null)
        {
            return new List<MiscellanousDetailsGet_Result>();
        }

        public MisceliniourReportAddModel GetByID(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null)
        {
            return new MisceliniourReportAddModel();
        }
    }

}
