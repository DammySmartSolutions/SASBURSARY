using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class SalaryDeductionList
    {
        public int SalaryDeductionID { get; set; }

        public int StaffCode { get; set; }
        public string StaffID { get; set; }
        public int CompanyID { get; set; }
        public string DeductionName { get; set; }
        public string DeductionAmount { get; set; }
        public string StaffType { get; set; }
        public string StaffStatus { get; set; }

        public string SalaryGroup { get; set; }
        public int GradeLevel { get; set; }

        public int Step { get; set; }
        public string BasicPay { get; set; }



    }
}