using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.ComponentModel.DataAnnotations;

namespace GreenGo.Controllers
{
    public class CategoriesController : Controller
    {
        public ActionResult Index(int page = 1)
        {
            ViewBag.Page = page;
            return View();
        }

        public ActionResult Page(int id)
        {
            ViewBag.Page = id;
            return View("Index");
        }
    }
}
