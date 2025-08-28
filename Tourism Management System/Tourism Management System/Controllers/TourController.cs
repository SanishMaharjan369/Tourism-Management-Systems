using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using Tourism_Management_System.Models;



namespace Tourism_Management_System.Controllers
{
    public class TourController : Controller
    {
        public ActionResult Index()
        {
            // Fetch and display tour packages
            return View();
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(TourPackage tourPackage)
        {
            // Save tour package to the database
            return RedirectToAction("Index");
        }
    }
}