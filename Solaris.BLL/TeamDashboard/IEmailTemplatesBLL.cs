using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.TeamDashboard
{
    public interface IEmailTemplatesBLL
    {
        List<EmailTemplatesGet_Result> Get(int? ID, int? TemplateType = null);
        int Insert(EmailTemplatesGet_Result data, Guid UserID);
    }
}