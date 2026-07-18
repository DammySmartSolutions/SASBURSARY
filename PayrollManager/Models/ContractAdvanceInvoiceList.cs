using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class ContractAdvanceInvoiceList
    {
        public int ContractorAdvanceInvoiceID { get; set; }
        public string SupplierName { get; set; }

        public string PurchaseInvoice { get; set; }

        public string Remarks { get; set; }

        public decimal InvoiceAmount { get; set; }

        public DateTime InvoiceDate { get; set; }

        public DateTime RegisteredDate { get; set; }

        public string AccountingPoint { get; set; }

        public string Faculty { get; set; }
        public string Department { get; set; }

        public string Unit { get; set; }

        public int CompanyID { get; set; }
    }
}




 

   



 