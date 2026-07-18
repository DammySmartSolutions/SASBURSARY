using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class StaffTypeClasses
    {
        public int StaffTypeClassID { get; set;}

        public int StaffTypeID { get; set; }
        public int CompanyID { get; set; }

        public string  StaffTypeClass { get; set; }

        public string  StaffType { get; set; }
    }
}