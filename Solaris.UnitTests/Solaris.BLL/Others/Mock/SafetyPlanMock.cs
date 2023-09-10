using Solaris.BLL;
using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.UnitTests.Solaris.BLL.Others.Mock
{
    internal class SafetyPlanMock : ISafetyPlanBLL
    {
        public int AddUpdate(SafetyPlanGet_Result model, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public List<SafetyPlanGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID)
        {
            return new List<SafetyPlanGet_Result>();
        }
    }
}
