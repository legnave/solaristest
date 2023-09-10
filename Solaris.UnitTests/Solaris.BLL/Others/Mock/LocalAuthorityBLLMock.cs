using Solaris.BLL;
using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.Others.Mock
{
    internal class LocalAuthorityBLLMock : ILocalAuthorityBLL
    {
        public int AddUpdate(LocalAuthorityGet_Result data, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, Guid UserID)
        {
            return 1;
        }

        public List<LocalAuthorityGet_Result> Get(int? ID, Guid? NewID, bool? IsActive, bool? IsSelected = null, Guid? UserID = null, bool IsShowActivity = true)
        {
            return new List<LocalAuthorityGet_Result>();
        }

        public List<LocalAuthorityInUsersGet_Result> GetWithUsers(Guid UserID)
        {
            return new List<LocalAuthorityInUsersGet_Result>();
        }
    }
}
