using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class EmployeeBank
    {
        public int BankID { get; set; }

        public string StaffID { get; set; }
        public string BankName { get; set; }
        public string AccountName { get; set; }
        public long AccountNo { get; set; }
        public long SortCode { get; set; }
        public int BursaryID { get; set; }
        public int CompanyID { get; set; }

    }
}