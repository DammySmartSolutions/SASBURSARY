using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class CreatePayrollList
    {
        public int PayrollAutoID { get; set; }

        public int PayrollID { get; set; }

        public string StaffID { get; set; }
        public int StaffCode { get; set; }
        public string Staff_Names { get; set; }
        public int CompanyID { get; set; }

        public string StaffType { get; set; }

        public string StaffStatus { get; set; }

        public string BasicPay { get; set; }
        public string AllowanceNames { get; set; }


        public string AllowancesAmount { get; set; }

        public string DeductionNames { get; set; }

        public string DeductionsAmount { get; set; }
        public string Pension { get; set; }
        public string Tax { get; set; }
        public string GrossPay { get; set; }

        public string Netpay { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
            

    }
}