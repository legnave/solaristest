using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using Solaris.Modal.Models;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Data.Entity.Core.Objects;
using Solaris.BLL.Admin;

namespace Solaris.BLL
{
    public class LocalAuthorityCareListBLL : ILocalAuthorityCareListBLL
    {
        public List<LocalAuthorityCareListGet_Result> Get(int? ID, int? localAuthorityID, bool? IsActive, Guid? NewID = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.LocalAuthorityCareListGet(ID, localAuthorityID, NewID, IsActive).ToList();
            }
        }

        public List<localAuthorityCareListReportCountGet_Result> LocalAuthorityCareListReportCountGet(Guid? localAuthorityID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.localAuthorityCareListReportCountGet(localAuthorityID).ToList();
            }
        }

        public List<LocalAuthorityCareDocumentDetailsGetWithCount_Result> LocalAuthorityCareDocumentDetailsGet(int? localAuthorityID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.LocalAuthorityCareDocumentDetailsGetWithCount(localAuthorityID).ToList();
            }
        }

        public int Insert(LocalAuthorityCareListViewModel model, Guid UserID)
        {
            //using (SolarisDataContext context = new SolarisDataContext())
            //{
            //    var result = new System.Data.Entity.Core.Objects.ObjectParameter("ReturnValue", 0);
            //    context.LocalAuthorityCareListInsert(data.LocalAuthorityID, data.Name, data.Photo, data.Logo, data.KeyworkerName,
            //        data.IsActive, data.PlacementStartDate, data.DateOfBirth, data.Allergies, data.Gender, data.EthnicOrigin, data.MedicalCondition, data.Education,
            //        data.Languages, data.ClientContactNo, data.ClientEmailAddress, data.ReasonForReferral, data.RiskSummary, data.IdentifiedNeeds, data.InEducationTraining,
            //        data.JobReady, data.Employed, data.FullIndependence, data.MedicalRegistration, result);
            //    return Convert.ToInt32(result.Value);
            //}
            using (SolarisDataContext context = new SolarisDataContext())
            {
                DataTable familyTable = model.lstFamilyContactDetails.ToDataTable();
                //familyTable.Columns["Phone"].SetOrdinal(4);
                DataTable healthTable = model.lstHealthContactDetails.ToDataTable();
                DataTable careProfessionalTable = model.lstCareProfessionalDetails.ToDataTable();
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@LocalAuthorityID", Value=model.localAuthorityCareList.LocalAuthorityID ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@Name", Value=model.localAuthorityCareList.Name?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Photo", Value=model.localAuthorityCareList.Photo?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Logo", Value=model.localAuthorityCareList.Logo?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@KeyworkerName", Value=model.localAuthorityCareList.KeyworkerName?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsActive", Value=model.localAuthorityCareList.IsActive?? (object)DBNull.Value ,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@PlacementStartDate", Value=model.localAuthorityCareList.PlacementStartDate?? (object)DBNull.Value ,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@DateOfBirth", Value=model.localAuthorityCareList.DateOfBirth?? (object)DBNull.Value ,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@Allergies", Value=model.localAuthorityCareList.Allergies?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Gender", Value=model.localAuthorityCareList.Gender?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EthnicOrigin", Value=model.localAuthorityCareList.EthnicOrigin?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@MedicalCondition", Value=model.localAuthorityCareList.MedicalCondition?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Education", Value=model.localAuthorityCareList.Education?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Languages", Value=model.localAuthorityCareList.Languages?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ClientContactNo", Value=model.localAuthorityCareList.ClientContactNo?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ClientEmailAddress", Value=model.localAuthorityCareList.ClientEmailAddress?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ReasonForReferral", Value=model.localAuthorityCareList.ReasonForReferral?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@RiskSummary", Value=model.localAuthorityCareList.RiskSummary ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IdentifiedNeeds", Value=model.localAuthorityCareList.IdentifiedNeeds?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@InEducationTraining", Value=model.localAuthorityCareList.InEducationTraining?? (object)DBNull.Value ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@JobReady", Value=model.localAuthorityCareList.JobReady ?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@Employed", Value=model.localAuthorityCareList.Employed ?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@FullIndependence", Value=model.localAuthorityCareList.FullIndependence ?? (object)DBNull.Value,SqlDbType = SqlDbType.Int },
                        new SqlParameter { ParameterName = "@MedicalRegistration", Value=model.localAuthorityCareList.MedicalRegistration?? (object)DBNull.Value ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@HeathSummary", Value=model.localAuthorityCareList.HealthSummary ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EducationSchool", Value=model.localAuthorityCareList.EducationSchool ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EducationCourse", Value=model.localAuthorityCareList.EducationCourse ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EducationLevel", Value=model.localAuthorityCareList.EducationLevel ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EducationPhone", Value=model.localAuthorityCareList.EducationPhone ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmploymentSchool", Value=model.localAuthorityCareList.EmploymentSchool ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmploymentCourse", Value=model.localAuthorityCareList.EmploymentCourse ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmploymentLevel", Value=model.localAuthorityCareList.EmploymentLevel ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmploymentPhone", Value=model.localAuthorityCareList.EmploymentPhone ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsPublish", Value=model.localAuthorityCareList.IsPublish ?? (object)DBNull.Value,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@LocationID", Value=model.localAuthorityCareList.LocationID ?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@AdditionalContact", Value=model.localAuthorityCareList.AdditionalContact ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@AdditionalInformation", Value=model.localAuthorityCareList.AdditionalInformation ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FloatingSupport", Value=model.localAuthorityCareList.FloatingSupport,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@SemiIndependentLiving", Value=model.localAuthorityCareList.SemiIndependentLiving,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareListFamilyContacts",Value=familyTable,SqlDbType = SqlDbType.Structured,TypeName="LocalAuthorityCareListContacts"},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareListHealthContacts",Value=healthTable,SqlDbType = SqlDbType.Structured,TypeName="LocalAuthorityCareListContacts"},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareListCareProfessional",Value=careProfessionalTable,SqlDbType = SqlDbType.Structured,TypeName="LocalAuthorityCareListCareProfessional"},
                        objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "LocalAuthorityCareListInsert");
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Profile), Convert.ToInt32(Activities.Add), UserID, Convert.ToString(result), model.localAuthorityCareList.Name, LocalAuthorityCareID: model.localAuthorityCareList.NewID);
                return result;
            }
        }

        public int Update(LocalAuthorityCareListViewModel model, Guid UserID)
        {

            using (SolarisDataContext context = new SolarisDataContext())
            {
                DataTable familyTable = model.lstFamilyContactDetails.ToDataTable();
                DataTable healthTable = model.lstHealthContactDetails.ToDataTable();
                DataTable careProfessionalTable = model.lstCareProfessionalDetails.ToDataTable();
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                    new SqlParameter { ParameterName = "@ID", Value=model.localAuthorityCareList.ID ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@LocalAuthorityID", Value=model.localAuthorityCareList.LocalAuthorityID ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@Name", Value=model.localAuthorityCareList.Name?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Photo", Value=model.localAuthorityCareList.Photo?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Logo", Value=model.localAuthorityCareList.Logo?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@KeyworkerName", Value=model.localAuthorityCareList.KeyworkerName?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsActive", Value=model.localAuthorityCareList.IsActive?? (object)DBNull.Value ,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@PlacementStartDate", Value=model.localAuthorityCareList.PlacementStartDate?? (object)DBNull.Value ,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@DateOfBirth", Value=model.localAuthorityCareList.DateOfBirth?? (object)DBNull.Value ,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@Allergies", Value=model.localAuthorityCareList.Allergies?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Gender", Value=model.localAuthorityCareList.Gender?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EthnicOrigin", Value=model.localAuthorityCareList.EthnicOrigin?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@MedicalCondition", Value=model.localAuthorityCareList.MedicalCondition?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Education", Value=model.localAuthorityCareList.Education?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@Languages", Value=model.localAuthorityCareList.Languages?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ClientContactNo", Value=model.localAuthorityCareList.ClientContactNo?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ClientEmailAddress", Value=model.localAuthorityCareList.ClientEmailAddress?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ReasonForReferral", Value=model.localAuthorityCareList.ReasonForReferral?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@RiskSummary", Value=model.localAuthorityCareList.RiskSummary ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IdentifiedNeeds", Value=model.localAuthorityCareList.IdentifiedNeeds?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@InEducationTraining", Value=model.localAuthorityCareList.InEducationTraining?? (object)DBNull.Value ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@JobReady", Value=model.localAuthorityCareList.JobReady ?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@Employed", Value=model.localAuthorityCareList.Employed ?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@FullIndependence", Value=model.localAuthorityCareList.FullIndependence ?? (object)DBNull.Value,SqlDbType = SqlDbType.Int },
                        new SqlParameter { ParameterName = "@MedicalRegistration", Value=model.localAuthorityCareList.MedicalRegistration?? (object)DBNull.Value ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@HeathSummary", Value=model.localAuthorityCareList.HealthSummary ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EducationSchool", Value=model.localAuthorityCareList.EducationSchool ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EducationCourse", Value=model.localAuthorityCareList.EducationCourse ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EducationLevel", Value=model.localAuthorityCareList.EducationLevel ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EducationPhone", Value=model.localAuthorityCareList.EducationPhone ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmploymentSchool", Value=model.localAuthorityCareList.EmploymentSchool ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmploymentCourse", Value=model.localAuthorityCareList.EmploymentCourse ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmploymentLevel", Value=model.localAuthorityCareList.EmploymentLevel ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@EmploymentPhone", Value=model.localAuthorityCareList.EmploymentPhone ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsPublish", Value=model.localAuthorityCareList.IsPublish ?? (object)DBNull.Value,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@LocationID", Value=model.localAuthorityCareList.LocationID ?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@AdditionalContact", Value=model.localAuthorityCareList.AdditionalContact ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@AdditionalInformation", Value=model.localAuthorityCareList.AdditionalInformation ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@FloatingSupport", Value=model.localAuthorityCareList.FloatingSupport,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@SemiIndependentLiving", Value=model.localAuthorityCareList.SemiIndependentLiving,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareListFamilyContacts",Value=familyTable,SqlDbType = SqlDbType.Structured,TypeName="LocalAuthorityCareListContacts"},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareListHealthContacts",Value=healthTable,SqlDbType = SqlDbType.Structured,TypeName="LocalAuthorityCareListContacts"},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareListCareProfessional",Value=careProfessionalTable,SqlDbType = SqlDbType.Structured,TypeName="LocalAuthorityCareListCareProfessional"},
                        objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "LocalAuthorityCareListUpdate");
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Profile), Convert.ToInt32(Activities.Edit), UserID, Convert.ToString(model.localAuthorityCareList.ID), model.localAuthorityCareList.Name, LocalAuthorityCareID: model.localAuthorityCareList.NewID);
                return result;
            }
        }

        public LocalAuthorityCareListViewModel View(Guid? localAuthorityCareID, int? ID = null)
        {
            LocalAuthorityCareListViewModel model = new LocalAuthorityCareListViewModel();
            using (SolarisDataContext context = new SolarisDataContext())
            {
                model.localAuthorityCareList = context.LocalAuthorityCareListGet(null, null, localAuthorityCareID, true).FirstOrDefault();
                model.lstFamilyContactDetails = context.LocalAuthorityCareFamilyContactsGET(model.localAuthorityCareList.ID).ToList();
                model.lstHealthContactDetails = context.LocalAuthorityCareHealthContactsGET(model.localAuthorityCareList.ID).ToList();
                model.lstCareProfessionalDetails = context.LocalAuthorityCareProfessionalsGET(model.localAuthorityCareList.ID).ToList();
            }
            return model;
        }

        public LocalAuthorityCareListViewModel ViewDetails(Guid? localAuthorityCareID, int? ID = null)
        {
            LocalAuthorityCareListViewModel model = new LocalAuthorityCareListViewModel();
            using (SolarisDataContext context = new SolarisDataContext())
            {
                model.localAuthorityCareList = context.LocalAuthorityCareListGet(ID, null, localAuthorityCareID, true).FirstOrDefault();
                model.lstFamilyContactDetails = context.LocalAuthorityCareFamilyContactsGET(model.localAuthorityCareList.ID).ToList();
                model.lstHealthContactDetails = context.LocalAuthorityCareHealthContactsGET(model.localAuthorityCareList.ID).ToList();
                model.lstCareProfessionalDetails = context.LocalAuthorityCareProfessionalsGET(model.localAuthorityCareList.ID).ToList();
            }
            return model;
        }

        public List<LocalAuthorityCareImagesGet_Result> LocalAuthorityCareImagesGet(int? ID, int? LocalAuthorityCareID, int month, int year)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.LocalAuthorityCareImagesGet(ID, LocalAuthorityCareID, month, year).ToList();
            }
        }

        public int LocalAuthorityCareImagesInsert(LocalAuthorityCareImagesGet_Result data)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.LocalAuthorityCareImagesInsert(data.ID, data.LocalAuthorityCareID, data.Month, data.Year, data.FileName, data.OriginalFileName, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    return Convert.ToInt32(objParam.Value);
                }
                return 0;
            }
        }

        public List<LocalAuthorityCareDocumentDetailsGet_Result> ExternalDocumentGet(int? ID, int? LocalAuthorityCareID, int? TypeID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.LocalAuthorityCareDocumentDetailsGet(ID, LocalAuthorityCareID, TypeID).ToList();
                return result;
            }
        }

        public void LocalAuthorityCareDocumentInsert(LocalAuthorityCareDocumentDetailsGet_Result data, Guid UserID, int ModuleID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.LocalAuthorityCareDocumentDetailsInsert(data.ID, data.LocalAuthorityCareID, data.DocumentType, data.DocumentName, data.FileName, data.DocumentDate);
                var locaAuthorityDetails = context.LocalAuthorityCareListGet(data.LocalAuthorityCareID, null, null, null).FirstOrDefault();
                new ActivityLogBLL().Add(ModuleID, Convert.ToInt32(Activities.ExternalDocumentAdd), UserID, Convert.ToString(data.ID), data.DocumentName, LocalAuthorityCareID: locaAuthorityDetails.NewID);
            }
        }

        public int Delete(int ID, Guid UserID)
        {
            try
            {
                using (SolarisDataContext context = new SolarisDataContext())
                {
                    var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                    int result = context.LocalAuthorityCareListDelete(ID, objParam);
                    if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                    {
                        result = Convert.ToInt32(objParam.Value);
                    }
                    new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Profile), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "");
                    return result;
                }
            }
            catch (Exception ex)
            {
                return -401;
            }
        }

        public int DeleteGallaryImage(int ImageID)
        {
            try
            {
                using (SolarisDataContext context = new SolarisDataContext())
                {
                    var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                    int result = context.LocalAuthorityCareImagesDelete(ImageID, objParam);
                    if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                    {
                        result = Convert.ToInt32(objParam.Value);
                    }
                    return result;
                }
            }
            catch (Exception ex)
            {
                return -401;
            }
        }

        public int ExternalDocumentDelete(int ID, int ModuleID, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.LocalAuthorityCareDocumentDetailsDelete(ID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(ModuleID, Convert.ToInt32(Activities.ExternalDocumentDelete), UserID, Convert.ToString(ID), "");
                return result;
            }
        }

        public int UpdatePrimaryOutcomes(Guid ID, string UpdatedType, int UpdatedValue)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.LocalAuthorityCareListUpdatePrimaryOutcomes(ID, UpdatedType, UpdatedValue, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                //new ActivityLogBLL().Add(ModuleID, Convert.ToInt32(Activities.ExternalDocumentDelete), UserID, Convert.ToString(ID), "");
                return result;
            }
        }

        public int EndPlacement(Guid ID, Guid UserID, bool IsPlacement)
        {
            try
            {
                using (SolarisDataContext context = new SolarisDataContext())
                {
                    var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                    int result = context.LocalAuthorityCareListEndedPlacementUpdate(ID, IsPlacement, objParam);
                    if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                    {
                        result = Convert.ToInt32(objParam.Value);
                    }
                    if (IsPlacement)
                        new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Profile), Convert.ToInt32(Activities.EndedPlacement), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: ID);
                    else
                        new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.Profile), Convert.ToInt32(Activities.ReactivatePlacement), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: ID);
                    return result;
                }
            }
            catch (Exception ex)
            {
                return -401;
            }
        }

        public List<ActiveChildDetailsGet_Result> ActiveChildDetails()
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var result = context.ActiveChildDetailsGet(null).ToList();
                return result;
            }
        }


    }
}
