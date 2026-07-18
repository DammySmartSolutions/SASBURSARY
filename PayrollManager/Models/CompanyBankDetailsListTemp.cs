using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class CompanyBankDetailsListTemp
    {
        public int CompanyID { get; set; }

        public float BankCode { get; set; }

        public string BankName { get; set; }
        public string AccountName { get; set; }

        public float AccountNo { get; set; }
        public float SortCode { get; set; }
        public string AccountType { get; set; }
        public string FullAccountDetail { get; set; }
    }
}



   
