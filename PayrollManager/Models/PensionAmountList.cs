using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class PensionAmountList
    {

        public int PensionID { get; set; }

        public int CompanyID { get; set; }

        public string StaffID { get; set; }

        public string SalaryGroup { get; set; }

        public string StaffType { get; set; }

        public int GradeLevel { get; set; }

        public int Step { get; set; }

        public decimal  EmpPercent { get; set; }

        public string  IndividualPenAmt { get; set; }

        public string TotalPenAmt { get; set; }

        public string AnnualPensionAmt { get; set; }

        public int StaffCode { get; set; }

    }
}


 


 