using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class CompositePaymentList
    {
        public string  SupplierName { get; set; }
        public decimal OriginalAmount { get; set; }
        public int CompositePaymentID { get; set; }
        public int CompanyID { get; set; }

    }
}

