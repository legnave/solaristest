using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.DAL
{
    public partial class LocalAuthorityCareHealthContactsGET_Result
    {
        public bool IsDeleted { get; set; } = false;
    }

    public partial class LocalAuthorityCareFamilyContactsGET_Result
    {
        public bool IsDeleted { get; set; } = false;
    }
    public partial class LocalAuthorityCareProfessionalsGET_Result
    {
        public bool IsDeleted { get; set; } = false;
    }

    public partial class AppointmentsGet_Result
    {
        public string AppointmentTime { get; set; }
    }

    public partial class ActivityLogWithPagination_Result
    {
        public string strLogDate { get; set; }
    }

    public partial class ActivityEmailLogWithPagination_Result
    {
        public string strLogDate { get; set; }
    }
    //public partial class LocalAuthorityCareHealthContactsGET_Result
    //{
    //    [NotMapped]
    //    public string Address { get; set; }
    //}
}


