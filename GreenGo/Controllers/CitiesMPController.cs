using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.ComponentModel.DataAnnotations;


namespace GreenGo.Controllers
{
    public class CitiesMPController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult City(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return RedirectToAction("Index");

            var viewResult = ViewEngines.Engines.FindView(ControllerContext, id, null);
            if (viewResult.View != null)
                return View(id);

            ViewBag.CityId = id;
            return View("City");
        }
    }
}