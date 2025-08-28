using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Tourism_Management_System.Models
{
    public class Feedback
    {
        public int FeedbackID { get; set; }
        public int BookingID { get; set; }
        public int Rating { get; set; } // e.g., 1 to 5
        public string Comments { get; set; }
        public virtual Booking Booking { get; set; }
    }
}