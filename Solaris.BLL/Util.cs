using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.BLL
{
    public class Util
    {
    }

    public enum Activities
    {
        Add = 1,
        Edit = 2,
        Delete = 3,
        View = 4,
        Print = 5,
        Email = 6,
        LogIN = 7,
        LogOUT = 8,
        ExternalDocumentAdd=9,
        ExternalDocumentDelete=10,
        ExternalDocumentEmail=11,
        Download=12,
        EndedPlacement=13,
        ReactivatePlacement=14,
        ImageUpload=15,
        EditedAttended=16,
        EditedMissed=17,
        EditedDeliberatelyMissed=18,
        EdditedCancelled=19,
        EditedBooked=20,
        DownloadedExternalDocument=21
    }

    public enum ModuleDetails
    {
        Profile=1,
        DailyLog=2,
        WeeklyReport=3,
        ProgressionTargets=4,
        CareSupportPlan=5,
        LacReport=6,
        LacNotes=7,
        RiskAssessment=8,
        MonthlyReport=9,
        IncidentReport=10,
        MissingChildResources=11,
        SafetyPlan=12,
        MiscelliniousReport=13,
        PEPReport=14,
        AssignedTask=15,
        UserManagement=16,
        StaffManagement=17,
        EmailServerSetting=18,
        EmailTemplates=19,
        Setting=20,
        Units=21,
        AdminCenterDailyLog=22,
        IndependentLivingSkillInventiry=23,
        LocalAuthorities=24,
        CommandCenter=25,
        MissingAbsentLog=26,
        Appointments=27,
        AccidentReports=28,
        ActivityLog=29,
        UpdatedSupportPlan=30,
        KeyworkActivityPlanner=31
    }
        
}
