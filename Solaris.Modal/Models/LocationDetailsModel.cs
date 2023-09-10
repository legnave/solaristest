using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
namespace Solaris.Modal.Models
{
    public class LocationDetailsDataModel
    {
        public string ViewType { get; set; }
        public LocationDetailsGet_Result locationDetails { get; set; } = new LocationDetailsGet_Result();
        public List<LocationDetailsGet_Result> lstLocationDetails { get; set; } = new List<LocationDetailsGet_Result>();
    }
}
