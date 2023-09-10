using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Text;
using System.Threading.Tasks;
using Solaris.BLL.Admin;

namespace Solaris.BLL.Account
{
    public class UserDetailsBLL : IUserDetailsBLL
    {
        public List<ModuleDetailsGet_Result> GetModuleDetails()
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.ModuleDetailsGet().ToList();
                return data;
            }
        }
        public AuthenticateUser_Result AuthenticateUser(LoginModal model)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.UniqueIdentifier);
                return context.AuthenticateUser(model.UserName, model.Password).FirstOrDefault();
            }
        }

        //public object UsersPermissionGet(object iD, int v)
        //{
        //    throw new NotImplementedException();
        //}

        public List<UserDetailsGet_Result> Get(Guid UserID, Guid? ID, string UserName = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                //new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.UserManagement), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID));
                return context.UserDetailsGet(ID, UserName).ToList();
            }
        }

        public List<UserDetailsGet_Result> NewGet(Guid UserID, Guid? ID, string UserName = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.UserDetailsGet(ID, UserName).ToList();
            }
        }

        public List<UserDetailsWithPermissionGet_Result> UsersPermissionGet(Guid? ID, int? ModuleID, Guid? LocalAuthorityCareID = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                //int? localAuthorityID = null;
                //if (System.Web.HttpContext.Current.Session["__LocalAuthority__"] != null)
                //{
                //    dynamic localAuthority =
                //  HttpContext.Current.Session["__LocalAuthority__"];

                //    localAuthorityID = localAuthority.LocalAuthorityCareID;
                //}
                return context.UserDetailsWithPermissionGet(ID, ModuleID, LocalAuthorityCareID).ToList();
            }
        }

        public int? Add(UserDetailsModel model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                DataTable permissionTable = model.lstUserPermission.ToDataTable();
                DataTable localAuthorityDetails = model.lstLocalAithorities.ToDataTable();
                permissionTable.Columns.Remove("ModuleName");
                permissionTable.Columns.Remove("Description");
                permissionTable.Columns.Remove("IsSuperAdmin");
                localAuthorityDetails.Columns.Remove("Name");
                localAuthorityDetails.Columns.Remove("IsSelected");
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@ID", Value=model.ID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@UserName", Value=model.UserName ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Password", Value=model.Password,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FullName", Value=model.FullName?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmailID", Value=model.EmailID ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@PhoneNo", Value=model.PhoneNo?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsSuperAdmin", Value=model.IsSuperAdmin,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@UserType", Value=model.UserType ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@IsActive", Value=model.IsActive ,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@AllowManage", Value=model.AllowManage ,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@AllowMatricreg", Value=model.AllowMatricreg ,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@CreatedDate", Value=model.CreatedDate ,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@CreatedUserID", Value=model.CreatedUserID,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@ModifiedDate", Value=model.ModifiedDate,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@ModifiedUserID", Value=model.ModifiedUserID,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@UserPermssions",Value=permissionTable,SqlDbType = SqlDbType.Structured,TypeName="UserPermissionsType"},
                        new SqlParameter { ParameterName = "@LocalAuthorityInUsers",Value=localAuthorityDetails,SqlDbType = SqlDbType.Structured,TypeName="LocalAuthorityInUsersType"},
                        objParam
                    };
                var data = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "UserDetailsAdd");
                Int32? result = null;
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value.ToString());
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.UserManagement), Convert.ToInt32(Activities.Add), UserID, Convert.ToString(model.ID), Convert.ToString(model.UserName));
                return result;
            }
        }

        public int? Update(UserDetailsModel model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                DataTable permissionTable = model.lstUserPermission.ToDataTable();
                DataTable localAuthorityDetails = model.lstLocalAithorities.ToDataTable();
                permissionTable.Columns.Remove("ModuleName");
                permissionTable.Columns.Remove("Description");
                permissionTable.Columns.Remove("IsSuperAdmin");
                localAuthorityDetails.Columns.Remove("Name");
                localAuthorityDetails.Columns.Remove("IsSelected");
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@ID", Value=model.ID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@UserName", Value=model.UserName ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Password", Value=model.Password,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FullName", Value=model.FullName,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmailID", Value=model.EmailID ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@PhoneNo", Value=model.PhoneNo?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsSuperAdmin", Value=model.IsSuperAdmin,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@UserType", Value=model.UserType ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@IsActive", Value=model.IsActive ,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@AllowManage", Value=model.AllowManage ,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@AllowMatricreg", Value=model.AllowMatricreg ,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@CreatedDate", Value=model.CreatedDate ,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@CreatedUserID", Value=model.CreatedUserID,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@ModifiedDate", Value=model.ModifiedDate,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@ModifiedUserID", Value=model.ModifiedUserID,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@UserPermssions",Value=permissionTable,SqlDbType = SqlDbType.Structured,TypeName="UserPermissionsType"},
                        new SqlParameter { ParameterName = "@LocalAuthorityInUsers",Value=localAuthorityDetails,SqlDbType = SqlDbType.Structured,TypeName="LocalAuthorityInUsersType"},
                        objParam
                    };
                var data = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "UserDetailsUpdate");
                Int32? result = null;
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value.ToString());
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.UserManagement), Convert.ToInt32(Activities.Edit), UserID, Convert.ToString(model.ID), Convert.ToString(model.UserName));
                return result;
            }
        }

        public int Delete(Guid ID, int LocalAuthorityCareID, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.UserDetailsDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    return Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.UserManagement), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "");
                return 0;
            }
        }
    }

    public class UserSessionDetails
    {
        public int LocalAuthorityCareID { get; set; }
        public int LocalAuthorityID { get; set; }
        public string Name { get; set; }
        public string Photo { get; set; }
        public string Logo { get; set; }
        public DateTime? DOB { get; set; }
    }
}
