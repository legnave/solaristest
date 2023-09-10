using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using System.Data.Entity.Core.Objects;
using Solaris.BLL.Admin;
using System.Data;
using System.Data.SqlClient;
using Solaris.Modal.Models;

namespace Solaris.BLL
{
    public class RiskAssessmentBLL : IRiskAssessmentBLL
    {
        public List<RiskAssessmentGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new DAL.SolarisDataContext())
            {
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.RiskAssessment), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return context.RiskAssessmentGet(ID, LocalAuthorityCareID).ToList();
            }
        }

        public List<RiskAssessmentDetailsGet_Result> GetDetails(Guid UserID, Guid? ID, Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new DAL.SolarisDataContext())
            {
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.RiskAssessment), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return context.RiskAssessmentDetailsGet(ID, LocalAuthorityCareID).ToList();
            }
        }

        public List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result> GetAccomodationDetails(int? ID, Guid? RiskID, Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new DAL.SolarisDataContext())
            {
                return context.RiskAssessmentDetailsInRiskInOutAccomondationGet(ID, RiskID, LocalAuthorityCareID).ToList();
            }
        }

        public int AddUpdate(RiskAssessmentGet_Result data, Guid UserID)
        {
            using (SolarisDataContext context = new DAL.SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.RiskAssessmentAppUpdate(data.ID, data.LocalCareAuthorityID, data.CreatedDate, data.CreatedBy, data.PhysicalSelfInjury
                    , data.PhysicalSelfInjuryRiskLevel, data.DrugAbuse, data.DrugAbuseRiskLevel, data.AlcoholAbuse, data.AlcoholAbuseRiskLevel
                    , data.DeliberateStarvation, data.DeliberateStarvationRiskLevel, data.DeliberatelyMissing, data.DeliberatelyMissingRiskLevel
                    , data.SelfNeglect, data.SelfNeglectRiskLevel, data.SuicidalIdeation, data.SuicidalIdeationRiskLevel,
                    data.SuicidalNBehaviour, data.SuicidalNBehaviourRiskLevel, data.DescribeRiskOfHarmToSelf, data.SelfPeopleResourcesToManageRisk, data.SelfMeasuresTakenToManageRiskSelf,
                    data.SelfTimeFrameToActionRiskMeasures, data.OthersPhysicalInjury, data.OthersPhysicalInjuryRiskLevel, data.OthersDrugAbuseOther, data.OthersDrugAbuseOtherRiskLevel,
                    data.OthersAlcoholbuseOther, data.OthersAlcoholbuseOtherRiskLevel, data.OthersSexualExploitation, data.OthersSexualExploitationRiskLevel, data.OthersCriminalising, data.OthersCriminalisingRiskLevel
                    , data.OthersReligious, data.OthersReligiousRiskLevel, data.OthersGangGrooming, data.OthersGangGroomingRiskLevel, data.OthersStalking, data.OthersStalkingRiskLevel, data.OthersDomestic, data.OthersDomesticRiskLevel,
                    data.OtherCyberBullying, data.OtherCyberBullyingRiskLevel, data.OtherFinancialAbuse, data.OtherFinancialAbuseRiskLevel, data.OtherPsychological, data.OtherPsychologicalRiskLevel, data.OthersExpoiltationBy
                    , data.YPPeopleResourcesToManageRisk, data.YPMeasuresTakenToManageRisk, data.YPTimeFrameToActionRisk, data.DescribeRisksOfHarmYP
                    , data.RiskPhysicalHarm, data.RiskPhysicalHarmRiskLevel, data.RiskGrugAbuse, data.RiskGrugAbuseRiskLevel, data.RiskAlcoholAbuse, data.RiskAlcoholAbuseRiskLevel, data.RiskCyberBullying, data.RiskCyberBullyingRiskLevel
                    , data.RiskCriminalising, data.RiskCriminalisingRiskLevel, data.RiskReligious, data.RiskReligiousRiskLevel, data.RiskGangGrooming, data.RiskGangGroomingRiskLevel, data.RiskSexualExploitation, data.RiskSexualExploitationRiskLevel
                    , data.RiskFinancialExploitation, data.RiskFinancialExploitationRiskLevel, data.RiskStalkingRelationships, data.RiskStalkingRelationshipsRiskLevel, data.RiskPropertyDamage, data.RiskPropertyDamageRiskLevel, data.RiskTheft, data.RiskTheftRiskLevel
                    , data.RiskExploitationToOthers, data.YOPeopleResourcesToManageRisk, data.YOMeasuresTakenToRisk, data.YOTimeToAction, data.ReportDueDate, data.IsPublish, UserID, objParam);
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.RiskAssessment), (data.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(data.CreatedDate), LocalAuthorityCareID: data.LocalCareAuthorityID);
                return Convert.ToInt32(objParam.Value);
            }
        }


        public int DetailsAddUpdate(RiskAssessmentViewModel model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                model.lstRiskAccomodation = new List<RiskAssessmentDetailsInRiskInOutAccomondationGet_Result>();
                model.lstRiskAccomodation.AddRange(model.lstRiskToSelf);
                model.lstRiskAccomodation.AddRange(model.lstRiskToOthers);
                model.lstRiskAccomodation.AddRange(model.lstRiskFormOthers1);
                model.lstRiskAccomodation.AddRange(model.lstRiskFormOthers);
                DataTable dtRiskAssessmentAccomodation = model.lstRiskAccomodation.ToDataTable();
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@ID", Value=model.RiskAssessmentDetails.ID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareID", Value=model.RiskAssessmentDetails.LocalAuthorityCareID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@CreatedUserID", Value=model.RiskAssessmentDetails.CreatedUserID,SqlDbType = SqlDbType.UniqueIdentifier },
                        new SqlParameter { ParameterName = "@IsPublish", Value=model.RiskAssessmentDetails.IsPublish,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@RiskAssessmentDetailsInRiskInOutAccomondation",Value=dtRiskAssessmentAccomodation,SqlDbType = SqlDbType.Structured,TypeName="RiskAssessmentDetailsInRiskInOutAccomondationType"},
                        objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "RiskAssessmentDetailsAddUpdate");
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.KeyworkActivityPlanner), Convert.ToInt32(Activities.Edit), UserID, Convert.ToString(result), Convert.ToString("-"), LocalAuthorityCareID: model.RiskAssessmentDetails.LocalAuthorityCareID);
                return result;

            }

        }

        public int Delete(Guid ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.RiskAssessmentDetailsDelete(ID);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.RiskAssessment), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }
    }
}
