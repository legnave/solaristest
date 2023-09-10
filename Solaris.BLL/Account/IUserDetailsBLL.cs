using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.Account
{
    public interface IUserDetailsBLL
    {
        int? Add(UserDetailsModel model, Guid UserID);
        AuthenticateUser_Result AuthenticateUser(LoginModal model);
        int Delete(Guid ID, int LocalAuthorityCareID, Guid UserID);
        List<UserDetailsGet_Result> Get(Guid UserID, Guid? ID, string UserName = null);
        List<ModuleDetailsGet_Result> GetModuleDetails();
        List<UserDetailsGet_Result> NewGet(Guid UserID, Guid? ID, string UserName = null);
        int? Update(UserDetailsModel model, Guid UserID);
        List<UserDetailsWithPermissionGet_Result> UsersPermissionGet(Guid? ID, int? ModuleID, Guid? LocalAuthorityCareID = null);
    }
}