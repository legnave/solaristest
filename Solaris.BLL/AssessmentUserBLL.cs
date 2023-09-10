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
    public class AssessmentUserBLL : IAssessmentUserBLL
    {

        public AssessmentUserGet_Result GetAssessmentUser(Guid UserID, int? UID, Guid? NewID = null, Guid? LocalAuthorityCareID = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.IndependentLivingSkillInventiry), Convert.ToInt32(Activities.View), UserID, Convert.ToString(UID), Convert.ToString(UID), LocalAuthorityCareID: LocalAuthorityCareID);
                return context.AssessmentUserGet(UID, NewID, LocalAuthorityCareID).FirstOrDefault();
            }
        }
        public List<AssessmentUserGet_Result> GetAssessmentUserList(Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.AssessmentUserGet(null, null, LocalAuthorityCareID).ToList();
            }
        }

        public int AddUpdate(AssessmentUser data, Guid UserID)
        {
            using (SolarisDataContext context = new DAL.SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                context.AssessmentUserAddUpdate(data.UID, data.Name, data.DOB, data.LocalAuthorityCareID, data.DateOfAssessment, data.Name1, data.Name2, data.Name3, data.Name4, data.IsPublish, UserID, objParam);
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.IndependentLivingSkillInventiry), (data.UID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(objParam.Value), Convert.ToString(data.DateOfAssessment), LocalAuthorityCareID: data.LocalAuthorityCareID);
                return Convert.ToInt32(objParam.Value);
            }
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.AssessmentUserDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.IndependentLivingSkillInventiry), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LCareID);
                return result;
            }
        }
    }
}
