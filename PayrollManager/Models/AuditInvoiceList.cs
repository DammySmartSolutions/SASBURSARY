using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class AuditInvoiceList
    {
        public int AuditInvoiceCodingID { get; set; }
        public string AccountingPoint { get; set; }
        public string Description { get; set; }

        public DateTime Date { get; set; }
        public decimal Amount { get; set; }

        public string DebitedAccount { get; set; }

        public string SupplierName { get; set; }

        public string DescriptionReadonly { get; set; }
        public decimal InvoiceAmount { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime CodeDate { get; set; }
        public string InvoiceNumber { get; set; }
        public string LPOnum { get; set; }
        public decimal LPOAmt { get; set; }
        public string Dept { get; set; }
        public string Faculty { get; set; }
        public decimal NetPay { get; set; }

        public int CompanyID { get; set; }

        public string InvoiceCodeNumber { get; set; }
        public string LPOnum2 { get; set; }
        public string AccountCode { get; set; }

        public string ApprovedBy { get; set; }

        public string Status { get; set; }

        public string AuditedBy { get; set; }
    }
}