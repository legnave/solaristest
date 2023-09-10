using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using System.Data.Entity.Core.Objects;
using Solaris.BLL.Admin;

namespace Solaris.BLL
{
    public class IncidentReportBLL : IIncidentReportBLL
    {
        public List<IncidentReportDetailsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null, bool IsShowActivity = true)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                if (IsShowActivity)
                    new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.IncidentReport), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return context.IncidentReportDetailsGet(ID, NewID, LocalAuthorityCareID).ToList();
            }
        }

        public List<IncidentReportDetailsLatestPublishedGet_Result> PublishedGet(int? ID, Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.IncidentReportDetailsLatestPublishedGet(ID, LocalAuthorityCareID).ToList();
            }
        }

        public int AddUpdate(IncidentReportDetailsGet_Result data, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.IncidentReportDetailsAddUpdate(data.ID, data.LocalAuthorityCareID, data.NameOfYoungPerson, data.StaffOnDuty
                    , data.DateOfIncident, data.NameOfOtherInvolved, data.UnitAddress, data.LedUpToTheIncident, data.NarrateIncident, data.UnitManegerName, data.UnitManegerDateTime, data.PoliceDateTime, data.SocialWorkerDateTime
                    , data.YoungPersonName, data.YoungPersonRelationship, data.YoungPersonDateTime, data.WitnessName, data.ManagerName, data.JobTitle, data.ManagerComment, data.ManagerName1, data.ManagerDate1, data.ManagerName2, data.ManagerDate2, data.WitnessSignature1, data.WitnessSignatureDate1
                    , data.WitnessSignature2, data.WitnessSignatureDate2, data.WitnessSignature3, data.WitnessSignatureDate3, data.IsPublish, data.PublishDate, data.ReportDueDate
                    , data.UnitManager, data.Police, data.SocialWorker, data.FamilyYoungPerson, data.FilleTitle1, data.FileName1, data.OriginalFileName1
                    , data.FilleTitle2, data.FileName2, data.OriginalFileName2, data.FilleTitle3, data.FileName3, data.OriginalFileName3, data.FilleTitle4, data.FileName4, data.OriginalFileName4, data.ActionToBeTaken, UserID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.IncidentReport), (data.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(data.NameOfYoungPerson), LocalAuthorityCareID: data.LocalAuthorityCareID);
                return result;

            }
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.IncidentReportDetailsDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.IncidentReport), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }
    }
}
