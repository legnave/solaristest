using System;
using Solaris.BLL.TeamDashboard;
using Solaris.Modal.Models;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class MissingChildResourcesBLLMock : IMissingChildResourcesBLL
    {
        public int AddUpdate(MissingChildAddModel model, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public MissingChildAddModel Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null)
        {
            return new MissingChildAddModel();
        }
    }

}
