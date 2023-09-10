using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using System.Web.Mvc;

namespace Solaris.Modal.Models
{
    public class EmailTemplateViewModel
    {
        [AllowHtml]
        public string EmailBody { get; set; }       
        public EmailTemplatesGet_Result templateDetails { get; set; }
        public List<KeyValueClass> lstFields { get; set; }
        public string viewType { get; set; }
        public bool IsPublish { get; set; } = false;
    }
}
