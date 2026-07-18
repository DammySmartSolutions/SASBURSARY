using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class VoteBookList
    {
        public int VoteBookID { get; set; }
        public DateTime Date { get; set; }
        public string PaymentVoucherNo { get; set; }

        public string Particular { get; set; }
        public decimal Payment { get; set; }
        public decimal CommittedPayment { get; set; }
        public decimal Balance { get; set; }
        public decimal UncommittedBalance { get; set; }
        public string Remarks { get; set; }

        public string LiabilitiesReference { get; set; }
        public decimal LiabilitiesIncured { get; set; }
        public decimal OutstandingLiabilities { get; set; }

        public int CompanyID { get; set; }
    }
}

 
 
   
 
  