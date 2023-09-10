using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Solaris.Web.Models
{
    public class LocalAuthorityCareListModel
    {
        public Guid? localAuthorityID { get; set; }
        public int ID { get; set; }
        public string Logo { get; set; }
        public bool IsSuperAdmin { get; set; }
        public bool AllowManage { get; set; }
        public bool IsLogoShow { get; set; } = false;
        public List<Solaris.DAL.LocalAuthorityCareListGet_Result> lstAuthorityData { get; set; }
        public List<Solaris.DAL.UserDetailsWithPermissionGet_Result> lstPermissions { get; set; }
        public Solaris.Modal.Models.DailyLogAddModel dailyLogs { get; set; } = new Modal.Models.DailyLogAddModel();

    }
}