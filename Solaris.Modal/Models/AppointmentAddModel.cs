using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
    public class AppointmentAddModel : EmailSendModel
    {
        public int Year { get; set; }
        public int Hour { get; set; }
        public int Minute { get; set; }
        public string HoursType { get; set; }

        public List<int> HoursList = new List<int>();
        public List<int> MinuteList = new List<int>();
        public List<string> HoursTypeList = new List<string>();
        public TimeSpan AppointmentTime { get; set; } = DateTime.Now.TimeOfDay;
        public Guid LocalAuthorityCareID { get; set; }
        public string type { get; set; }
        public bool IsAll { get; set; }
        public LocalAuthorityCareListGet_Result localAuthorityDetails { get; set; }
        public List<KeyValueClass> LstMonths = new List<KeyValueClass>();
        public AppointmentsGet_Result AppointmentDetails { get; set; } = new AppointmentsGet_Result();
        public List<AppointmentsGet_Result> AppointmentList { get; set; } = new List<AppointmentsGet_Result>();
    }
}
