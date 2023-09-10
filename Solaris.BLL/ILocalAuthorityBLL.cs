using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL
{
    public interface ILocalAuthorityBLL
    {
        int AddUpdate(LocalAuthorityGet_Result data, Guid UserID);
        int Delete(int ID, Guid UserID);
        List<LocalAuthorityGet_Result> Get(int? ID, Guid? NewID, bool? IsActive, bool? IsSelected = null, Guid? UserID = null, bool IsShowActivity = true);
        List<LocalAuthorityInUsersGet_Result> GetWithUsers(Guid UserID);
    }
}