using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class BudgetSetupList
    {
        public int BudgetID { get; set; }
        public string StartMonth { get; set; }
        public string EndMonth { get; set; }
        public string Year { get; set; }
        public string Category { get; set; }
        public decimal FacultyBudgetCode { get; set; }
        public decimal DeptBudgetCode { get; set; }
        public string Faculty { get; set; }
        public string Dept { get; set; }
        public string ItemDescription { get; set; }
        public decimal TotalAmount { get; set; }
        public int CompanyID { get; set; }
    }
}



  
  
  
 

 