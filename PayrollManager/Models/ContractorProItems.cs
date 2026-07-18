using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class ContractorProItems
    {
        public int ItemID { get; set; }
        public int CompanyID { get; set; }
        public string Description { get; set; }

        public string ItemRequest { get; set; }

        public int Quantity { get; set; }

        public decimal Rate { get; set; }
        public decimal Amount { get; set; }

        public string CPPNumber { get; set; }

    }
}


 