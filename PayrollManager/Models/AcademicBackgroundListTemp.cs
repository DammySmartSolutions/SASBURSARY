using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class AcademicBackgroundListTemp
    {
        public string StaffID { get; set; }
        public int BursaryID { get; set; }
        public int CompanyID { get; set; }

        public string InstitutionName { get; set; }

        public string Qualification { get; set; }

        public DateTime AdmittedDate { get; set; }
        public DateTime GraduatedDate { get; set; }
    }
}


   