using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
namespace Solaris.Modal.Models
{
    public class MissingChildAddModel
    {
        public Guid LocalAuthorityCareID { get; set; }
        public string Type { get; set; }
        public MissingChildResourcesGet_Result MissingChildResourcesDetails { get; set; }
        public LocalAuthorityCareListGet_Result localAuthorityDetails
        {
            get; set;
        }
        public bool IsPublish { get; set; } = false;
        public List<MissingChildResourcesGet_Result> lstMissingChildResourcesDetails { get; set; } = new List<MissingChildResourcesGet_Result>();
        public List<MissingChildResourcesImageDetailsGet_Result> lstImageDetails { get; set; } = new List<MissingChildResourcesImageDetailsGet_Result>();
        public List<MissingChildResourcesLocationsGet_Result> lstLocationDetails { get; set; } = new List<MissingChildResourcesLocationsGet_Result>();
        public List<MissingChildResourcesFamilyContactsGET_Result> lstFamilyContacts { get; set; } = new List<MissingChildResourcesFamilyContactsGET_Result>();
        public List<MissingChildResourcesFriendsContactsGET_Result> lstFriendsContacts { get; set; } = new List<MissingChildResourcesFriendsContactsGET_Result>();
        public List<MissingChildResourcesLocalAreaGET_Result> lstLocalAreaDetails { get; set; } = new List<MissingChildResourcesLocalAreaGET_Result>();
    }
}
