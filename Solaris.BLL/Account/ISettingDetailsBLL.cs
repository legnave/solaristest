using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.Account
{
    public interface ISettingDetailsBLL
    {
        List<SettingDetailsGet_Result> Get(string Key = null);
        int Update(SettingDetailsGet_Result data, Guid UserID);
    }
}