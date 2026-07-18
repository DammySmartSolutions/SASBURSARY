using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class ContractRegistrationList
    {
        public string ContractName { get; set; }
        public string ContractName2 { get; set; }
        public string Code { get; set; }

        public decimal ContractSum { get; set; }

        public decimal BalanceonP { get; set; }

        public string SupplierName { get; set; }

        public string SubContract { get; set; }

        public decimal  AmtAwarded { get; set; }

        public string Property { get; set; }

        public int ContractRegistrationID { get; set; }

        public int CompanyID { get; set; }

        public DateTime RegDate { get; set; }
    }
}



   
 
   

   