using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
    public class StaffDetailsModel
    {
        public string viewType { get; set; }
        public Solaris.DAL.StaffDetailsGet_Result staffDetails { get; set; } = new DAL.StaffDetailsGet_Result();

    }
}
