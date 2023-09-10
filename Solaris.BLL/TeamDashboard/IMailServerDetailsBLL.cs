using Solaris.DAL;
using System;

namespace Solaris.BLL.TeamDashboard
{
    public interface IMailServerDetailsBLL
    {
        MailServerDetailsGet_Result Get();
        int insert(MailServerDetailsGet_Result data, Guid UserID);
    }
}