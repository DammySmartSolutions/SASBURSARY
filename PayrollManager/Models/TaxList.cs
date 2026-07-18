using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class TaxList
    {
        public int TaxID { get; set; }

     
        public string StaffID { get; set; }
        public int CompanyID { get; set; }
        public string GrossPay { get; set; }
        public string AnnualGrossIncome { get; set; }
        
        public string MonthlyTax { get; set; }
        public string YearlyTax { get; set; }

    }
}



