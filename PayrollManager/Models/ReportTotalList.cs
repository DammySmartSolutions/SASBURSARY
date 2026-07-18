using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class ReportTotalList
    {
        public int totalPayID { get; set; }
        public string Month { get; set; }
        public string totalGrossPay { get; set; }
        public string totalNetPay { get; set; }
        public string totalPension { get; set; }
        public string totalTax { get; set; }

    }
}