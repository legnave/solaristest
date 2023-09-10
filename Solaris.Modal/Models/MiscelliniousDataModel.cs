using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
    public class MiscelliniousDataModel
    {

        public Guid LocalAuthorityCareID { get; set; }
        public string Type { get; set; }
        public MiscellanousDetailsGet_Result MiscellanousDetails { get; set; }
        public bool IsPublish { get; set; } = false;
        public List<MiscellanousDetailsFamilyContactsGET_Result> lstFamilyContacts { get; set; } = new List<MiscellanousDetailsFamilyContactsGET_Result>();
        public List<MiscellanousDetailsFriendsContactsGET_Result> lstFriendsContacts { get; set; } = new List<MiscellanousDetailsFriendsContactsGET_Result>();
        public List<MiscellanousDetailsImagesGet_Result> lstImageDetails { get; set; } = new List<MiscellanousDetailsImagesGet_Result>();
        public List<MiscellanousDetailsLocalAreaGET_Result> lstLocalAreaDetails { get; set; } = new List<MiscellanousDetailsLocalAreaGET_Result>();

    }
}
