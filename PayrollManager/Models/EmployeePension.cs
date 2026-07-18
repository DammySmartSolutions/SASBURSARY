using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class EmployeePension
    {
        public int PensionID { get; set; }
        public string StaffID { get; set; }

        public string PFA { get; set; }
        public long PinNumber { get; set; }

        public int BursaryID { get; set; }
        public int CompanyID { get; set; }
    }
}

 
 