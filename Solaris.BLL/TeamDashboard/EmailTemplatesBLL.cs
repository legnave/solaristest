using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using Solaris.BLL.Admin;

namespace Solaris.BLL.TeamDashboard
{
    public class EmailTemplatesBLL : IEmailTemplatesBLL
    {
        public List<EmailTemplatesGet_Result> Get(int? ID, int? TemplateType = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.EmailTemplatesGet(ID, TemplateType).ToList();
            }
        }

        public int Insert(EmailTemplatesGet_Result data, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var result = context.EmailTemplatesUpdate(data.ID, data.TemplateName, data.TemplateType, data.Subject, data.cc, data.Body, data.To, data.Active);
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.EmailTemplates), (data.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(data.ID), Convert.ToString(data.TemplateName));
                return result;
            }
        }
    }
}
