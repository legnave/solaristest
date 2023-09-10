using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL
{
    public interface ILacNotesBLL
    {
        int AddUpdate(LacNotesGet_Result model, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId);
        List<LacNotesGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID);
    }
}