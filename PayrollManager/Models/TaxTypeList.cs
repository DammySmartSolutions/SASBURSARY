using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class TaxTypeList
    {
        public int TaxTypesID { get; set; }
        public int CompanyID { get; set; }

        public string TaxTypes { get; set; }

        public double TaxPercent { get; set; }

    }
}

