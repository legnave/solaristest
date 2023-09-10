using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.DAL;
namespace Solaris.Web.Controllers
{
    public class FileController : Controller
    {
        // GET: File
        public string UploadFile(int type)
        {
            try
            {
                string newFileName = "";
                foreach (string fileName in Request.Files)
                {
                   
                    HttpPostedFileBase file = Request.Files[fileName];
                    newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                    if (type == 1)
                    {
                        file.SaveAs(Server.MapPath("~/Content/Images/localAuthorityLogo/" + newFileName));
                    }
                    else
                    {
                        file.SaveAs(Server.MapPath("~/Content/Images/LocalAuthorityPhoto/" + newFileName));
                    }

                }
                return newFileName;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public JsonResult UploadPhotos(int type)
        {
            try
            {
                if (type == 1)
                {
                    var result = new List<Solaris.DAL.MissingChildResourcesImageDetailsGet_Result>();
                    foreach (string fileName in Request.Files)
                    {
                        HttpPostedFileBase file = Request.Files[fileName];
                        string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                        file.SaveAs(Server.MapPath("~/Content/Images/MissingChildResources/" + newFileName));
                        result.Add(new DAL.MissingChildResourcesImageDetailsGet_Result { OriginalFileName = file.FileName, FileName = newFileName });
                    }
                    return Json(new { data = result }, JsonRequestBehavior.AllowGet);
                }
               
                else if (type == 2)
                {
                    var result = new Solaris.Modal.Models.UploadedFiles();
                    foreach (string fileName in Request.Files)
                    {
                        HttpPostedFileBase file = Request.Files[fileName];
                        string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                        file.SaveAs(Server.MapPath("~/Content/Images/MiscelliniousResources/" + newFileName));
                        result.FileName = newFileName;
                        result.OriginalFileName = file.FileName;
                    }
                    return Json(new { data = result }, JsonRequestBehavior.AllowGet);
                }
                else if (type == 3)
                {
                    var result = new Solaris.Modal.Models.UploadedFiles();
                    foreach (string fileName in Request.Files)
                    {
                        HttpPostedFileBase file = Request.Files[fileName];
                        string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                        file.SaveAs(Server.MapPath("~/Content/Images/PEPReports/" + newFileName));
                        result.FileName = newFileName;
                        result.OriginalFileName = file.FileName;
                    }
                    return Json(new { data = result }, JsonRequestBehavior.AllowGet);
                }
                else if (type == 4)
                {
                    var result = new Solaris.Modal.Models.UploadedFiles();
                    foreach (string fileName in Request.Files)
                    {
                        HttpPostedFileBase file = Request.Files[fileName];
                        string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                        file.SaveAs(Server.MapPath("~/Content/Images/LocalAuthoritiesLogo/" + newFileName));
                        result.FileName = newFileName;
                        result.OriginalFileName = file.FileName;
                    }
                    return Json(new { data = result }, JsonRequestBehavior.AllowGet);
                }
                else if (type == 5)
                {
                    var result = new Solaris.Modal.Models.UploadedFiles();
                    foreach (string files in Request.Files)
                    {
                        HttpPostedFileBase file = Request.Files[files];
                        string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                        file.SaveAs(Server.MapPath("~/Content/Images/ClientLogo/" + newFileName));
                        result.FileName = newFileName;
                        result.OriginalFileName = file.FileName;
                    }
                    return Json(new { data = result }, JsonRequestBehavior.AllowGet);
                }
                if (type == 6)
                {
                    var result = new List<Solaris.DAL.MiscellanousDetailsImagesGet_Result>();
                    foreach (string fileName in Request.Files)
                    {
                        HttpPostedFileBase file = Request.Files[fileName];
                        string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                        file.SaveAs(Server.MapPath("~/Content/Images/MiscelliniousResources/" + newFileName));
                        result.Add(new DAL.MiscellanousDetailsImagesGet_Result { OriginalFileName = file.FileName, FileName = newFileName });
                    }
                    return Json(new { data = result }, JsonRequestBehavior.AllowGet);
                }
                if (type == 7)
                {
                    var result = new List<Solaris.DAL.MiscellanousDetailsImagesGet_Result>();
                    foreach (string fileName in Request.Files)
                    {
                        HttpPostedFileBase file = Request.Files[fileName];
                        string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                        file.SaveAs(Server.MapPath("~/Content/Images/DailyLog/" + newFileName));
                        result.Add(new DAL.MiscellanousDetailsImagesGet_Result { OriginalFileName = file.FileName, FileName = newFileName });
                    }
                    return Json(new { data = result }, JsonRequestBehavior.AllowGet);
                }
                if (type == 8)
                {
                    var result = new List<Solaris.DAL.MiscellanousDetailsImagesGet_Result>();
                    foreach (string fileName in Request.Files)
                    {
                        HttpPostedFileBase file = Request.Files[fileName];
                        string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                        file.SaveAs(Server.MapPath("~/Content/Images/IncidentReport/" + newFileName));
                        result.Add(new DAL.MiscellanousDetailsImagesGet_Result { OriginalFileName = file.FileName, FileName = newFileName });
                    }
                    return Json(new { data = result }, JsonRequestBehavior.AllowGet);
                }
                if (type == 9)
                {
                    var result = new List<Solaris.DAL.MiscellanousDetailsImagesGet_Result>();
                    foreach (string fileName in Request.Files)
                    {
                        HttpPostedFileBase file = Request.Files[fileName];
                        string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                        file.SaveAs(Server.MapPath("~/Content/Images/AccidentReport/" + newFileName));
                        result.Add(new DAL.MiscellanousDetailsImagesGet_Result { OriginalFileName = file.FileName, FileName = newFileName });
                    }
                    return Json(new { data = result }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { data = string.Empty }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string UploadGalleryImage()
        {
            foreach (string fileName in Request.Files)
            {
                HttpPostedFileBase file = Request.Files[fileName];
                string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                file.SaveAs(Server.MapPath("~/Content/Images/Gallery/" + newFileName));
                return newFileName;
            }
            return string.Empty;
        }

        public string UploadExternalDocument()
        {
            foreach (string fileName in Request.Files)
            {
                HttpPostedFileBase file = Request.Files[fileName];
                string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                file.SaveAs(Server.MapPath("~/Content/Images/ExternalDocuments/" + newFileName));
                return newFileName;
            }
            return string.Empty;
        }

        public bool UploadUnitDetailsImage()
        {
            var lstImageDetails = new List<UnitDetailsImagesGet_Result>();
            if (TempData["ImageDetails"] != null)
            {
                lstImageDetails = (List<UnitDetailsImagesGet_Result>)TempData["ImageDetails"];
            }
            foreach (string fileName in Request.Files)
            {
                HttpPostedFileBase file = Request.Files[fileName];
                string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                file.SaveAs(Server.MapPath("~/Content/Images/UnitDetails/" + newFileName));
                lstImageDetails.Add(new UnitDetailsImagesGet_Result() { FileName = newFileName, OriginalFileName = file.FileName });
            }
            TempData["ImageDetails"] = lstImageDetails;
            return true;
        }

        public bool UploadPEPReportImage()
        {
            var lstImageDetails = new List<PEPReportImagesGET_Result>();
            if (TempData["ImageDetails"] != null)
            {
                lstImageDetails = (List<PEPReportImagesGET_Result>)TempData["ImageDetails"];
            }
            foreach (string fileName in Request.Files)
            {
                HttpPostedFileBase file = Request.Files[fileName];
                string newFileName = DateTime.Now.ToString("MMddyyyyHHmmssfff") + System.IO.Path.GetExtension(file.FileName);
                file.SaveAs(Server.MapPath("~/Content/Images/PEPReports/" + newFileName));
                lstImageDetails.Add(new PEPReportImagesGET_Result() { FileName = newFileName, OriginalFileName = file.FileName });
            }
            TempData["ImageDetails"] = lstImageDetails;
            return true;
        }

    }
}