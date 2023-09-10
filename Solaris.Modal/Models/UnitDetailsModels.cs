using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using System.ComponentModel.DataAnnotations;

namespace Solaris.Modal.Models
{
    public class UnitDetailsDataModel
    {
        public DailyLogAddModel dailyLogDetails { get; set; } = new DailyLogAddModel();
        public List<Solaris.DAL.UnitDetailsGet_Result> lstUnitDetails { get; set; } = new List<Solaris.DAL.UnitDetailsGet_Result>();
        public UnitDetailsGet_Result unitDetails { get; set; } = new UnitDetailsGet_Result();
        public List<UnitDetailsImagesGet_Result> lstImageDetails { get; set; }
        public List<LocalAuthorityCareListGet_Result> lstLocalAuthority { get; set; }
        public string viewType { get; set; }
    }

}



