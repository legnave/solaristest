using System;
using Solaris.DAL;
using System.Linq;
using Solaris.BLL.Account;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.Moq
{
    internal class SettingsDetailsBLLMock : ISettingDetailsBLL
    {
        public List<SettingDetailsGet_Result> Get(string Key = null)
        {
            if (string.IsNullOrWhiteSpace(Key))
                return Enumerable.Empty<SettingDetailsGet_Result>().ToList();

            return new List<SettingDetailsGet_Result> { };
        }

        public int Update(SettingDetailsGet_Result data, Guid UserID)
        {
            return 1;
        }
    }
}
