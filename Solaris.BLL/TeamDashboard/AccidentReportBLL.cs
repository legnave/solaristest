using Solaris.BLL.Admin;
using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.BLL.TeamDashboard
{
    public class AccidentReportBLL : IAccidentReportBLL
    {
        public List<AccidentReportDetailsGet_Result> Get(int? ID, Guid? LocalAuthorityCareID, Guid UserID, Guid? NewID = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.AccidentReports), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return context.AccidentReportDetailsGet(ID, NewID, LocalAuthorityCareID).ToList();
            }
        }

        public List<AccidentReportDetailsLatestPublishedGet_Result> PublishedGet(int? ID, Guid? LocalAuthorityCareID, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.AccidentReports), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID));
                return context.AccidentReportDetailsLatestPublishedGet(ID, LocalAuthorityCareID).ToList();
            }
        }

        public int AddUpdate(AccidentReportDetailsGet_Result data, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.AccidentReportDetailsAddUpdate(data.ID, data.LocalAuthorityCareID, data.NameOfYoungPerson, data.StaffOnDuty
                    , data.DateOfIncident, data.NameOfOtherInvolved, data.UnitAddress, data.LedUpToTheIncident, data.NarrateIncident, data.UnitManegerName, data.UnitManegerDateTime, data.PoliceDateTime, data.SocialWorkerDateTime
                    , data.YoungPersonName, data.YoungPersonRelationship, data.YoungPersonDateTime, data.WitnessName, data.ManagerName, data.JobTitle, data.ManagerComment, data.ManagerName1, data.ManagerDate1, data.ManagerName2, data.ManagerDate2, data.WitnessSignature1, data.WitnessSignatureDate1
                    , data.WitnessSignature2, data.WitnessSignatureDate2, data.WitnessSignature3, data.WitnessSignatureDate3, data.IsPublish, data.PublishDate, data.ReportDueDate
                    , data.UnitManager, data.Police, data.SocialWorker, data.FamilyYoungPerson, data.IsThisRepeatInquiry, data.SelfHarmOfIncident, data.HasAccidentHasBeenRemoved, data.MedicalActionTaken, data.FilleTitle1, data.FileName1, data.OriginalFileName1
                    , data.FilleTitle2, data.FileName2, data.OriginalFileName2, data.FilleTitle3, data.FileName3, data.OriginalFileName3, data.FilleTitle4, data.FileName4, data.OriginalFileName4, data.ActionToBeTaken, UserID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.AccidentReports), (data.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(data.NameOfYoungPerson), LocalAuthorityCareID: data.LocalAuthorityCareID);
                return result;

            }
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.AccidentReportDetailsDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.AccidentReports), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }
    }
}
