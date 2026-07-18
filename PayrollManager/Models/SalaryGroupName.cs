using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class SalaryGroupName
    {
        public int SalaryGroupID { get; set;}

        public int CompanyID { get; set; }

        public int StaffTypeID { get; set; }

        public string StaffType { get; set; }
       public string SalaryGroup { get; set; }

    }
}

 