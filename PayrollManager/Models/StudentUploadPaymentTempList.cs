using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class StudentUploadPaymentTempList
    {
        public int ID { get; set; }
        public string TransID { get; set; }
        public string TransDate { get; set; }
        public string Institution { get; set; }

        public string CustomerName { get; set; }

        public string TerminalID { get; set; }

        public string MaskedCardPan { get; set; }

        public decimal Amount { get; set; }

        public string TranxStatus { get; set; }

        public string PaymentMode { get; set; }
        public string Channel { get; set; }

        public string PaymentItem { get; set; }

        public string PaymentNameDesc { get; set; }
        public string ApprovalCodeRecno { get; set; }
        public string BankName { get; set; }

        public string OtherInfo { get; set; }
        public string Narration { get; set; }
        public string MatricNumber { get; set; }

        public string StudentLevel { get; set; }
        public string Dept { get; set; }

        public string Session { get; set; }

        public int CompanyID { get; set; }

    }
}


 

   

 
  


 

 