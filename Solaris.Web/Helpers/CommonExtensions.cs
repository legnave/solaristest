using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Solaris.BLL;
using System.Web.Mvc;
using Solaris.Modal.Models;
using HiQPdf;
using static System.Net.WebRequestMethods;
using System.IO;
using Solaris.Common;
using Autofac;
using Solaris.BLL.Account;

namespace Solaris.Web.Helpers
{
    public static class CommonExtensions
    {
        public static bool AuthenticateUserPermission(int ModuleID, string PermissionType, Guid? LocalAuthorityCareID = null)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var userDetailsBll = scope.Resolve<IUserDetailsBLL>();
                Guid UserID = Guid.Parse(HttpContext.Current.Session["UserID"].ToString());
                var data = userDetailsBll.UsersPermissionGet(UserID, ModuleID, LocalAuthorityCareID).FirstOrDefault();
                if (data != null)
                {
                    if (data.IsSuperAdmin || PermissionType == enumPermissionType.Add.ToString() && data.IsAdd)
                    {
                        return true;
                    }
                    else if (data.IsSuperAdmin || PermissionType == enumPermissionType.Edit.ToString() && data.IsEdit)
                    {
                        return true;
                    }
                    else if (data.IsSuperAdmin || PermissionType == enumPermissionType.View.ToString() && data.IsView)
                    {
                        return true;
                    }
                    else if (data.IsSuperAdmin || PermissionType == enumPermissionType.Delete.ToString() && data.IsDelete)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
                
        }

        public static byte[] ConvertToPdf(string htmlCode)
        {
            HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

            // set browser width
            htmlToPdfConverter.BrowserWidth = 1200;

            // set HTML Load timeout
            htmlToPdfConverter.HtmlLoadedTimeout = 200;

            // set PDF page size and orientation
            htmlToPdfConverter.Document.PageSize = PdfPageSize.A4;
            htmlToPdfConverter.Document.PageOrientation = PdfPageOrientation.Portrait;

            // set PDF page margins
            htmlToPdfConverter.Document.Margins = new PdfMargins(0);

            // set a wait time before starting the conversion
            htmlToPdfConverter.WaitBeforeConvert = 2;

            // convert HTML to PDF
            byte[] pdfBuffer = null;


            // convert HTML code           
            //string baseUrl = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
            string baseUrl = System.Configuration.ConfigurationManager.AppSettings["url"];
            // convert HTML code to a PDF memory buffer
            //string baseUrl = "";
            pdfBuffer = htmlToPdfConverter.ConvertHtmlToMemory(htmlCode, baseUrl);
            System.IO.File.WriteAllBytes(HttpContext.Current.Server.MapPath("~/Content/ImagesFoo.pdf"), pdfBuffer);
            return pdfBuffer;
        }

        public static byte[] ConvertToPdfWithoutBase(string htmlCode)
        {
            HtmlToPdf htmlToPdfConverter = new HtmlToPdf();
            htmlToPdfConverter.BrowserWidth = 1200;
            htmlToPdfConverter.HtmlLoadedTimeout = 200;
            htmlToPdfConverter.Document.PageSize = PdfPageSize.A4;
            htmlToPdfConverter.Document.PageOrientation = PdfPageOrientation.Portrait;
            htmlToPdfConverter.Document.Margins = new PdfMargins(0);
            htmlToPdfConverter.WaitBeforeConvert = 2;
            byte[] pdfBuffer = null;
            pdfBuffer = htmlToPdfConverter.ConvertHtmlToMemory(htmlCode, "");
            return pdfBuffer;
        }

        public static IEnumerable<SelectListItem> DaysList { get; set; } = new SelectList(GetDays(), "Key", "Value");
        public static IEnumerable<SelectListItem> MonthList { get; set; } = new SelectList(GetMonths(), "Key", "Value");
        public static IEnumerable<SelectListItem> YearList { get; set; } = new SelectList(GetYears(), "Key", "Value");
        public static List<KeyValueClass> GetDays()
        {
            return new List<KeyValueClass>
            {
                new KeyValueClass() { Key="",Value="Day"},
                new KeyValueClass() { Key="1",Value="1"},
                new KeyValueClass() { Key="2",Value="2"},
                new KeyValueClass() { Key="3",Value="3"},
                new KeyValueClass() { Key="4",Value="4"},
                new KeyValueClass() { Key="5",Value="5"},
                new KeyValueClass() { Key="6",Value="6"},
                new KeyValueClass() { Key="7",Value="7"},
                new KeyValueClass() { Key="8",Value="8"},
                new KeyValueClass() { Key="9",Value="9"},
                new KeyValueClass() { Key="10",Value="10"},
                new KeyValueClass() { Key="11",Value="11"},
                new KeyValueClass() { Key="12",Value="12"},
                new KeyValueClass() { Key="13",Value="13"},
                new KeyValueClass() { Key="14",Value="14"},
                new KeyValueClass() { Key="15",Value="15"},
                new KeyValueClass() { Key="16",Value="16"},
                new KeyValueClass() { Key="17",Value="17"},
                new KeyValueClass() { Key="18",Value="18"},
                new KeyValueClass() { Key="19",Value="19"},
                new KeyValueClass() { Key="20",Value="20"},
                new KeyValueClass() { Key="21",Value="21"},
                new KeyValueClass() { Key="22",Value="22"},
                new KeyValueClass() { Key="23",Value="23"},
                new KeyValueClass() { Key="24",Value="24"},
                new KeyValueClass() { Key="25",Value="25"},
                new KeyValueClass() { Key="26",Value="26"},
                new KeyValueClass() { Key="27",Value="27"},
                new KeyValueClass() { Key="28",Value="28"},
                new KeyValueClass() { Key="29",Value="29"},
                new KeyValueClass() { Key="30",Value="30"},
                new KeyValueClass() { Key="31",Value="31"}
            };
        }
        public static List<KeyValueClass> GetMonths()
        {
            return new List<KeyValueClass>
            {
                new KeyValueClass() { Key="",Value="Month"},
                new KeyValueClass() { Key="1",Value="1"},
                new KeyValueClass() { Key="2",Value="2"},
                new KeyValueClass() { Key="3",Value="3"},
                new KeyValueClass() { Key="4",Value="4"},
                new KeyValueClass() { Key="5",Value="5"},
                new KeyValueClass() { Key="6",Value="6"},
                new KeyValueClass() { Key="7",Value="7"},
                new KeyValueClass() { Key="8",Value="8"},
                new KeyValueClass() { Key="9",Value="9"},
                new KeyValueClass() { Key="10",Value="10"},
                new KeyValueClass() { Key="11",Value="11"},
                new KeyValueClass() { Key="12",Value="12"}
            };
        }

        public static List<KeyValueClass> GetYears()
        {
            return new List<KeyValueClass>
            {
                new KeyValueClass() { Key="",Value="Year"},
                new KeyValueClass() { Key="1971",Value="1971"},
                new KeyValueClass() { Key="1972",Value="1972"},
                new KeyValueClass() { Key="1973",Value="1973"},
                new KeyValueClass() { Key="1974",Value="1974"},
                new KeyValueClass() { Key="1975",Value="1975"},
                new KeyValueClass() { Key="1976",Value="1976"},
                new KeyValueClass() { Key="1977",Value="1977"},
                new KeyValueClass() { Key="1978",Value="1978"},
                new KeyValueClass() { Key="1979",Value="1979"},
                new KeyValueClass() { Key="1980",Value="1980"},
                new KeyValueClass() { Key="1981",Value="1981"},
                new KeyValueClass() { Key="1982",Value="1982"},
                new KeyValueClass() { Key="1983",Value="1983"},
                new KeyValueClass() { Key="1984",Value="1984"},
                new KeyValueClass() { Key="1985",Value="1985"},
                new KeyValueClass() { Key="1986",Value="1986"},
                new KeyValueClass() { Key="1987",Value="1987"},
                new KeyValueClass() { Key="1988",Value="1988"},
                new KeyValueClass() { Key="1989",Value="1989"},
                new KeyValueClass() { Key="1990",Value="1990"},
                new KeyValueClass() { Key="1991",Value="1991"},
                new KeyValueClass() { Key="1992",Value="1992"},
                new KeyValueClass() { Key="1993",Value="1993"},
                new KeyValueClass() { Key="1994",Value="1994"},
                new KeyValueClass() { Key="1995",Value="1995"},
                new KeyValueClass() { Key="1996",Value="1996"},
                new KeyValueClass() { Key="1997",Value="1997"},
                new KeyValueClass() { Key="1998",Value="1998"},
                new KeyValueClass() { Key="1999",Value="1999"},
                new KeyValueClass() { Key="2000",Value="2000"},
                new KeyValueClass() { Key="2001",Value="2001"},
                new KeyValueClass() { Key="2002",Value="2002"},
                new KeyValueClass() { Key="2003",Value="2003"},
                new KeyValueClass() { Key="2004",Value="2004"},
                new KeyValueClass() { Key="2005",Value="2005"},
                new KeyValueClass() { Key="2006",Value="2006"},
                new KeyValueClass() { Key="2007",Value="2007"},
                new KeyValueClass() { Key="2008",Value="2008"},
                new KeyValueClass() { Key="2009",Value="2009"},
                new KeyValueClass() { Key="2010",Value="2010"},
                new KeyValueClass() { Key="2011",Value="2011"},
                new KeyValueClass() { Key="2012",Value="2012"},
                new KeyValueClass() { Key="2013",Value="2013"},
                new KeyValueClass() { Key="2014",Value="2014"},
                new KeyValueClass() { Key="2015",Value="2015"},
                new KeyValueClass() { Key="2016",Value="2016"},
                new KeyValueClass() { Key="2017",Value="2017"},
                new KeyValueClass() { Key="2018",Value="2018"},
                new KeyValueClass() { Key="2019",Value="2019"},
                new KeyValueClass() { Key="2020",Value="2020"},
                new KeyValueClass() { Key="2021",Value="2021"}
            };
        }

        public static string ImageToBase64(string path)
        {
            try
            {
                using (System.Drawing.Image image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(path)))
                {
                    using (MemoryStream m = new MemoryStream())
                    {
                        image.Save(m, image.RawFormat);
                        byte[] imageBytes = m.ToArray();
                        return Convert.ToBase64String(imageBytes);
                    }
                }
            }
            catch (Exception ex)
            {
                return "";
            }
        }
    }

    public class JQDTParams
    {
        public int Draw { get; set; }
        public int Start { get; set; }
        public int Length { get; set; }
        public JQDTColumnSearch Search { get; set; }
        public List<JQDTColumnOrder> Order { get; set; }
        public List<JQDTColumn> Columns { get; set; }
    }

    public enum JQDTColumnOrderDirection
    {
        Asc,
        Desc
    }

    public class JQDTColumnSearch
    {
        public string Value { get; set; }
        public string Regex { get; set; }
    }

    public class JQDTColumnOrder
    {
        public int Column { get; set; }
        public JQDTColumnOrderDirection Dir { get; set; }
    }

    public class JQDTColumn
    {
        public string Data { get; set; }
        public string Name { get; set; }
        public bool Searchable { get; set; }
        public bool Orderable { get; set; }
        public JQDTColumnSearch search { get; set; }
    }

}