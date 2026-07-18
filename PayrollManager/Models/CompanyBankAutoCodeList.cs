using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class CompanyBankAutoCodeList
    {
        public int BankID { get; set; }

        public int CompanyID { get; set; }

        public decimal BankCode { get; set; }
    }
}

