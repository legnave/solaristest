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

namespace Solaris.BLL
{
    public class LacReportsBLL : ILacReportsBLL
    {
        public List<LacReportsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.LacNotes), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return context.LacReportsGet(ID, NewID, LocalAuthorityCareID).ToList();
            }
        }

        public List<LacReportMissingChildDatesDetailsGet_Result> GetMissingChildDates(int LacReportID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.LacReportMissingChildDatesDetailsGet(LacReportID).ToList();
            }
        }

        public int AddUpdate(LacReprotAddModel model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {

                DataTable missingDatesTable = model.lstMissingChildDates.ToDataTable();
                var objParam = new SqlParameter("@ReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] sqlparameters = {
                        new SqlParameter { ParameterName = "@ID", Value=model.lacReportDetails.ID ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@NewID", Value=model.lacReportDetails.NewID ,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@LocalAuthorityCareID", Value=model.lacReportDetails.LocalAuthorityCareID,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@CreatedBy", Value=model.lacReportDetails.CreatedBy,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@CreatedDate", Value=model.lacReportDetails.CreatedDate,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@DateOfNextReview", Value=model.lacReportDetails.DateOfNextReview ,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@AllocatedKeyWorker", Value=model.lacReportDetails.AllocatedKeyWorker?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@LacReview", Value=model.lacReportDetails.LacReview?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@PregressInPlacement", Value=model.lacReportDetails.PregressInPlacement?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@StabilityOfPlacement", Value=model.lacReportDetails.StabilityOfPlacement?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsYoungPersonMissing", Value=model.lacReportDetails.IsYoungPersonMissing,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@RelationshipWithOtherUnit", Value=model.lacReportDetails.RelationshipWithOtherUnit?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@BehaiourAtPlacement", Value=model.lacReportDetails.BehaiourAtPlacement?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ViewsFromKeyworkSession", Value=model.lacReportDetails.ViewsFromKeyworkSession?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@KnowledgeOfCommunityResources", Value=model.lacReportDetails.KnowledgeOfCommunityResources?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsHealthPlanActionTaken", Value=model.lacReportDetails.IsHealthPlanActionTaken,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@GeneralStateOfPhysicalHealth", Value=model.lacReportDetails.GeneralStateOfPhysicalHealth?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@LastDateOfHospitalAppointment", Value=model.lacReportDetails.LastDateOfHospitalAppointment?? (object)DBNull.Value ,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@LastDateOfDentalAppointment", Value=model.lacReportDetails.LastDateOfDentalAppointment?? (object)DBNull.Value ,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@LastDateOfOpticalAppointment", Value=model.lacReportDetails.LastDateOfOpticalAppointment?? (object)DBNull.Value ,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@EmotionalWellbeing", Value=model.lacReportDetails.EmotionalWellbeing?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@LatestPepDate", Value=model.lacReportDetails.LatestPepDate?? (object)DBNull.Value ,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@IsPEPtargetReached", Value=model.lacReportDetails.IsPEPtargetReached,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@BarriersPreventing", Value=model.lacReportDetails.BarriersPreventing ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar },
                        new SqlParameter { ParameterName = "@WhatActionWereTaken", Value=model.lacReportDetails.WhatActionWereTaken?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@PEPTargetReachedList", Value=model.lacReportDetails.PEPTargetReachedList?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@LastParentEveningDate", Value=model.lacReportDetails.LastParentEveningDate?? (object)DBNull.Value,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@WhoAttended", Value=model.lacReportDetails.WhoAttended?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsAnyInternalOrFixedOfEducation", Value=model.lacReportDetails.IsAnyInternalOrFixedOfEducation,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@InternalOrFixedDetails", Value=model.lacReportDetails.InternalOrFixedDetails?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ContactArrangement", Value=model.lacReportDetails.ContactArrangement?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@IsAnyInternalOrFixedOfLife", Value=model.lacReportDetails.IsAnyInternalOrFixedOfLife,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@IsAnyInternalOrFixedOfLifeStatus", Value=model.lacReportDetails.IsAnyInternalOrFixedOfLifeStatus,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@WorkUndertakenWithYoungPerson", Value=model.lacReportDetails.WorkUndertakenWithYoungPerson?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ProgressMadeOfIndependantSkill", Value=model.lacReportDetails.ProgressMadeOfIndependantSkill?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@ActionOfIndependentSkill", Value=model.lacReportDetails.ActionOfIndependentSkill?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@AchievedActions", Value=model.lacReportDetails.AchievedActions?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@WhereSavingHeld", Value=model.lacReportDetails.WhereSavingHeld ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar },
                        new SqlParameter { ParameterName = "@MoneyPaid", Value=model.lacReportDetails.MoneyPaid?? (object)DBNull.Value,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@TotalMoneyPaid", Value=model.lacReportDetails.TotalMoneyPaid?? (object)DBNull.Value ,SqlDbType = SqlDbType.Int},
                        new SqlParameter { ParameterName = "@IsBookedHoliday", Value=model.lacReportDetails.IsBookedHoliday?? (object)DBNull.Value ,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@WhoWith", Value=model.lacReportDetails.WhoWith?? (object)DBNull.Value ,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@HolidayDestination", Value=model.lacReportDetails.HolidayDestination?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@DepartureDate", Value=model.lacReportDetails.DepartureDate?? (object)DBNull.Value ,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@ReturnDate", Value=model.lacReportDetails.ReturnDate?? (object)DBNull.Value,SqlDbType = SqlDbType.DateTime},
                        new SqlParameter { ParameterName = "@SupervisingSocialWorker", Value=model.lacReportDetails.SupervisingSocialWorker ?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar },
                        new SqlParameter { ParameterName = "@ReportDueDate", Value=model.lacReportDetails.ReportDueDate?? (object)DBNull.Value,SqlDbType = SqlDbType.Date},
                        new SqlParameter { ParameterName = "@IsPublish", Value=model.lacReportDetails.IsPublish?? (object)DBNull.Value,SqlDbType = SqlDbType.Bit},
                        new SqlParameter { ParameterName = "@YoungPersonsThroughtAndFeedback", Value=model.lacReportDetails.YoungPersonsThroughtAndFeedback?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@KnowRiskAssociatesWithYoungPerson", Value=model.lacReportDetails.KnowRiskAssociatesWithYoungPerson?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@CurrentStandardOfCompilations", Value=model.lacReportDetails.CurrentStandardOfCompilations?? (object)DBNull.Value,SqlDbType = SqlDbType.NVarChar},
                        new SqlParameter { ParameterName = "@CreatedUserID", Value=UserID,SqlDbType = SqlDbType.UniqueIdentifier},
                        new SqlParameter { ParameterName = "@WeeklyReportsAppointmentAttandance",Value=missingDatesTable,SqlDbType = SqlDbType.Structured,TypeName="LacReportMissingChildDates"},
                        objParam
                    };
                int result = context.ExecuteSqlProcedureWithOutParam(sqlparameters, "LacReportsAddUpdate");
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.LacReport), (model.lacReportDetails.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(model.lacReportDetails.CreatedDate), LocalAuthorityCareID: model.lacReportDetails.LocalAuthorityCareID);
                return result;

            }
        }

        public List<int?> YearDetailsGet(Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.LacReportsYearDetailsGet(LocalAuthorityCareID).ToList();
            }
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.LACReportDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.LacReport), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }


    }
}
