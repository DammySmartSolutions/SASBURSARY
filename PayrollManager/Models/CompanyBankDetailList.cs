using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class CompanyBankDetailList
    {
        public int BankID { get; set; }
        public int CompanyID { get; set; }
        public decimal BankCode { get; set; }
        public string BankName { get; set; }
        public string AccountName { get; set; }

        public decimal AccountNo { get; set; }

        public decimal SortCode { get; set; }

        public string AccountType { get; set; }

        public string FullAccountDetail { get; set; }
    }
}

 