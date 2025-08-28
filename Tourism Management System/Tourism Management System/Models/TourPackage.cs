using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Tourism_Management_System.Models
{
    public class TourPackage
    {
        public int PackageID { get; set; }
        public int AgencyID { get; set; }
        public string Title { get; set; }
        public string TourName { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; } // in days
        public decimal Price { get; set; }
        public DateTime AvailableDates { get; set; }
        public virtual TravelAgency TravelAgency { get; set; }
        public int TourID { get; internal set; }
    }
}