using System;
using Solaris.DAL;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class EmailTemplatesBLLMock : IEmailTemplatesBLL
    {
        public List<EmailTemplatesGet_Result> Get(int? ID, int? TemplateType = null)
        {
            return new List<EmailTemplatesGet_Result>();
        }

        public int Insert(EmailTemplatesGet_Result data, Guid UserID)
        {
            return 1;
        }
    }
}
