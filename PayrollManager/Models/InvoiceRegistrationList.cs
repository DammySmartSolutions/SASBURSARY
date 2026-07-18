using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class InvoiceRegistrationList
    {
        public string SupplierName { get; set; }

        public string LPO { get; set; }
        public decimal OriginalAmount { get; set; }
        public decimal Balance { get; set; }
        public string PurchaseInvoiceNo { get; set; }
        public string Description { get; set; }
     
        public DateTime InvoiceDate { get; set; }
        public DateTime RegisteredDate { get; set; }
        public Boolean ChkboxPrepayment { get; set; }

        public Boolean ChkboxSendforCoding { get; set; }

        public string ContractName { get; set; }


        public decimal ContractSum { get; set; }

        public string ContractDeduction { get; set; }

        public decimal AmountAward { get; set; }
        public decimal ContractBalance { get; set; }

        public int InvoiceRegistrationID { get; set; }
        public int CompanyID { get; set; }
        public decimal InvoiceAmount { get; set; }
    }
}





