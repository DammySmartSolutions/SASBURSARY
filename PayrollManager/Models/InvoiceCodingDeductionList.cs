using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class InvoiceCodingDeductionList
    {

        public int ID { get; set; }

        public string LPONum { get; set; }

        public string DeductionType { get; set; }
        public float Deduction { get; set; }

        public decimal Amount { get; set; }

        public int CompanyID { get; set; }
          

    }
}