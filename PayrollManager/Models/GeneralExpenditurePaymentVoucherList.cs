using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class GeneralExpenditurePaymentVoucherList
    {
        public int PaymentVoucherExpenditure { get; set; }
        public string PaymentNature { get; set; }
        public string StaffApplying { get; set; }

        public string Beneficiary { get; set; }

        public string Faculty { get; set; }

        public string Dept { get; set; }

        public DateTime Date { get; set; }

        
        public string AccountDebited { get; set; }
        public Boolean SendforApproval { get; set; }
        public int CompanyID { get; set; }
        public string GECPVNO { get; set; }

        public decimal TotalAmount { get; set; }


    }
}


 
  
 
   
 