using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class LPODetailsList
    {
        public int LPOID { get; set; }
        public string LPONum { get; set; }
        public string VendorName { get; set; }
        public DateTime Date { get; set; }
        public DateTime DeliveryDate { get; set; }

        public string Comment { get; set; }

        public string ApprovedBy { get; set; }

        public string TermsofPayment { get; set; }
        public string ModeofPayment { get; set; }
        public decimal TotalAmount { get; set; }

        public decimal Discount { get; set; }

        public decimal Tax { get; set; }

        public decimal NewAmount { get; set; }

        public string TaxType { get; set; }
        public int CompanyID { get; set; }
    }
}


