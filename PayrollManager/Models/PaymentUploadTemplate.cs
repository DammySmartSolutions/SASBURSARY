using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class PaymentUploadTemplate
    {
        public int UploadTemplateID { get; set; }
        public string Template { get; set; }
        public int CompanyID { get; set; }
    }
}

 