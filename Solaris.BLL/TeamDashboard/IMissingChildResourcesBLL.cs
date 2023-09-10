using Solaris.Modal.Models;
using System;

namespace Solaris.BLL.TeamDashboard
{
    public interface IMissingChildResourcesBLL
    {
        int AddUpdate(MissingChildAddModel model, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        MissingChildAddModel Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null);
    }
}