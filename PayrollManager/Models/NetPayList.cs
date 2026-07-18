using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class NetPayList
    {
        public int NetPayID { get; set; }

        public int StaffCode { get; set; }
        public string StaffID { get; set; }
        public int CompanyID { get; set; }
        public string GrossPay { get; set; }
        public string NetPay { get; set; }
        public string Pension { get; set; }
        public string Tax { get; set; }

        public string Deductions { get; set; }



    }
}



  