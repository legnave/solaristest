using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using Solaris.BLL.Admin;

namespace Solaris.BLL.Account
{
    public class SettingDetailsBLL : ISettingDetailsBLL
    {
        public List<SettingDetailsGet_Result> Get(string Key = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.SettingDetailsGet(null, Key).ToList();
            }
        }

        public int Update(SettingDetailsGet_Result data, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var result = context.SettingDetailsUpdate(data.ID, data.KeyName, data.Value);
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Setting), (data.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(data.ID), Convert.ToString(data.KeyName));
                return result;
            }
        }


    }
}
