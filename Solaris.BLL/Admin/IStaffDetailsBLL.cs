using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.Admin
{
    public interface IStaffDetailsBLL
    {
        int AddUpdate(StaffDetailsGet_Result data, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID);
        List<StaffDetailsGet_Result> Get(Guid UserID, int? ID, Guid? NewID = null);
    }
}