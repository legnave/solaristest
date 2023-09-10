using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
    public class TeamDashboardViewModel
    {
        public int LocalAuthorityID { get; set; }
        public int LocalAuthorityCareID { get; set; }
        public bool IsPlanCreated { get; set; }
        public Guid NewID { get; set; }
        public bool IsSuperAdmin { get; set; }
        public List<Solaris.DAL.UserDetailsWithPermissionGet_Result> lstPermission { get; set; }
        public Solaris.DAL.LocalAuthorityCareImagesGet_Result imageDetails { get; set; } = new DAL.LocalAuthorityCareImagesGet_Result();
    }
}
