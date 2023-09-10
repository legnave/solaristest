using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
namespace Solaris.Modal.Models
{
    public class SettingDetailsModel
    {
        public bool IsMonthlyReport { get; set; }
        public List<SettingDetailsGet_Result> lstSettingDetails { get; set; }
    }
}
