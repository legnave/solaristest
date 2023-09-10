using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
    public class LocalAuthorityViewModel
    {
        public string ViewType { get; set; }
        public List<Solaris.DAL.LocalAuthorityGet_Result> lstLocalAuthorities { get; set; } = new List<DAL.LocalAuthorityGet_Result>();
        public Solaris.DAL.LocalAuthorityGet_Result localAuthorities { get; set; } = new DAL.LocalAuthorityGet_Result();
    }
}
