using System.Collections.Generic;
using System.Web.Mvc;
using Tourism_Management_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Tourism_Management_System.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var groupDetails = new List<GroupMember>
           {
               new GroupMember { StudentID = "20027564", FullName = "Sanish Maharjan" },
                new GroupMember { StudentID = "20032955", FullName = "Sabin Dulal" },
                 new GroupMember { StudentID = "20033087", FullName = "Nikesh Siwakoti" },
               new GroupMember { StudentID = "20026958", FullName = "Yash Maharjan" }
           };
            return View(groupDetails);
        }
    }
   
}