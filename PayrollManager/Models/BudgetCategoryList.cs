using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class BudgetCategoryList
    {
        public int BudgetCatID { get; set; }
        public string BudgetCategory { get; set; }

        public int CompanyID { get; set; }
    }
}

