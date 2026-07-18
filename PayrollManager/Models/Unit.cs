using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class Unit
    {
        public int UnitID { get; set; }
        public int CompanyID { get; set; }
        public int DeptID { get; set; }
        public int FacultyID { get; set; }
        public string  FacultyName { get; set; }
        public int UnitName { get; set; }
        public int DeptName { get; set; }
    }
}