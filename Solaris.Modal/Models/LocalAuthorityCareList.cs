using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Solaris.DAL;
using System.Web.Mvc;

namespace Solaris.Modal.Models
{
    public class LocalAuthorityCareList
    {
        public int ID { get; set; }
        public int LocalAuthorityID { get; set; }
        [Required]
        public string Name { get; set; }
        public string Photo { get; set; }
        public string Logo { get; set; }
        public string KeyworkerName { get; set; }
        public bool IsActive { get; set; } = true;
        [Required]
        public DateTime? PlacementStartDate { get; set; }
        [Required]
        public DateTime? DateOfBirth { get; set; }
        public string Allergies { get; set; }
        public string Gender { get; set; }
        public string EthnicOrigin { get; set; }
        public string MedicalCondition { get; set; }
        public string Education { get; set; }
        public int Languages { get; set; }
        public string ClientContactNo { get; set; }
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string ClientEmailAddress { get; set; }
        public string ReasonForReferral { get; set; }
        public string RiskSummary { get; set; }
        public string IdentifiedNeeds { get; set; }
        public int InEducationTraining { get; set; }
        public int JobReady { get; set; }
        public int Employed { get; set; }
        public int FullIndependence { get; set; }
        public int MedicalRegistration { get; set; }
    }


    public class LocalAuthorityCareListViewModel
    {
        public bool IsPublish { get; set; } = false;
        public bool IsFirst { get; set; } = false;
        public bool IsPrint { get; set; } = false;
        public string viewType { get; set; }
        public LocalAuthorityCareListGet_Result localAuthorityCareList { get; set; } = new LocalAuthorityCareListGet_Result();
        public List<LocalAuthorityCareFamilyContactsGET_Result> lstFamilyContactDetails { get; set; } = new List<LocalAuthorityCareFamilyContactsGET_Result>();
        public List<LocalAuthorityCareHealthContactsGET_Result> lstHealthContactDetails { get; set; } = new List<LocalAuthorityCareHealthContactsGET_Result>();
        public List<LocalAuthorityCareProfessionalsGET_Result> lstCareProfessionalDetails { get; set; } = new List<LocalAuthorityCareProfessionalsGET_Result>();
        public List<int?> lstMonthDetails = new List<int?>();
        public List<int?> lstYearDetails = new List<int?>();
        public List<WeeklyReportsGet_Result> lstWeeklyReport = new List<WeeklyReportsGet_Result>();
        public ProfileViewModel profileViewModel { get; set; } = new ProfileViewModel();

        public List<IncidentReportDetailsLatestPublishedGet_Result> lstIncidentReports = new List<IncidentReportDetailsLatestPublishedGet_Result>();
        public List<GetWeeklyAttendanceDetails_Result> lstWeeklyAttendanceScore { get; set; } = new List<GetWeeklyAttendanceDetails_Result>();
        public WeeklyReportsLatestCreatedGet_Result weeklyReports { get; set; } = new WeeklyReportsLatestCreatedGet_Result();
        public IEnumerable<SelectListItem> UnitList { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> LocalAuthorityList { get; set; } = new List<SelectListItem>();

        public IEnumerable<LocalAuthorityGet_Result> lstLocalAuthority { get; set; } = new List<LocalAuthorityGet_Result>();

        public bool IsWeeklyReportMonthlyView { get; set; } = false;
        public WeeklyReportGetWithFilter_Result weeklyReportMonthlyView = new WeeklyReportGetWithFilter_Result();
        public bool IsWeeklyReportQuerterView { get; set; } = false;
        public WeeklyReportGetWithFilter_Result weeklyReportQuerterView = new WeeklyReportGetWithFilter_Result();
        public bool IsWeeklyReportHalfYearlyView { get; set; } = false;
        public WeeklyReportGetWithFilter_Result weeklyReportHalfYearlyView = new WeeklyReportGetWithFilter_Result();
        public bool IsWeeklyReportYearlyView { get; set; } = false;
        public WeeklyReportGetWithFilter_Result weeklyReportYearlyView = new WeeklyReportGetWithFilter_Result();

        public List<localAuthorityCareListReportCountGet_Result> lstReportCount = new List<localAuthorityCareListReportCountGet_Result>();
        public List<LocalAuthorityCareDocumentDetailsGetWithCount_Result> lstReportDocumentCount = new List<LocalAuthorityCareDocumentDetailsGetWithCount_Result>();
        public List<ProgressionTargetsGet_Result> lstProgressionTargets { get; set; } = new List<ProgressionTargetsGet_Result>();
        public bool IsNew { get; set; } = false;
        public int ID { get; set; }
        public string ToEmail { get; set; }

        public DateTime MonthlyViewStartDate { get; set; }
        public DateTime MonthlyViewEndDate { get; set; }

        public DateTime QuarterViewStartDate { get; set; }
        public DateTime QuarterViewEndDate { get; set; }

        public DateTime HalfYearlyViewStartDate { get; set; }
        public DateTime HalfYearlyViewEndDate { get; set; }

        public DateTime YearlyViewStartDate { get; set; }
        public DateTime YearlyViewEndDate { get; set; }
        public string DOBDay { get; set; }
        public string DOBMonth { get; set; }
        public string DOBYear { get; set; }
        public string PlacementDay { get; set; }
        public string PlacementMonth { get; set; }
        public string PlacementYear { get; set; }
        public bool IsCurrentAppointments { get; set; } = false;
        public Guid? CurrentAppointmentID { get; set; }
        public string ProfileLogo { get; set; }
        public CSPSViewModel CSPSDetails = new CSPSViewModel();
    }

    public class ProfileViewModel
    {
        public List<weeklymonths> lstMonths { get; set; } = new List<weeklymonths>();
    }

    public class weeklymonths
    {
        public int month { get; set; }
        public int year { get; set; }

        public List<WeeklyReportsGetByMonthYear_Result> lstWeeklyReport { get; set; } = new List<WeeklyReportsGetByMonthYear_Result>();
        public List<LocalAuthorityCareImagesGet_Result> lstProfileImages { get; set; } = new List<LocalAuthorityCareImagesGet_Result>();
        public List<DailyLogsMonthWiseGet_Result> lstDailyLogs { get; set; } = new List<DailyLogsMonthWiseGet_Result>();
    }

    public class CSPSViewModel
    {
        public WeeklyReportsLatestCreatedGet_Result weeklyReports { get; set; } = new WeeklyReportsLatestCreatedGet_Result();
        public List<ProgressionTargetsGet_Result> lstProgressionTargets { get; set; } = new List<ProgressionTargetsGet_Result>();
        public Decimal AppointmentScore { get; set; }
        public Guid LocalAuthorityCareID { get; set; }

    }

}
