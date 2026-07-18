using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class Login
    {
        public int AdminID { get; set; }
        public int CompanyID { get; set; }
        public string AdminFname { get; set; }
        public string AdminLname { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string UserRole { get; set; }

        public string InstitutionName { get; set; }
    }
}