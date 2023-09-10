using Solaris.BLL;
using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.Others.Mock
{
    internal class LacNotesBLLMock : ILacNotesBLL
    {
        public int AddUpdate(LacNotesGet_Result model, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public List<LacNotesGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID)
        {
            return new List<LacNotesGet_Result>();
        }
    }
}
