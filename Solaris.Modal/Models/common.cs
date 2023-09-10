using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Net.Mime;
using System.Web;
using System.IO;


namespace Solaris.Modal.Models
{
    public class UploadedFiles
    {
        public int ID { get; set; }
        public int type { get; set; }
        public string FileName { get; set; }
        public string OriginalFileName { get; set; }
    }




    public enum enumUserRoles
    {
        [Display(Name = "Super Administrator")]
        SuperAdmin = 1,

        [Display(Name = "Administrator")]
        Administrator = 2,

        [Display(Name = "Staff User")]
        StaffUser = 3,

        [Display(Name = "Guest User")]
        GuestUser = 4,
    }

    public enum AuthorisedCommentFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Name,
        JobTitle,
        Organisation,
        Comments,
        Source

    }

    public enum DailyLogFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ChildName,
        ReportLink,
        Name,
        TimeStamp,
        LogDate,
        StaffOnDuty,
        IsRelevent,
        Description
    }
    public enum ForgotPasswordFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        UserName,
        Password,
        FullName,
        EmailID,
        PhoneNo
    }

    public enum IncidentReportFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ReportLink,
        ChildName,
        NameOfYoungPerson,
        StaffOnDuty,
        DateOfIncident,
        NameOfOtherInvolved,
        UnitAddress,
        LedUpToTheIncident,
        NarrateIncident,
        UnitManegerName,
        UnitManegerDateTime,
        PoliceDateTime,
        SocialWorkerDateTime,
        YoungPersonName,
        YoungPersonRelationship,
        YoungPersonDateTime,
        WitnessName,
        ManagerName,
        JobTitle,
        ManagerComment,
        ManagerName1,
        ManagerDate1,
        ManagerName2,
        ManagerDate2,
        WitnessSignature1,
        WitnessSignatureDate1,
        WitnessSignature2,
        WitnessSignatureDate2,
        WitnessSignature3,
        WitnessSignatureDate3,
        ReportDueDate,
        UnitManager,
        Police,
        SocialWorker,
        FamilyYoungPerson
    }

    public enum ChildProfileFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Name,
        Photo,
        ReportLink,
        Logo,
        ChildName,
        KeyworkerName,
        IsActive,
        PlacementStartDate,
        DateOfBirth,
        Allergies,
        Gender,
        EthnicOrigin,
        MedicalCondition,
        Education,
        Languages,
        ClientContactNo,
        ClientEmailAddress,
        ReasonForReferral,
        RiskSummary,
        IdentifiedNeeds,
        InEducationTraining,
        JobReady,
        Employed,
        FullIndependence,
        MedicalRegistration,
        HealthSummary,
        EducationSchool,
        EducationCourse,
        EducationLevel,
        EducationPhone,
        EmploymentSchool,
        EmploymentCourse,
        EmploymentLevel,
        EmploymentPhone,
        IsPublish,
        UnitName,
        LocalAuthorityName
    }

    public enum WeeklyReportFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ReportLink,
        ChildName,
        FromDate,
        ToDate,
        ClientName,
        DOB,
        CreatedBy,
        PersonalHygiene,
        PersonalHygieneScore,
        Cooking,
        CookingScore,
        EmotionalWelbeing,
        EmotionalWelbeingScore,
        SocialInteraction,
        SocialInteractionScore,
        PhysicalHealth,
        PhysicalHealthScore,
        EducationTraining,
        EducationTrainingScore,
        Employement,
        EmployementScore,
        KeyworkDeleveredBy,
        HoursAcrossWeek,
        OutcomeAction,
        FollowupAction,
        IsPublish,
        KeyworkSession,
        ReportDueDate,
        SideNotes,
        GeneralBudgeting,
        GeneralBudgetingScore,
        CoOperationCompilance,
        CoOperationCompilanceScore,
        KnowledgeOfLocalResources,
        KnowledgeOfLocalResourcesScore,
        BullyingOnce,
        BullyingMultiple,
        FireSettingOnce,
        FireSettingMutiple,
        CriminalOnce,
        CriminalMultiple,
        PropertyOnce,
        PropertyMultiple,
        IndoreOnce,
        IndoreMultiple,
        GrugDealingOnce,
        GrugDealingMultiple,
        RacialAbuseonce,
        RacialAbuseMultiple,
        VerbalAbuseOnce,
        VerbalAbuseMultiple,
        ArgumentOnce,
        ArgumentMultiple,
        AssaultOnce,
        AssaultMutiple,
        NonCoOperationOnce,
        NonCoOperationMutiple,
        UnAthorisedAbsenceOnce,
        UnAthorisedAbsenceMultiple,
        SexulisedOnce,
        SexulisedMultiple,
        IncitingTerroristOnce,
        IncitingTerroristMultiple,
        SelfHarmOnce,
        SelfHarmMultiple,
        SuicidalOnce,
        SuicidalMultiple,
        TheftOnce,
        TheftMultiple,
        DrugSubstanceUseOnce,
        DrugSubstanceUseMultiple,
        ReportDate
    }

    public enum CareSupportPlanFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ReportLink,
        ChildName,
        InitialCarePlan,
        UpdatedCarePlan,
        NameOfChild,
        PlanCreatedBy,
        PlanDate,
        PlacementDate,
        PossibleLengthOfPlacement,
        InformationAboutChild,
        //IsInitital1,
        //IsInitital2,
        //IsInitital3,
        //IsUpdated1,
        //IsUpdated2,
        //IsUpdated3,
        AdditionalInformation,
        PlacementOverview,
        IsPublish,
        ReportDueDate,
        PersonalHygieneDescription,
        PersonalHygieneScoreOutOf10,
        PersonalHygieneScoreNextThreeMonth,
        CookingBudgetingDescription,
        CookingBudgetingScoreOutOf10,
        CookingBudgetingScoreNextThreeMonth,
        EmotionalWellbeingDescription,
        EmotionalWellbeingScoreOutOf10,
        EmotionalWellbeingNextThreeMonth,
        SocialInteractionDescription,
        SocialInteractionScoreOutOf10,
        SocialInteractionScoreNextThreeMonth,
        PhysicalHealthDescription,
        PhysicalHealthScoreOutOf10,
        PhysicalHealthScoreNextThreeMonth,
        EmploymentDescription,
        EmploymentScoreOutOf10,
        EmploymentScoreNextThreeMonth,
        KnowledgeOfLocalResourcesDescription,
        KnowledgeOfLocalResourcesScoreOutOf10,
        KnowledgeOfLocalResourcesScoreNextThre,
        EducationTrainingDescription,
        EducationTrainingScoreOutOf10,
        EducationTrainingScoreNextThreeMonth,
        CoOperationAndCompilanceDescription,
        CoOperationAndCompilanceScoreOutOf10,
        CoOperationAndCompilanceScoreNextThreeMonth,
        EducatonTrainingAttendanceDescription,
        EducatonTrainingAttendanceScoreOutOf10,
        EducatonTrainingAttendanceScoreNextThreeMonth,
        AppointmentAttendanceDescription,
        AppointmentAttendanceScoreOutOf10,
        AppointmentAttendanceScoreNextThreeMonth,
        GenenralBudgetingDescription,
        GenenralBudgetingScoreOutOf10,
        GenenralBudgetingScoreNextThreeMonth,
        AllocatedKeyWorker,
        IndentifiedBarriers,
        OvercomeBarriers
    }

    public enum miscelliniousReportFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        ChildName,
        Photo,
        Logo,
        NameOfDocument,
        ReportDate,
        CreatedBy,
        ReportContent,
        ReportLink

        //public string FileName { get; set; }
        //public string OriginalFileName { get; set; }
        //public string ReportTitle { get; set; }
        //public Nullable<System.DateTime> ReportDate { get; set; }
        //public Nullable<bool> IsPublish { get; set; }
    }

    public enum pepReportFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ChildName,
        NameOfDocument,
        DateOfPlan,
        DateOfCreation,
        CreatedBy,
        ReportDetails,
        ReportLink
    }

    public enum missingChildResourcesReportFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ChildName,
        Address,
        FriendsPhoneNo,
        CurrentConcern,
        PhysicalAppearance,
        Ethnicity,
        Height,
        EyeColor,
        HairColor,
        ClothingWaering,
        Tatoos,
        FamilyMemberName,
        FamilyMembeRelation,
        FamilyMembePhoneNo,
        FamilyMembeEmailID,
        FamilyMemberAddress,
        OtherPeopleName,
        OtherPeopleRelation,
        OtherPeoplePhoneNo,
        OtherPeopleEmailID,
        OtherPeopleAddress,
        ReportLink,
        CreatedDate
    }

    public enum riskAssessmentReportFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ChildName,
        CreatedDate,
        CreatedBy,
        PhysicalSelfInjury,
        PhysicalSelfInjuryRiskLevel,
        DrugAbuse,
        DrugAbuseRiskLevel,
        AlcoholAbuse,
        AlcoholAbuseRiskLevel,
        DeliberateStarvation,
        DeliberateStarvationRiskLevel,
        DeliberatelyMissing,
        DeliberatelyMissingRiskLevel,
        SelfNeglect,
        SelfNeglectRiskLevel,
        SuicidalIdeation,
        SuicidalIdeationRiskLevel,
        SuicidalNBehaviour,
        SuicidalNBehaviourRiskLevel,
        DescribeRiskOfHarmToSelf,
        SelfPeopleResourcesToManageRisk,
        SelfMeasuresTakenToManageRiskSelf,
        SelfTimeFrameToActionRiskMeasures,
        OthersPhysicalInjury,
        OthersPhysicalInjuryRiskLevel,
        OthersDrugAbuseOther,
        OthersDrugAbuseOtherRiskLevel,
        OthersAlcoholbuseOther,
        OthersAlcoholbuseOtherRiskLevel,
        OthersSexualExploitation,
        OthersSexualExploitationRiskLevel,
        OthersCriminalising,
        OthersCriminalisingRiskLevel,
        OthersReligious,
        OthersReligiousRiskLevel,
        OthersGangGrooming,
        OthersGangGroomingRiskLevel,
        OthersStalking,
        OthersStalkingRiskLevel,
        OthersDomestic,
        OthersDomesticRiskLevel,
        OtherCyberBullying,
        OtherCyberBullyingRiskLevel,
        OtherFinancialAbuse,
        OtherFinancialAbuseRiskLevel,
        OtherPsychological,
        OtherPsychologicalRiskLevel,
        OthersExpoiltationBy,
        YPPeopleResourcesToManageRisk,
        YPMeasuresTakenToManageRisk,
        YPTimeFrameToActionRisk,
        DescribeRisksOfHarmYP,
        RiskPhysicalHarm,
        RiskPhysicalHarmRiskLevel,
        RiskGrugAbuse,
        RiskGrugAbuseRiskLevel,
        RiskAlcoholAbuse,
        RiskAlcoholAbuseRiskLevel,
        RiskCyberBullying,
        RiskCyberBullyingRiskLevel,
        RiskCriminalising,
        RiskCriminalisingRiskLevel,
        RiskReligious,
        RiskReligiousRiskLevel,
        RiskGangGrooming,
        RiskGangGroomingRiskLevel,
        RiskSexualExploitation,
        RiskSexualExploitationRiskLevel,
        RiskFinancialExploitation,
        RiskFinancialExploitationRiskLevel,
        RiskStalkingRelationships,
        RiskStalkingRelationshipsRiskLevel,
        RiskPropertyDamage,
        RiskPropertyDamageRiskLevel,
        RiskTheft,
        RiskTheftRiskLevel,
        RiskExploitationToOthers,
        YOPeopleResourcesToManageRisk,
        YOMeasuresTakenToRisk,
        YOTimeToAction,
        ReportDueDate,
        ReportLink
    }

    public enum lacNotesReportFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ChildName,
        ReportDate,
        StaffInvolved,
        CareProfessionalInvolved,
        DetailsOfLacReview,
        ReportDueDate,
        ReportLink
    }

    public enum lacReportsReportFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ChildName,
        CreatedBy,
        CreatedDate,
        DateOfNextReview,
        AllocatedKeyWorker,
        LacReview,
        PregressInPlacement,
        StabilityOfPlacement,
        IsYoungPersonMissing,
        RelationshipWithOtherUnit,
        BehaiourAtPlacement,
        ViewsFromKeyworkSession,
        KnowledgeOfCommunityResources,
        IsHealthPlanActionTaken,
        GeneralStateOfPhysicalHealth,
        LastDateOfHospitalAppointment,
        LastDateOfDentalAppointment,
        LastDateOfOpticalAppointment,
        EmotionalWellbeing,
        LatestPepDate,
        IsPEPtargetReached,
        BarriersPreventing,
        WhatActionWereTaken,
        PEPTargetReachedList,
        LastParentEveningDate,
        WhoAttended,
        IsAnyInternalOrFixedOfEducation,
        InternalOrFixedDetails,
        ContactArrangement,
        IsAnyInternalOrFixedOfLife,
        IsAnyInternalOrFixedOfLifeStatus,
        WorkUndertakenWithYoungPerson,
        ProgressMadeOfIndependantSkill,
        ActionOfIndependentSkill,
        AchievedActions,
        WhereSavingHeld,
        MoneyPaid,
        TotalMoneyPaid,
        IsBookedHoliday,
        WhoWith,
        HolidayDestination,
        DepartureDate,
        ReturnDate,
        SupervisingSocialWorker,
        ReportDueDate,
        IsPublish,
        YoungPersonsThroughtAndFeedback,
        KnowRiskAssociatesWithYoungPerson,
        CurrentStandardOfCompilations,
        ReportLink
    }

    public enum monthlyReportReportFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ChildName,
        CreatedBy,
        Month,
        Year,
        Overview,
        Achievements,
        SkillInNeedOfSupport,
        PlanedActionForImprovements,
        ReportDueDate,
        ReportLink
    }

    public enum SafetyPlanReportFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ChildName,
        CurrentLevelOfPhysical,
        EmotionalRiskWithoutIntervention,
        SafetyPlanForWhatRisk,
        DateOfReview,
        ClientName,
        KeyWorker,
        KeyWorkerEmail,
        SocialWorker,
        SocialWorkerEmail,
        SolicitorsContact,
        SolicitorsContactEmail,
        GP,
        GpEmail,
        PoliceContact,
        PoliceContactEmail,
        MisperUnit,
        MisperUnitEmail,
        Yos,
        YosEmail,
        CurrentEmotionalRisk,
        CurrentRiskBahaviour,
        PeopleResourcesToRisk,
        MeasuresTakenToManageRisk,
        TimeFrameToActionRisk,
        ReportDueDate,
        ReportLink
    }
    public enum AppointmentsFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ChildName,
        ReportLink,
        Date,
        Time,
        NameOfStaffMakingEntry,
        AppointmentWithWho,
        Address,
        AccompaniedByWho,
        Notes,
        Type,
        Title
    }

    public enum AppointmentsDairyFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ChildName,
        ReportLink,
        Month,
        Year,
        AppointmentsDairyList
    }
    public enum IndependentLivingSkillAssessmentFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ChildName,
        ReportLink,
        DateOfAssessment
    }

    public enum KeyworkActivityPlannerFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ChildName,
        ReportLink,
        FromDate,
        ToDate
    }

    public enum MissingAbsentLogFields
    {
        SolarisLogo,
        CompanyLogo,
        CompanyName,
        Photo,
        Logo,
        ChildName,
        ReportLink,
        LogDate,
        Status,
        IsMissing,
        MissingReference,
        MissingPoliceCADNumber,
        IsUnAuthoriseAbsence,
        UnAuthoriseAbsenceReference,
        UnAuthoriseAbsencePoliceCAD,
        IsAuthoriseAbsence,
        ReturnDate,
        IsSleptAtUnit,
        IsPublish

    }
    public enum enumSettingKeys
    {
        BeforeOverdueDays,
        Logo,
        ClientName,
        IsMonthlyReport
    }

    public enum enumReportType
    {
        ProfilePage = 1,
        DailyLog = 2,
        WeeklyReport = 3,
        MonthlyReport = 4,
        MissingAbsentLog = 5,
        Appointments = 6,
        CareSupportPlan = 7,
        LacReport = 8,
        LacNotes = 9,
        RiskAssessment = 10,
        InsidentReport = 11,
        MissingChildResources = 12,
        SafetyPlan = 13,
        IndependentLivingSkillAssessment = 14,
        MiscelliniousReports = 15,
        PEPReport = 16,
        AccidentReport = 17,
        UpdatedSupportPlan=18,
        KeyworkReport=19,
        KeyworkReportReview = 20
    }

    public class AuthorisedCommentModel
    {
        public string Name { get; set; }
        public string JobTitle { get; set; }
        public string Organisation { get; set; }
        public string Comments { get; set; }
        public string Source { get; set; }
        public string Title { get; set; }
        public string Link { get; set; }
    }

    public class KeyValueClass
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class EmailSendModel
    {
        public int ID { get; set; }
        public Guid? NewID { get; set; }
        public string ToEmail { get; set; }
        public Guid LocalAuthorityCareID { get; set; }
    }

    public class common
    {
        public static Boolean SentMail(string from, string to, string cc, string subject, string body, string smtp, string userId, string password, int port, bool Authentication, bool DefaultCredential, string aliasname, AlternateView altView = null, bool IsEmegrgencyMail = false, string commonPath = "", byte[] attachment = null, List<MultipleAttachment> _attachments = null)
        {
            try
            {
                MailMessage msg = new MailMessage();
                body = "<html><head></head>" + body + "</html>";
                msg.From = new MailAddress("\"" + aliasname + "\"" + from);
                msg.To.Add(new MailAddress(to));
                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;


                if (attachment != null)
                {
                    System.Net.Mail.Attachment attachments = new System.Net.Mail.Attachment(new MemoryStream(attachment), "attachment.pdf");
                    msg.Attachments.Add(attachments);
                }
                if (_attachments != null)
                {
                    foreach (var att in _attachments)
                    {
                        System.Net.Mail.Attachment attachments = new System.Net.Mail.Attachment(new MemoryStream(att.AttachmentFile), att.FileName);
                        msg.Attachments.Add(attachments);
                    }
                }
                if (altView != null)
                {
                    msg.AlternateViews.Add(altView);
                }
                msg.Priority = MailPriority.High;
                if (!string.IsNullOrEmpty(cc))
                    msg.CC.Add(cc);
                SmtpClient c = new SmtpClient(smtp);

                if (DefaultCredential == true)
                {
                    c.UseDefaultCredentials = true;
                }
                else
                {
                    c.Credentials = new System.Net.NetworkCredential(userId, password);
                }
                c.Port = Convert.ToInt16(port);
                c.EnableSsl = Authentication;
                c.Timeout = 1000000000;
                c.Send(msg);
                msg.Dispose();
                //
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public static string GetSTatusClass(bool? IsPublished, DateTime? ReportDueDate, int DueDays, int? StaffID)
        {
            string strClass = "";
            var currentDate = DateTime.UtcNow.Date;
            var startDate = ReportDueDate.HasValue ? ReportDueDate.Value.AddDays(-DueDays).Date : currentDate;
            var endDate = ReportDueDate.HasValue ? ReportDueDate.Value.Date : currentDate;
            if (IsPublished == true)
            {
                strClass = "bg-green";
            }
            else if ((IsPublished == false || IsPublished == null) && currentDate > startDate && currentDate <= endDate)
            {
                strClass = "bg-dyellow";
            }
            else if ((IsPublished == false || IsPublished == null) && ReportDueDate < currentDate)
            {
                strClass = "bg-red";
            }
            else if (StaffID.HasValue && StaffID.Value > 0)
            {
                strClass = "bg-gray-light";
            }
            else
            {
                strClass = "";
            }
            return strClass;
        }

        public static string GetDaySuffix(int day)
        {
            switch (day)
            {
                case 1:
                case 21:
                case 31:
                    return "st";
                case 2:
                case 22:
                    return "nd";
                case 3:
                case 23:
                    return "rd";
                default:
                    return "th";
            }
        }

        public static bool AuthenticateUserPermission(int moduleId, string permissionType)
        {
            Guid UserID = Guid.Parse(HttpContext.Current.Session["UserID"].ToString());
            //var userPermission=new Solaris.
            return false;
        }
    }

    public enum enumPermissionType
    {
        Add,
        Edit,
        Delete,
        View
    }

    public class ReportTypes
    {
        public static Int32 DailyLogs { get; set; } = 1;
        public static Int32 WeeklyReport { get; set; } = 2;
        public static Int32 MonthlyReport { get; set; } = 3;
        public static Int32 ProgressionTargets { get; set; } = 4;
        public static Int32 CareSupportPlan { get; set; } = 5;
        public static Int32 LacReports { get; set; } = 6;
        public static Int32 LacNotes { get; set; } = 7;
        public static Int32 RiskAssessment { get; set; } = 8;
        public static Int32 IncidentReport { get; set; } = 9;
        public static Int32 MissingChildReports { get; set; } = 10;
        public static Int32 SafetyPlan { get; set; } = 11;
        public static Int32 IndependentLivingAssessment { get; set; } = 12;
        public static Int32 MiscellaneousReport { get; set; } = 13;
        public static Int32 PEPReports { get; set; } = 14;
    }

    public static class GlobalResource
    {
        public static string GetGlobalResources(string fileName, string key)
        {
            var val = HttpContext.GetGlobalResourceObject(fileName.Trim(), key);
            if (HttpContext.GetGlobalResourceObject(fileName.Trim(), key) != null)
            {
                return HttpContext.GetGlobalResourceObject(fileName.Trim(), key).ToString();
            }
            else
            {
                return key;
            }
        }
    }

    public class MultipleAttachment
    {
        public string FileName { get; set; }
        public byte[] AttachmentFile { get; set; }
    }
}


