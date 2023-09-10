using Newtonsoft.Json.Linq;
using Solaris.BLL;
using Solaris.BLL.Account;
using Solaris.BLL.Admin;
using Solaris.BLL.TeamDashboard;
using Solaris.Modal.Models;
using Solaris.Web.Helpers;
using Solaris.Web.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Solaris.Web.Controllers
{
    public class PrintController : Controller
    {
        public async Task GeneratePDF(int type, Guid LocalAuthorityCareID, Guid? ID, DateTime? LogDate, int? NewID)
        {
            byte[] fileContent = new byte[] { };
            Guid? UserID = null;
            if (UserSession.userDetails != null)
                UserID = UserSession.userDetails.ID;
            fileContent = await PDFModel.GeneratePDf(type, LocalAuthorityCareID, ID, LogDate, NewID, UserID);
            int length = fileContent == null ? 0 : fileContent.Length;
            HttpContext.Response.ContentType = "application/pdf";
            HttpContext.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + "print.pdf" + "\"");
            HttpContext.Response.AddHeader("Content-Length", Convert.ToString(length));
            HttpContext.Response.BinaryWrite(fileContent);
            HttpContext.Response.End();
            try
            {
                
            }
            catch (Exception ex) { }
        }
    }
}