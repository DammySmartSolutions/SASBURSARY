using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class PaymentTypeName
    {
            public int PaymentTypeID { get; set; }

        public int CompanyID { get; set; }
        public string  PaymentType { get; set; }

    }
}

