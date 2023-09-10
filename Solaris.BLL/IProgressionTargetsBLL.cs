using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL
{
    public interface IProgressionTargetsBLL
    {
        int Delete(Guid LocalAuthorityCareID);
        List<ProgressionTargetsGet_Result> Get(Guid localAuthorityCareID, bool IsForChart = true);
        int Insert(ProgressionTargetsGet_Result model);
        List<ProgressionTargetsTypesGet_Result> ProgressionTargetTypesGet(int? localAuthorityCareID);
    }
}