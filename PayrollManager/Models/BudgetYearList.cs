using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class BudgetYearList
    {

        public int CompanyID { get; set; }

        public int BudgetYearID { get; set; }

        public string StartMonth { get; set; }

        public string EndMonth { get; set; }

        public string Year { get; set; }

    }
}

 