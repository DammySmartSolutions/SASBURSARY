using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class TaxReliefList
    {

        public int TaxReliefID { get; set; }
        public int CompanyID { get; set; }

        public string Pension { get; set; }


        public string NHF { get; set; }

        public string NHIS { get; set; }
        public string NSITF { get; set; }

    }
}


