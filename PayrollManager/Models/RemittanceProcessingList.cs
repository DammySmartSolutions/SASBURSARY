using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class RemittanceProcessingList
    {

        public string DeductionType { get; set; }

        public DateTime DateBetween { get; set; }

        public DateTime DateAnd { get; set; }
        public Boolean ChkBoxSupplierCategory { get; set; }

        public string SupplierCategory { get; set; }

        public Boolean ChkBoxAccountingPoint { get; set; }

        public string AccountingPoint { get; set; }

        public Boolean chkBoxSupplierName { get; set; }

        public string SupplierName { get; set; }

        public Boolean chkPayingBank { get; set; }

        public string PayingBank { get; set; }
        public DateTime Date { get; set; }

        public string RemittanceHome { get; set; }

        public string AccountingPoint2 { get; set; }


        public decimal RemitAmount { get; set; }
        public string Remarks { get; set; }
        public Boolean SendForApproval { get; set; }

        public int RemittanceProcessingID { get; set; }

        public int CompanyID { get; set; }

    }
}

  
