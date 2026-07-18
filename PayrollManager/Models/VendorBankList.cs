using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class VendorBankList
    {
        public long VendorCode { get; set; }
        public int BankID { get; set; }

        public int CompanyID { get; set; }

        public string BankName { get; set; }
        public string AccountName { get; set; }
        public long AccountNo { get; set; }

        public long SortCode { get; set; }

    }
}


