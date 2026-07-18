using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class StaffTypelist
    {
        public int StaffTypeID { get; set; }

        public int CompanyID { get; set; }
        public string StaffTypeName { get; set; }
    }
}