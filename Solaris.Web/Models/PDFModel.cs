using Newtonsoft.Json.Linq;
using Solaris.BLL;
using Solaris.BLL.Admin;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Solaris.Web.Models
{
    public static class PDFModel
    {
        public static async Task<byte[]> GeneratePDf(int type, Guid LocalAuthorityCareID, Guid? ID=null, DateTime? LogDate=null, int? NewID=null,Guid? UserID=null)
        {
            byte[] fileContent = new byte[] { };
            ID = ID == Guid.Empty ? null : ID;
            using (var client = new HttpClient())
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                client.DefaultRequestHeaders.TryAddWithoutValidation(
                   "Authorization", "Token: " + System.Configuration.ConfigurationManager.AppSettings["Key"]
               );
                string baseURL = System.Configuration.ConfigurationManager.AppSettings["Url"];
                int moduleID = 0;
                if (type == Convert.ToInt32(enumReportType.ProfilePage))
                {
                    baseURL += "Home/PrintPDF?localAuthorityCareID=" + LocalAuthorityCareID;
                    moduleID = Convert.ToInt32(ModuleDetails.Profile);
                }
                else if (type == Convert.ToInt32(enumReportType.DailyLog))
                {
                    baseURL += "TeamDashboard/DailyLog/PrintPDF?LocalAuthorityCareID=" + LocalAuthorityCareID + "&LogDate=" + LogDate;
                    moduleID = Convert.ToInt32(ModuleDetails.DailyLog);
                }
                else if (type == Convert.ToInt32(enumReportType.WeeklyReport) && (ID == null || ID == Guid.Empty))
                {
                    baseURL += "TeamDashboard/WeeklyReport/PrintAdd?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID;
                    moduleID = Convert.ToInt32(ModuleDetails.WeeklyReport);
                }
                else if (type == Convert.ToInt32(enumReportType.WeeklyReport))
                {
                    baseURL += "TeamDashboard/WeeklyReport/PrintPDF?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID;
                    moduleID = Convert.ToInt32(ModuleDetails.WeeklyReport);
                }
                else if (type == Convert.ToInt32(enumReportType.MonthlyReport) && (ID == null || ID == Guid.Empty))
                {
                    baseURL += "TeamDashboard/MonthlyReportNew/PrintAdd?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID;
                    moduleID = Convert.ToInt32(ModuleDetails.MonthlyReport);
                }
                else if (type == Convert.ToInt32(enumReportType.MonthlyReport))
                {
                    baseURL += "TeamDashboard/MonthlyReportNew/PrintPDF?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID;
                    moduleID = Convert.ToInt32(ModuleDetails.MonthlyReport);
                }
                else if (type == Convert.ToInt32(enumReportType.MissingAbsentLog))
                {
                    baseURL += "TeamDashboard/MissingAbsentLog/PrintPDF?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.MissingAbsentLog);
                }
                else if (type == Convert.ToInt32(enumReportType.Appointments))
                {
                    baseURL += "TeamDashboard/Appointments/PrintPDF?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.Appointments);
                }
                else if (type == Convert.ToInt32(enumReportType.CareSupportPlan))
                {
                    baseURL += "TeamDashboard/CareSupportPlan/PrintPDF?ID=" + NewID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.CareSupportPlan);
                }
                else if (type == Convert.ToInt32(enumReportType.LacReport))
                {
                    baseURL += "TeamDashboard/LacReport/PrintPDF?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.LacReport);
                }
                else if (type == Convert.ToInt32(enumReportType.LacNotes))
                {
                    baseURL += "TeamDashboard/LacNotes/PrintPDF?LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.LacNotes);
                }
                else if (type == Convert.ToInt32(enumReportType.RiskAssessment))
                {
                    baseURL += "TeamDashboard/RiskAssessment/PrintPDF?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.RiskAssessment);
                }
                else if (type == Convert.ToInt32(enumReportType.InsidentReport))
                {
                    baseURL += "TeamDashboard/IncidentReport/PrintPDF?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.IncidentReport);
                }
                else if (type == Convert.ToInt32(enumReportType.MissingChildResources))
                {
                    baseURL += "TeamDashboard/MissingChildResources/PrintPDF?LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.MissingChildResources);
                }
                else if (type == Convert.ToInt32(enumReportType.SafetyPlan))
                {
                    baseURL += "TeamDashboard/SafetyPlan/PrintPDF?ID=" + NewID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.SafetyPlan);
                }
                else if (type == Convert.ToInt32(enumReportType.IndependentLivingSkillAssessment))
                {
                    baseURL += "TeamDashboard/Assessment/PrintPDF?LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view&Mode=0";
                    moduleID = Convert.ToInt32(ModuleDetails.IndependentLivingSkillInventiry);
                }
                else if (type == Convert.ToInt32(enumReportType.MiscelliniousReports))
                {
                    baseURL += "TeamDashboard/MiscellanousDetails/PrintPDF?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.MiscelliniousReport);
                }
                else if (type == Convert.ToInt32(enumReportType.PEPReport))
                {
                    baseURL += "TeamDashboard/PEPReportDetails/PrintPDF?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.PEPReport);
                }
                else if (type == Convert.ToInt32(enumReportType.AccidentReport))
                {
                    baseURL += "TeamDashboard/AccidentReport/PrintPDF?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.AccidentReports);
                }
                else if (type == Convert.ToInt32(enumReportType.UpdatedSupportPlan))
                {
                    baseURL += "TeamDashboard/UpdatedSupportPlan/PrintPDF?ID=" + NewID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.UpdatedSupportPlan);
                }
                else if (type == Convert.ToInt32(enumReportType.KeyworkReport))
                {
                    baseURL += "TeamDashboard/KeyworkActivityPlanner/PrintPDF?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.KeyworkActivityPlanner);
                }
                else if (type == Convert.ToInt32(enumReportType.KeyworkReport))
                {
                    baseURL += "TeamDashboard/KeyworkActivityPlanner/PrintPDF?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.KeyworkActivityPlanner);
                }
                else if (type == Convert.ToInt32(enumReportType.KeyworkReportReview))
                {
                    baseURL += "TeamDashboard/KeyworkActivityPlannerReview/PrintPDF?ID=" + ID + "&LocalAuthorityCareID=" + LocalAuthorityCareID + "&viewType=view";
                    moduleID = Convert.ToInt32(ModuleDetails.KeyworkActivityPlanner);
                }
                //baseURL = "https://pop.solariscareware.com/TeamDashboard/WeeklyReport/PrintPDF?ID=8b3d1d98-d339-4038-843c-331c2b972229&LocalAuthorityCareID=0ba8497c-cc8a-4a9f-a597-99c3f9c6eb9a";
                var json = new JObject();
                json.Add("url", baseURL);

                json.Add("viewportWidth", 1800);
                //json.Add("htmlCode", File.ReadAllText(@"c:\doc.html", Encoding.UTF8));               
                var content = new StringContent(json.ToString(), Encoding.UTF8, "application/json");

                using (var res = await client.PostAsync(System.Configuration.ConfigurationManager.AppSettings["PDFUrl"], content))
                {
                    var statusCode = (int)res.StatusCode;

                    if (statusCode == 200)
                    {
                        var httpStream = await res.Content.ReadAsStreamAsync();
                        using (MemoryStream ms = new MemoryStream())
                        {
                            httpStream.CopyTo(ms);
                            fileContent = ms.ToArray();
                        }
                        //var outputFilePath = Server.MapPath("~/Content/Images/ss.pdf");
                        //using (var fileStream = System.IO.File.Create(outputFilePath))
                        //using (var reader = new StreamReader(httpStream))
                        //{
                        //    httpStream.CopyTo(fileStream);
                        //    fileStream.Flush();
                        //}
                    }

                }
                UserID = UserID.HasValue ? UserID : new Guid();
                new ActivityLogBLL().Add(moduleID, Convert.ToInt32(Activities.Download), UserID.Value , (ID.HasValue?Convert.ToString(ID): Convert.ToString(NewID)), "",LocalAuthorityCareID:LocalAuthorityCareID);
            }

            return fileContent;
        }
    }
}