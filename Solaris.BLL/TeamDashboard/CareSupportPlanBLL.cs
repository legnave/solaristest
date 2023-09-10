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
    public class CareSupportPlanBLL : ICareSupportPlanBLL
    {
        public List<CareSupportPlanGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.CareSupportPlanGet(ID, LocalAuthorityCareID).ToList();
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.CareSupportPlan), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return data;
            }
        }

        public List<CareSupportPlanTargetDetailsGet_Result> GetTargetDetails(Guid UserID, int? CareSupportPlanID, Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.CareSupportPlanTargetDetailsGet(CareSupportPlanID, LocalAuthorityCareID).ToList();
                //new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.CareSupportPlan), Convert.ToInt32(Activities.View), UserID, Convert.ToString(CareSupportPlanID), Convert.ToString(CareSupportPlanID),LocalAuthorityCareID: LocalAuthorityCareID);
                return data;
            }
        }

        public List<CareSupportPlanEducationEntrollmentGet_Result> GetEducationEntrollemntDetails(Guid UserID, int? CareSupportPlanID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.CareSupportPlanEducationEntrollmentGet(CareSupportPlanID).ToList();
                //new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.CareSupportPlan), Convert.ToInt32(Activities.View), UserID, Convert.ToString(CareSupportPlanID), Convert.ToString(CareSupportPlanID));
                return data;
            }
        }

        public List<CareSupportPlanHealthRegistrationGet_Result> GetHealthRegistrationDetails(Guid UserID, int? CareSupportPlanID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.CareSupportPlanHealthRegistrationGet(CareSupportPlanID).ToList();
                //new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.CareSupportPlan), Convert.ToInt32(Activities.View), UserID, Convert.ToString(CareSupportPlanID), Convert.ToString(CareSupportPlanID));
                return data;
            }
        }


        public int AddUpdate(CareSupportPlanAddModel model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                DataTable targetTable = model.lstTargetDetails.ToDataTable();
                DataTable healthTable = model.lstHealthRegistration.ToDataTable();
                DataTable educationTable = model.lstEducationEntrollment.ToDataTable();
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@ID", Value=model.CareSupportPlanDetails.ID ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareID", Value=model.CareSupportPlanDetails.LocalAuthorityCareID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@ProgressionTargetID", Value=model.CareSupportPlanDetails.ProgressionTargetID?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@InitialCarePlan", Value=model.CareSupportPlanDetails.InitialCarePlan?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@UpdatedCarePlan", Value=model.CareSupportPlanDetails.UpdatedCarePlan?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@NameOfChild", Value=model.CareSupportPlanDetails.NameOfChild?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@PlanCreatedBy", Value=model.CareSupportPlanDetails.PlanCreatedBy?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@PlanDate", Value=model.CareSupportPlanDetails.PlanDate ,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@PlacementDate", Value=model.CareSupportPlanDetails.PlacementDate ,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@PossibleLengthOfPlacement", Value=model.CareSupportPlanDetails.PossibleLengthOfPlacement?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@InformationAboutChild", Value=model.CareSupportPlanDetails.InformationAboutChild?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsInitial1", Value=model.CareSupportPlanDetails.IsInitital1,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@IsInitial2", Value=model.CareSupportPlanDetails.IsInitital2,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@IsInitial3", Value=model.CareSupportPlanDetails.IsInitital3,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@IsUpdated1", Value=model.CareSupportPlanDetails.IsUpdated1,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@IsUpdated2", Value=model.CareSupportPlanDetails.IsUpdated2,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@IsUpdated3", Value=model.CareSupportPlanDetails.IsUpdated3,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@IsPublish", Value=model.CareSupportPlanDetails.IsPublish?? (object)DBNull.Value,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@PlacementOverview", Value=model.CareSupportPlanDetails.PlacementOverview?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ReportDueDate", Value=model.CareSupportPlanDetails.ReportDueDate?? (object)DBNull.Value,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@AllocatedKeyWorker", Value=model.CareSupportPlanDetails.AllocatedKeyWorker?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IndentifiedBarriers", Value=model.CareSupportPlanDetails.IndentifiedBarriers?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@OvercomeBarriers", Value=model.CareSupportPlanDetails.OvercomeBarriers?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsDefault", Value=model.CareSupportPlanDetails.IsDefault,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@NextReviewDate", Value=model.CareSupportPlanDetails.NextDateOfReview?? (object)DBNull.Value ,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@CreatedUserID", Value=UserID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@CareSupportPlanTargetDetails",Value=targetTable,SqlDbType = SqlDbType.Structured,TypeName="CareSupportPlanTargetDetailsType"},
                        new SqlParameter { ParameterName = "@CareSupportPlanHealthRegistration",Value=healthTable,SqlDbType = SqlDbType.Structured,TypeName="CareSupportPlanHealthRegistrationType"},
                        new SqlParameter { ParameterName = "@CareSupportPlanEducationEntrollment",Value=educationTable,SqlDbType = SqlDbType.Structured,TypeName="CareSupportPlanEducationEntrollmentType"},
                        objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "CareSupportPlanAddUpdate");
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.CareSupportPlan), (model.CareSupportPlanDetails.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(model.CareSupportPlanDetails.PlacementDate), LocalAuthorityCareID: model.CareSupportPlanDetails.LocalAuthorityCareID);
                return result;

            }

        }

        public int AddtionalInformationAdd(CareSupportPlanAddModel model)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.CareSupportPlanAdditionalInformationAdd(model.CareSupportPlanDetails.ID, null, model.CareSupportPlanDetails.AdditionalInformation, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    return Convert.ToInt32(objParam.Value);
                }
                return 0;
            }
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.CareSupportPlanDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.CareSupportPlan), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(result), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }
    }
}
