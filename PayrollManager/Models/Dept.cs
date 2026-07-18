using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class Dept
    {
        public int DeptID { get; set; }

        public int CompanyID { get; set; }
        public string FacultyName { get; set; }

        public string FacultyType { get; set; }
        public string DeptName { get; set; }
    }
}