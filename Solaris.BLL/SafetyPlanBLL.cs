using Solaris.BLL.Admin;
using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.BLL
{
    public class SafetyPlanBLL : ISafetyPlanBLL
    {
        public List<SafetyPlanGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.SafetyPlan), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return context.SafetyPlanGet(ID, LocalAuthorityCareID).ToList();
            }
        }

        public int AddUpdate(SafetyPlanGet_Result model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.SafetyPlanAddUpdate(model.ID, model.LocalAuthorityCareID, model.CurrentLevelOfPhysical, model.EmotionalRiskWithoutIntervention, model.SafetyPlanForWhatRisk
                                                   , model.DateOfReview, model.ClientName, model.KeyWorker, model.KeyWorkerEmail, model.SocialWorker, model.SocialWorkerEmail, model.SolicitorsContact, model.SolicitorsContactEmail
                                                   , model.GP, model.GpEmail, model.PoliceContact, model.PoliceContactEmail, model.MisperUnit, model.MisperUnitEmail, model.Yos, model.YosEmail, model.CurrentEmotionalRisk, model.CurrentRiskBahaviour,
                                                   model.PeopleResourcesToRisk, model.MeasuresTakenToManageRisk, model.TimeFrameToActionRisk, model.ReportDueDate, model.IsPublish, UserID, objParam);
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.SafetyPlan), (model.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(model.ClientName), LocalAuthorityCareID: model.LocalAuthorityCareID);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                return result;
            }
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.SafetyPlanDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.SafetyPlan), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }
    }
}
