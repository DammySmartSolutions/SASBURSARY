using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class ContractorProDetailList
    {
        public int CPPID { get; set; }
        public string Requisition { get; set; }

        public string StaffApplying { get; set; }
        public string Faculty { get; set; }
        public string Dept { get; set; }

        public DateTime Date { get; set; }

        public string AccountDebited { get; set; }
        public bool SendforApproval { get; set; }

        public int CompanyID { get; set; }

        public string CPPNumber { get; set; }
        public decimal TotalAmount { get; set; }

        public string SupplierName { get; set; }

        public string Budget { get; set; }

    }
}

