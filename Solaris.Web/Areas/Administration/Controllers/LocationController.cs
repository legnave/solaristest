using Autofac;
using Solaris.BLL.Admin;
using Solaris.Common;
using Solaris.DAL;
using Solaris.Modal.Models;

using Solaris.Web.Extension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Solaris.Web.Areas.Administration.Controllers
{
    public class LocationController : Controller
    {
        // GET: Administration/Location
        [SessionAuthorize]
        public ActionResult List()
        {
            var model = new LocationDetailsDataModel();
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var locationDetailsDll = scope.Resolve<ILocationDetailsBLL>();
                model.lstLocationDetails = locationDetailsDll.Get(null);
            }
            return View(model);
        }

        [SessionAuthorize]
        public ActionResult Add(int? ID, string viewType)
        {
            var model = new LocationDetailsDataModel();
            if (ID.HasValue && ID > 0)
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var locationDetailsDll = scope.Resolve<ILocationDetailsBLL>();
                    model.locationDetails = locationDetailsDll.Get(ID).FirstOrDefault();
                }
                model.ViewType = viewType;

            }
            return View(model);
        }

        
        [HttpPost]
        [SessionAuthorize]
        public ActionResult Add(LocationDetailsDataModel model)
        {
            try
            {
                using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
                {
                    var locationDetailsDll = scope.Resolve<ILocationDetailsBLL>();
                    var result = locationDetailsDll.Add(model.locationDetails);
                    if (result > 0)
                    {
                        TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                        return RedirectToAction("List");
                    }
                }

            }
            catch (Exception ex)
            {

            }
            return RedirectToAction("Add", new { ID = model.locationDetails.ID });
        }
    }
}