using Solaris.BLL.Admin;
using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Solaris.BLL.TeamDashboard
{
    public class MissingChildResourcesBLL : IMissingChildResourcesBLL
    {
        public MissingChildAddModel Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var model = new MissingChildAddModel();
                model.lstMissingChildResourcesDetails = context.MissingChildResourcesGet(ID, NewID, LocalAuthorityCareID).ToList();
                if (model.lstMissingChildResourcesDetails.FirstOrDefault() != null)
                {
                    model.lstImageDetails = context.MissingChildResourcesImageDetailsGet(null, model.lstMissingChildResourcesDetails.FirstOrDefault().ID, null).ToList();
                    model.lstLocationDetails = context.MissingChildResourcesLocationsGet(null, model.lstMissingChildResourcesDetails.FirstOrDefault().ID, null).ToList();
                    model.lstFamilyContacts = context.MissingChildResourcesFamilyContactsGET(model.lstMissingChildResourcesDetails.FirstOrDefault().ID).ToList();
                    model.lstFriendsContacts = context.MissingChildResourcesFriendsContactsGET(model.lstMissingChildResourcesDetails.FirstOrDefault().ID).ToList();
                    model.lstLocalAreaDetails = context.MissingChildResourcesLocalAreaGET(model.lstMissingChildResourcesDetails.FirstOrDefault().ID).ToList();
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.MissingChildResources), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return model;
            }
        }

        public int AddUpdate(MissingChildAddModel model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {

                DataTable dtImages = model.lstImageDetails.ToDataTable();
                dtImages.Columns.Remove("CreatedDate");
                DataTable dtLocations = model.lstLocationDetails.ToDataTable();
                DataTable dtLocalArea = model.lstLocalAreaDetails.ToDataTable();
                DataTable dtFamilyContacts = model.lstFamilyContacts.ToDataTable();
                //dtFamilyContacts.Columns["Members"].DataType= typeof(string);
                dtFamilyContacts.Columns["Members"].ColumnName = "Relation";
                DataTable dtFriendsContacts = model.lstFriendsContacts.ToDataTable();
                dtFriendsContacts.Columns["Address"].ColumnName = "Relation";
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@ID", Value=model.MissingChildResourcesDetails.ID ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareID", Value=model.MissingChildResourcesDetails.LocalAuthorityCareID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@Address", Value=model.MissingChildResourcesDetails.Address?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FriendsPhoneNo", Value=model.MissingChildResourcesDetails.FriendsPhoneNo?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@CurrentConcern", Value=model.MissingChildResourcesDetails.CurrentConcern?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@PhysicalAppearance", Value=model.MissingChildResourcesDetails.PhysicalAppearance?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Ethnicity", Value=model.MissingChildResourcesDetails.Ethnicity?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Height", Value=model.MissingChildResourcesDetails.Height?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EyeColor", Value=model.MissingChildResourcesDetails.EyeColor?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@HairColor", Value=model.MissingChildResourcesDetails.HairColor?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ClothingWaering", Value=model.MissingChildResourcesDetails.ClothingWaering?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Tatoos", Value=model.MissingChildResourcesDetails.Tatoos?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FamilyMemberName", Value=model.MissingChildResourcesDetails.FamilyMemberName?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FamilyMembeRelation", Value=model.MissingChildResourcesDetails.FamilyMembeRelation?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FamilyMembePhoneNo", Value=model.MissingChildResourcesDetails.FamilyMembePhoneNo?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FamilyMembeEmailID", Value=model.MissingChildResourcesDetails.FamilyMembeEmailID?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FamilyMemberAddress", Value=model.MissingChildResourcesDetails.FamilyMemberAddress?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OtherPeopleName", Value=model.MissingChildResourcesDetails.OtherPeopleName?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OtherPeopleRelation", Value=model.MissingChildResourcesDetails.OtherPeopleRelation?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OtherPeoplePhoneNo", Value=model.MissingChildResourcesDetails.OtherPeoplePhoneNo?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OtherPeopleEmailID", Value=model.MissingChildResourcesDetails.OtherPeopleEmailID?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OtherPeopleAddress", Value=model.MissingChildResourcesDetails.OtherPeopleAddress?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FilleTitle1", Value=model.MissingChildResourcesDetails.FilleTitle1?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FileName1", Value=model.MissingChildResourcesDetails.FileName1?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OriginalFileName1", Value=model.MissingChildResourcesDetails.OriginalFileName1?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FilleTitle2", Value=model.MissingChildResourcesDetails.FilleTitle2?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FileName2", Value=model.MissingChildResourcesDetails.FileName2?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OriginalFileName2", Value=model.MissingChildResourcesDetails.OriginalFileName2?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FilleTitle3", Value=model.MissingChildResourcesDetails.FilleTitle3?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FileName3", Value=model.MissingChildResourcesDetails.FileName3?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OriginalFileName3", Value=model.MissingChildResourcesDetails.OriginalFileName3?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FilleTitle4", Value=model.MissingChildResourcesDetails.FilleTitle4?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FileName4", Value=model.MissingChildResourcesDetails.FileName4?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OriginalFileName4", Value=model.MissingChildResourcesDetails.OriginalFileName4?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@CreatedDate", Value=model.MissingChildResourcesDetails.CreatedDate?? (object)DBNull.Value ,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@LastUpdatedDate", Value=model.MissingChildResourcesDetails.LastUpdatedDate?? (object)DBNull.Value ,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@CreatedUserID", Value=UserID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@MissingChildResourcesImageDetails",Value=dtImages,SqlDbType = SqlDbType.Structured,TypeName="MissingChildResourcesImageDetailsType"},
                        new SqlParameter { ParameterName = "@MissingChildResourcesLocations",Value=dtLocations,SqlDbType = SqlDbType.Structured,TypeName="MissingChildResourcesLocationsType"},
                        new SqlParameter { ParameterName = "@MissingChildResourcesFamilyContacts",Value=dtFamilyContacts,SqlDbType = SqlDbType.Structured,TypeName="MissingChildResourcesContact"},
                        new SqlParameter { ParameterName = "@MissingChildResourcesFriendsContacts",Value=dtFriendsContacts,SqlDbType = SqlDbType.Structured,TypeName="MissingChildResourcesContact"},
                        new SqlParameter { ParameterName = "@MissingChildResourcesLocalArea",Value=dtLocalArea,SqlDbType = SqlDbType.Structured,TypeName="MissingChildResourcesLocalAreaType"},

                    objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "MissingChildResourcesAddUpdate");
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.MissingChildResources), (model.MissingChildResourcesDetails.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(model.MissingChildResourcesDetails.Address), LocalAuthorityCareID: model.MissingChildResourcesDetails.LocalAuthorityCareID);
                return result;

            }

        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.MissingChildResourcesDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.MissingChildResources), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(result), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }

    }
}
