using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PayrollManager.Models
{
    public class EmployeeTerminateList
    {
        public int EmployeeID { get; set; }
        public string StaffID { get; set; }
        public string Title { get; set; }
        public string EmpFname { get; set; }
        public string EmpMname { get; set; }
        public string EmpLname { get; set; }
        public string EmpFullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string MaritalStatus { get; set; }
        public int Age { get; set; }
        public string ContactAddress { get; set; }
        public long PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public string StateofOrigin { get; set; }
        public string LocalGovt { get; set; }
        public string StaffType { get; set; }
        public string StaffTypeClass { get; set; }
        public string StaffStatus { get; set; }
        public string Faculty { get; set; }
        public string Dept { get; set; }
        public string Unit { get; set; }
        public DateTime AppointmentDate { get; set; }
        public DateTime LastPromotionDate { get; set; }

        public string Designation { get; set; }

        public string SalaryGroup { get; set; }


        public int GradeLevel { get; set; }
        public int Step { get; set; }
        public int BursaryID { get; set; }
        public int CompanyID { get; set; }

        public string JobStatus { get; set; }

        public int Duration { get; set; }


        public string TerminationMonth { get; set; }


        public string TerminationYear { get; set; }

        public string PendingMonth { get; set; }


        public string PendingYear { get; set; }

        public DateTime TerminationDate { get; set; }

    }
}