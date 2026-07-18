using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class BudgetCommitmentProcessing
    {
        public int BCPID { get; set; }

        public int CompanyID { get; set; }

        public string RefNo { get; set; }

        public string Description { get; set; }

        public string Beneficiary { get; set; }
        public decimal EstimateAmount { get; set; }
        public string Faculty { get; set; }

        public string Dept { get; set; }

        public DateTime Date { get; set; }

        public bool Reject { get; set; }
        public string Remarks { get; set; }
        public string Account { get; set; }

        public string VoucherDescription { get; set; }

        public decimal Amountto { get; set; }
        public string BudgetCharging { get; set; }

        public string BudgetAccounting { get; set; }
        public string FacultyBudget { get; set; }

        public string DeptBudget { get; set; }
        public string AccountName { get; set; }

        public bool SendforApproval { get; set; }
    }
}

 
  
