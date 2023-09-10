using Solaris.BLL;
using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.UnitTests.Solaris.BLL.Others.Mock
{
    public class ProgressionTargetsMock : IProgressionTargetsBLL
    {
        public int Delete(Guid LocalAuthorityCareID)
        {
            return 1;
        }

        public List<ProgressionTargetsGet_Result> Get(Guid localAuthorityCareID, bool IsForChart = true)
        {
            return new List<ProgressionTargetsGet_Result>();
        }

        public int Insert(ProgressionTargetsGet_Result model)
        {
            return 1;
        }

        public List<ProgressionTargetsTypesGet_Result> ProgressionTargetTypesGet(int? localAuthorityCareID)
        {
            return new List<ProgressionTargetsTypesGet_Result>();
        }
    }
}
