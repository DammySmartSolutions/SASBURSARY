using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class TotalPayList
    {
        public string totalGrossPay { get; set; }

        public string totalNetPay { get; set; }

        public string totalPension { get; set; }

        public string totalTax { get; set; }

        public string Month { get; set; }

        public string Year { get; set; }

        public int totalPayID { get; set; }

        public int CompanyID { get; set; }

        public int PayrollID { get; set; }
    }
}

 
  