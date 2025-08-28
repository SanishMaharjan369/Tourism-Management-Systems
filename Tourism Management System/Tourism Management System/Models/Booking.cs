using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Tourism_Management_System.Models
{
    public class Booking
    {
        public int BookingID { get; set; }
        public int PackageID { get; set; }
        public int TouristID { get; set; }
        public string Status { get; set; } // e.g., Confirmed, Pending
        public int NumberOfParticipants { get; set; }
        public virtual TourPackage TourPackage { get; set; }
        public virtual User Tourist { get; set; }

    }
}