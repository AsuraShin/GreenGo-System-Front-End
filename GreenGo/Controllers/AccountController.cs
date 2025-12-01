using System;

using System.Collections.Generic;

using System.Linq;

using System.Web;

using System.Web.Mvc;

using System.ComponentModel.DataAnnotations;





namespace GreenGo.Controllers

{

    public class AccountController : Controller

    {

        public ActionResult Register()

        {

            return View();

        }


        public ActionResult Login()

        {

            return View();

        }


        public ActionResult ForgotPassword()

        {

            return View();

        }


        public ActionResult Verification()

        {

            return View();

        }


        public ActionResult NewPassword()

        {

            return View();

        }


        public ActionResult Success()

        {

            return View();

        }

    }

}