using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
namespace Solaris.Modal.Models
{
    public class UserDetailsModel
    {
        public System.Guid ID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string EmailID { get; set; }
        public string PhoneNo { get; set; }
        public bool IsSuperAdmin { get; set; }
        public int? UserType { get; set; }
        public bool IsActive { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public System.Guid CreatedUserID { get; set; }
        public System.DateTime ModifiedDate { get; set; }
        public Nullable<System.Guid> ModifiedUserID { get; set; }
        public string viewType { get; set; }
        public bool AllowManage { get; set; }
        public bool AllowMatricreg { get; set; }
        public int? LocalAuthorityCareID { get; set; }
        public List<Solaris.DAL.UserDetailsWithPermissionGet_Result> lstUserPermission { get; set; } = new List<Solaris.DAL.UserDetailsWithPermissionGet_Result>();
        public List<LocalAuthoritySelectModel> lstLocalAithorities { get; set; } = new List<LocalAuthoritySelectModel>();
        public IEnumerable<SelectListItem> lstUserRoles { get; set; } = new List<SelectListItem>();
    }

    public class UserPermissionDetailsModel
    {
        public string ModuleName { get; set; }
        public string Description { get; set; }
        public int ID { get; set; }
        public System.Guid UserID { get; set; }
        public int ModuleID { get; set; }
        public bool IsAdd { get; set; }
        public bool IsEdit { get; set; }
        public bool IsView { get; set; }
        public bool IsFullAccess { get; set; }
        public bool IsSuperAdmin { get; set; }
    }

    public class LocalAuthoritySelectModel
    {
        public int ID { get; set; }
        public System.Guid? UserID { get; set; }
        public int LocalAuthorityID { get; set; }        
        public string Name { get; set; }
        public bool IsSelected { get; set; } = false;
    }
}
