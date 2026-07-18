using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class EmployeeClassList
    {
        public int EmpClassID { get; set; }

        public int CompanyID { get; set; }
        public string  EmpClass { get; set; }
    }
}