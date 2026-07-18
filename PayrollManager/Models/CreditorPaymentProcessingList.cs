using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class CreditorPaymentProcessingList
    {
        public int CreditorPaymentID { get; set; }
        public string ReferenceNo { get; set; }

        public decimal AmountPayable { get; set; }

        public decimal Balance { get; set; }

        public DateTime PaymentDate { get; set; }

        public string  Description { get; set; }

        public string ManualPVno { get; set; }

        public string PaymentMode { get; set; }

        public string AccountingPoint { get; set; }

        public decimal Amount { get; set; }

        public string BankName { get; set; }

        public long AccountNumber { get; set; }

        public long SortCode { get; set; }

        public string  MandateNo { get; set; }

        public string PayeeName { get; set; }

        public string PayeeBankName { get; set; }

        public long PayeeAccountNo { get; set; }

        public long PayeeSortCode { get; set; }

        public int CompanyID { get; set; }
    }
}




 


 
 
 
 
   
 
    
 