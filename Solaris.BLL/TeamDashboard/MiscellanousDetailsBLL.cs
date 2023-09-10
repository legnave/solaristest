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
    public class MiscellanousDetailsBLL : IMiscellanousDetailsBLL
    {
        public List<MiscellanousDetailsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.MiscelliniousReport), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return context.MiscellanousDetailsGet(ID, NewID, LocalAuthorityCareID).ToList();
            }
        }

        public MisceliniourReportAddModel GetByID(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var model = new MisceliniourReportAddModel();
                model.MiscellanousDetail = context.MiscellanousDetailsGet(ID, NewID, LocalAuthorityCareID).FirstOrDefault();
                if (model.MiscellanousDetail != null)
                {
                    model.lstImageDetails = context.MiscellanousDetailsImagesGet(null, model.MiscellanousDetail.ID).ToList();
                    //model.lstLocalAreaDetails = context.MiscellanousDetailsLocalAreaGET( model.MiscellanousDetail.ID).ToList();
                    //model.lstFamilyContacts = context.MiscellanousDetailsFamilyContactsGET(model.MiscellanousDetail.ID).ToList();
                    //model.lstFriendsContacts = context.MiscellanousDetailsFriendsContactsGET(model.MiscellanousDetail.ID).ToList();
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.MiscelliniousReport), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return model;
            }
        }
        //public int AddUpdate(MiscellanousDetailsGet_Result data)
        //{
        //    using (SolarisDataContext context = new SolarisDataContext())
        //    {
        //        var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
        //        var result=context.MiscellanousDetailsAddUpdate(data.ID, data.LocalAuthorityCareID, data.NameOfDocument, data.DateOfCreation, data.CreatedBy, data.OtherDetails, data.FileName,data.OriginalFileName,data.ReportTitle,data.ReportDate,data.IsPublish, objParam);
        //        if(objParam!=null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
        //        {
        //            return Convert.ToInt32(objParam.Value);
        //        }
        //        return result;
        //    }
        //}

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.MiscellanousDetailsDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.MiscelliniousReport), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }

        public int AddUpdateNew(MisceliniourReportAddModel model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {

                DataTable dtImages = model.lstImageDetails.ToDataTable();
                dtImages.Columns.Remove("CreatedDate");

                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@ID", Value=model.MiscellanousDetail.ID ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareID", Value=model.MiscellanousDetail.LocalAuthorityCareID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@NameOfDocument", Value=model.MiscellanousDetail.NameOfDocument?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@DateOfCreation", Value=model.MiscellanousDetail.DateOfCreation?? (object)DBNull.Value ,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@CreatedBy", Value=model.MiscellanousDetail.CreatedBy?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OtherDetails", Value=model.MiscellanousDetail.OtherDetails?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FileName", Value=model.MiscellanousDetail.FileName?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OriginalFileName", Value=model.MiscellanousDetail.OriginalFileName?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ReportTitle", Value=model.MiscellanousDetail.ReportTitle?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ReportDate", Value=model.MiscellanousDetail.ReportDate?? (object)DBNull.Value ,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@IsPublish", Value=model.MiscellanousDetail.IsPublish?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FilleTitle1", Value=model.MiscellanousDetail.FilleTitle1?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FileName1", Value=model.MiscellanousDetail.FileName1?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OriginalFileName1", Value=model.MiscellanousDetail.OriginalFileName1?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FilleTitle2", Value=model.MiscellanousDetail.FilleTitle2?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FileName2", Value=model.MiscellanousDetail.FileName2?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OriginalFileName2", Value=model.MiscellanousDetail.OriginalFileName2?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FilleTitle3", Value=model.MiscellanousDetail.FilleTitle3?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FileName3", Value=model.MiscellanousDetail.FileName3?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OriginalFileName3", Value=model.MiscellanousDetail.OriginalFileName3?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FilleTitle4", Value=model.MiscellanousDetail.FilleTitle4?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FileName4", Value=model.MiscellanousDetail.FileName4?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OriginalFileName4", Value=model.MiscellanousDetail.OriginalFileName4?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Description", Value=model.MiscellanousDetail.Description?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@CreatedUserID", Value=UserID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@MiscellanousDetailsImageDetails",Value=dtImages,SqlDbType = SqlDbType.Structured,TypeName="MissingChildResourcesImageDetailsType"},
                        objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "MiscellanousDetailsAddUpdate");
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.MiscelliniousReport), (model.MiscellanousDetail.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(model.MiscellanousDetail.NameOfDocument), LocalAuthorityCareID: model.MiscellanousDetail.LocalAuthorityCareID);
                return result;

            }

        }
    }
}
