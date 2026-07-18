using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class StaffDesignationList
    {
        public int StaffDesnID { get; set; }
        public int CompanyID { get; set; }
        public int StaffTypesID { get; set; }

        public string StaffDeg { get; set; }

        public string StaffTypes { get; set; }


        public string StaffTypesClass { get; set; }

    }
}

