using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Solaris.DAL;
using Solaris.BLL.TeamDashboard;
using Solaris.Modal;
using Solaris.Modal.Models;
using Solaris.Web.Extension;
using Solaris.Common;
using Autofac;

namespace Solaris.Web.Areas.TeamDashboard.Controllers
{
    public class BahaviourStatisitcsController : Controller
    {
        // GET: TeamDashboard/BahaviourStatisitcs
        [SessionAuthorize]
        public ActionResult Add(int? ID,Guid? LocalAuthorityCareID, string viewType)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                if (LocalAuthorityCareID.HasValue)
                {
                    var model = new BehaviourStatisticsViewModel();
                    model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                    if (ID.HasValue && ID.Value > 0)
                    {
                        model.behaviourStatisticsDetails = behaviourStatisticsBLL.Get(ID, null, null).FirstOrDefault();
                    }
                    model.viewType = viewType;
                    return View(model);
                }
                return RedirectToAction("index", "home", new { area = "" });
            }
        }

        [HttpPost]
        //[SessionAuthorize]
        public ActionResult Add(BehaviourStatisticsViewModel model)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                model.behaviourStatisticsDetails.LocalAuthorityCareID = model.LocalAuthorityCareID;
                var result = behaviourStatisticsBLL.AddUpdate(model.behaviourStatisticsDetails);
                if (result == -1)
                {
                    TempData["SuccessMsg"] = Solaris.Web.Common.SavedSucessfully;
                    return RedirectToAction("List", "BahaviourStatisitcs", new { LocalAuthorityCareID = model.LocalAuthorityCareID });
                }
                return View(model);
            }
        }

        [SessionAuthorize]
        public ActionResult List(Guid? LocalAuthorityCareID)
        {
            using (var scope = ServiceCompositionRoot.BeginLifetimeScope())
            {
                var behaviourStatisticsBLL = scope.Resolve<IBehaviourStatisticsBLL>();
                if (LocalAuthorityCareID.HasValue)
                {
                    var model = new BehaviourStatisticsViewModel();
                    model.LocalAuthorityCareID = LocalAuthorityCareID.Value;
                    model.lstBehaviourStatisticsDetails = behaviourStatisticsBLL.Get(null, LocalAuthorityCareID, null);
                    return View(model);
                }
                return RedirectToAction("index", "home", new { area = "" });
            }
        }
    }
}