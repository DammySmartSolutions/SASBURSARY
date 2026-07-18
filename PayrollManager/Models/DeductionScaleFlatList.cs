using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class DeductionScaleFlatList
    {


        public int DeductionScaleID { get; set; }
        public int CompanyID { get; set; }
        

        public string Deduction { get; set; }

       
        public string Amount { get; set; }

    }
}