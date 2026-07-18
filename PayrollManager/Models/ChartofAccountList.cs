using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class ChartofAccountList
    {
        public long ChartCodeNo { get; set; }
        public string ChartName { get; set; }
        public string ChartHeading { get; set; }
        public string FullChartDetail { get; set; }
        public int CompanyID { get; set; }
        public int ChartID { get; set; }

    }
}


