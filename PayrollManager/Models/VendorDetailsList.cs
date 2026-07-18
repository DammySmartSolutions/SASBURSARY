using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class VendorDetailsList
    {
        public int VendorID { get; set; }

        public long VendorCode { get; set; }
        public string CompanyName { get; set; }

        public string Address { get; set; }
        public long Phone { get; set; }

        public string EmailAddress { get; set; }

        public int CompanyID { get; set; }
    }
}



 