using System;
using Solaris.DAL;
using Solaris.BLL.TeamDashboard;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class MailServerDetailsBLLMock : IMailServerDetailsBLL
    {
        public MailServerDetailsGet_Result Get()
        {
            return new MailServerDetailsGet_Result();
        }

        public int insert(MailServerDetailsGet_Result data, Guid UserID)
        {
            return 1;
        }
    }

}
