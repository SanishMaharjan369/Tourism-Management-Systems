using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Tourism_Management_System.Models
{
    public class TravelAgency
    {

        public int AgencyID { get; set; }
        public int UserID { get; set; }
        public string AgencyName { get; set; }
        public string ServicesOffered { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public virtual User User { get; set; }
    }
}