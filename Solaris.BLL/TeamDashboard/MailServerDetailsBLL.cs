using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using Solaris.BLL.Admin;

namespace Solaris.BLL.TeamDashboard
{
    public class MailServerDetailsBLL : IMailServerDetailsBLL
    {
        public MailServerDetailsGet_Result Get()
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.MailServerDetailsGet(null).FirstOrDefault();
            }
        }

        public int insert(MailServerDetailsGet_Result data, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var result = context.MailServerDetailsInsert(data.ID, data.ServerName, data.ReplyToAddress, data.Port, data.RequireAuthentication, data.RequiredSSL, data.UserName, data.Password, data.AliasName);
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.EmailServerSetting), (data.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(data.ID), Convert.ToString(data.ServerName));
                return result;
            }
        }
    }
}
