using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class CashAdvanceClearanceList
    {

        public string RefNumber { get; set; }

        public string StaffName { get; set; }

        public DateTime TransactionDate { get; set; }
        public string Purpose { get; set; }

        public DateTime ExpectedRetireDate { get; set; }

        public decimal AmtCollected { get; set; }

        public decimal AmtReturned { get; set; }

        public DateTime DateCleared { get; set; }

        public string Comment { get; set; }

        public int CompanyID { get; set; }

        public int CashAdvanceClearedID { get; set; }

        public decimal Balance { get; set; }

        public string ClearedBy { get; set; }

    }
}


 

