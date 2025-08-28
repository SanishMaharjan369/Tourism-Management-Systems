using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Tourism_Management_System.Models;


namespace Tourism_Management_System.Controllers
{
    public class UserController : Controller
    {
        // GET: User
           
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(User user)
        {
            // Save user to the database
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Login()
        {
            return (ActionResult)View();
        }

        [HttpPost]
        public ActionResult Login(User user)
        {
            // Authenticate user
            return (    ActionResult)RedirectToAction("Index", "Home");
        }
    }

}