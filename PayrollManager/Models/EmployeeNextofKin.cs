using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class EmployeeNextofKin
    {
        public int NextofKinID { get; set; }
        public string  StaffID { get; set; }
        public string NextofKinName { get; set; }
        public string Address { get; set; }
        public long PhoneNumber { get; set; }
        public string Relationship { get; set; }

        public int BursaryID { get; set; }
        public int CompanyID { get; set; }

    }
}