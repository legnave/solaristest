using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
    public class MisceliniourReportAddModel : EmailSendModel
    {
        public bool IsPublish { get; set; } = false;
        public string type { get; set; }
        public Guid LocalAuthorityCareID { get; set; }
        public Solaris.DAL.MiscellanousDetailsGet_Result MiscellanousDetail { get; set; } = new DAL.MiscellanousDetailsGet_Result();

        public List<MiscellanousDetailsFamilyContactsGET_Result> lstFamilyContacts { get; set; } = new List<MiscellanousDetailsFamilyContactsGET_Result>();
        public List<MiscellanousDetailsFriendsContactsGET_Result> lstFriendsContacts { get; set; } = new List<MiscellanousDetailsFriendsContactsGET_Result>();
        public List<MiscellanousDetailsImagesGet_Result> lstImageDetails { get; set; } = new List<MiscellanousDetailsImagesGet_Result>();
        public List<MiscellanousDetailsLocalAreaGET_Result> lstLocalAreaDetails { get; set; } = new List<MiscellanousDetailsLocalAreaGET_Result>();


    }

    public class PEPReportAddModel : EmailSendModel
    {
        public string type { get; set; }
        public bool IsPublish { get; set; } = false;
        public Guid LocalAuthorityCareID { get; set; }
        public Solaris.DAL.PEPReportDetailsGet_Result pepReportDetails { get; set; } = new DAL.PEPReportDetailsGet_Result();
    }

    public class MissingAbsentLogAddModel : EmailSendModel
    {
        public bool IsShowAll { get; set; }
        public string Month { get; set; }
        public int Year { get; set; }
        public int _Month { get; set; }
        public string type { get; set; }
        public bool IsPublish { get; set; } = false;
        public Guid LocalAuthorityCareID { get; set; }
        public List<int?> lstYears { get; set; } = new List<int?>();
        public List<Solaris.DAL.MissingAbsentLogGet_Result> LogList = new List<MissingAbsentLogGet_Result>();
        public Solaris.DAL.MissingAbsentLogGet_Result logDetails { get; set; } = new DAL.MissingAbsentLogGet_Result();
        public List<KeyValueClass> LstMonths = new List<KeyValueClass>();
        public LocalAuthorityCareListGet_Result LocalAuthorityDetails { get; set; } = new LocalAuthorityCareListGet_Result();
        public UnitDetailsGet_Result UnitDetails = new UnitDetailsGet_Result();
    }
}
