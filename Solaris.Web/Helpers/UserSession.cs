using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Solaris.DAL;
namespace Solaris.Web.Helpers
{
    public class UserSession
    {
        public static UserSession Current
        {
            get
            {
                UserSession localAuthority =
                  (UserSession)HttpContext.Current.Session["__LocalAuthority__"];
                if (localAuthority == null)
                {
                    localAuthority = new UserSession();
                    HttpContext.Current.Session["__LocalAuthority__"] = localAuthority;
                }
                return localAuthority;
            }
        }

        public static AuthenticateUser_Result userDetails
        {
            get
            {
                AuthenticateUser_Result UserDetails =
                  (AuthenticateUser_Result)HttpContext.Current.Session["UserDetails"];
                if (UserDetails == null)
                {
                    UserDetails = new AuthenticateUser_Result();
                    HttpContext.Current.Session["UserDetails"] = UserDetails;
                }
                return UserDetails;
            }
        }

        public static List<UserDetailsWithPermissionGet_Result> userPermissionDetails
        {
            get
            {
                List<UserDetailsWithPermissionGet_Result> userPermissions =
                  (List<UserDetailsWithPermissionGet_Result>)HttpContext.Current.Session["userPermissions"];
                if (userPermissions == null)
                {
                    userPermissions = new List<UserDetailsWithPermissionGet_Result>();
                    HttpContext.Current.Session["userPermissions"] = userPermissions;
                }
                return userPermissions;
            }
            
        }

        public int LocalAuthorityCareID { get; set; }
        public Guid NewID { get; set; }
        public int LocalAuthorityID { get; set; }
        public string Name { get; set; }
        public string Photo { get; set; }
        public string Logo { get; set; }
        public DateTime? DOB { get; set; }
        public bool IsEndedPlacement { get; set; }
        public static string ClientLogo
        {
            get
            {
                return Convert.ToString(HttpContext.Current.Session["ClientLogo"]);
            }
            set { }
        }

        public static string ClientName
        {
            get
            {
                return Convert.ToString(HttpContext.Current.Session["ClientName"]);
            }
            set { }
        }

        public static bool FromProfilePage
        {
            get
            {
                return Convert.ToBoolean(HttpContext.Current.Session["FromProfilePage"]);
            }
            set { }
        }

    }
}