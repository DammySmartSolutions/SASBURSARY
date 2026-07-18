using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class LPOItemList
    {

        public string Items { get; set; }

        public string Description { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }

        public int LPOItemID { get; set; }
        public int CompanyID { get; set; }
        public string LPONum { get; set; }
    }
}

