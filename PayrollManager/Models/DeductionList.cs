using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class DeductionList
    {
        public int DeductionID { get; set; }

        public int CompanyID { get; set; }
        public string  DeductionName { get; set; }

    }
}