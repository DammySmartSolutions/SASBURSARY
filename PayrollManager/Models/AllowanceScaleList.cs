using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class AllowanceScaleList
    {
        public int AllowanceScaleID { get; set; }
        public int CompanyID { get; set; }
        public string SalaryGroup { get; set; }
        public int GradeLevel { get; set; }
        public int Step { get; set; }
        public string StaffType { get; set; }
        public string BasicPay { get; set; }

        public string AnnualBasicPay { get; set; }

        public string Allowance { get; set; }

        public int  Percentage { get; set; }
        public string Amount { get; set; }
    }
}

 
 
 