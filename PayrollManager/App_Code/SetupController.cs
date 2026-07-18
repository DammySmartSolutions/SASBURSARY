using PayrollManager.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Newtonsoft.Json;
using System.Web.Script.Services;
using System.Web.SessionState;
using System.Web;
 

namespace PayrollManager.App_Code
{
    public class SetupController : ApiController
    {
        Models.PayrollEntities Db = new Models.PayrollEntities();
        int comid;

        
        // public int getSession()
        //{
        //    var session = HttpContext.Current.Session;
        //    if (session != null)
        //    {
        //        comid = int.Parse(session["CompanyID"].ToString());
               
        //    }

        //    return comid;

        //}

        [HttpGet, HttpPost]
        [ActionName("LoadFaculty")]
        public IEnumerable<tblFaculty> LoadFaculty()

        {
            int comid =0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                 comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                 Redirect("LoginPage.aspx");

            }

            var query = Db.tblFaculty.Where(x=>x.CompanyId== comid).OrderByDescending(x=> x.FacultyID).ToArray();


            return query;
        }




        [HttpGet, HttpPost]
        [ActionName("DeleteFaculty")]

        public int DeleteFaculty(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblFaculty where CompanyID = " + CompanyID + " and FacultyID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }






        [HttpGet, HttpPost]
        [ActionName("LoadDept")]
        public IEnumerable<tblDept> LoadDept()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblDept.Where(x=>x.CompanyID == comid).OrderByDescending(x=>x.DeptID).ToArray();


            return query;
        }




        [HttpGet, HttpPost]
        [ActionName("DeleteDept")]

        public int DeleteDept(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblDept where CompanyID = " + CompanyID + " and DeptID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("LoadUnit")]
        public IEnumerable<tblUnits> LoadUnit()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblUnits.Where(x=>x.CompanyID== comid).OrderByDescending(x=>x.UnitID).ToArray();


            return query;
        }


        [HttpGet, HttpPost]
        [ActionName("DeleteUnit")]

        public int DeleteUnit(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblUnits where CompanyID = " + CompanyID + " and UnitID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }





        [HttpGet]
        public IEnumerable<tblDept> LoadDeptByFaculty(string FacultyName)
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblDept.Where(x => x.FacultyName == FacultyName && x.CompanyID==comid).ToArray();


            return query;
        }

        [HttpGet, HttpPost]
        [ActionName("LoadStaffType")]
        public IEnumerable<tblStaffTypes> LoadStaffType()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblStaffTypes.Where(x=>x.CompanyID ==comid).OrderByDescending(x=>x.StaffTypeID).ToArray();


            return query;
        }




        [HttpGet, HttpPost]
        [ActionName("DeleteStaffType")]

        public int DeleteStaffType(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblStaffTypes where CompanyID = " + CompanyID + " and StaffTypeID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }





        [HttpGet, HttpPost]
        [ActionName("LoadEmployeeClass")]
        public IEnumerable<tblEmployeeClass> LoadEmployeeClass()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblEmployeeClass.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.EmpClassID).ToArray();


            return query;
        }



        [HttpGet, HttpPost]
        [ActionName("DeleteStaffTypeClass")]

        public int DeleteStaffTypeClass(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblEmployeeClass where CompanyID = " + CompanyID + " and EmpClassID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }





        [HttpGet, HttpPost]
        [ActionName("LoadAllowanceSetup")]
        public IEnumerable<tblAllowances> LoadAllowanceSetup()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblAllowances.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.AllowanceID).ToArray();


            return query;
        }

        [HttpGet, HttpPost]
        [ActionName("DeleteAllowances")]

        public int DeleteAllowances(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblAllowances where CompanyID = " + CompanyID + " and AllowanceID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }



















        [HttpGet, HttpPost]
        [ActionName("LoadDeductionSetup")]
        public IEnumerable<tblDeduction> LoadDeductionSetup()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblDeduction.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.DeductionID).ToArray();


            return query;
        }


        [HttpGet, HttpPost]
        [ActionName("DeleteDeductions")]

        public int DeleteDeductions(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblDeduction where CompanyID = " + CompanyID + " and DeductionID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }












        [HttpGet, HttpPost]
        [ActionName("LoadSalaryScaleSetup")]
        public IEnumerable<tblSalaryScale> LoadSalaryScaleSetup()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblSalaryScale.Where(x=>x.CompanyID == comid).OrderByDescending(x=>x.SalaryScaleID).ToArray();


            return query;
        }


        [HttpGet, HttpPost]
        [ActionName("DeleteSalaryScale")]

        public int DeleteSalaryScale(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblSalaryScale where CompanyID = " + CompanyID + " and SalaryScaleID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }





        [HttpGet, HttpPost]
        [ActionName("LoadUsers")]
        public IEnumerable<tblCreateAdmin> LoadUsers()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblCreateAdmin.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.AdminID).ToArray();


            return query;
        }



        [HttpGet, HttpPost]
        [ActionName("DeleteUsers")]

        public int DeleteUsers(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblCreateAdmin where CompanyID = " + CompanyID + " and AdminID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }





        [HttpGet, HttpPost]
        [ActionName("LoadStaffTypeClass")]
        public IEnumerable<tblStaffTypeClass> LoadStaffTypeClass()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblStaffTypeClass.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.StaffTypeClassID).ToArray();


            return query;
        }



        [HttpGet, HttpPost]
        [ActionName("DeleteStaffTypeUnit")]

        public int DeleteStaffTypeUnit(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblStaffTypeClass where CompanyID = " + CompanyID + " and StaffTypeClassID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }




        [HttpGet, HttpPost]
        [ActionName("LoadEmployeeData")]
        public IEnumerable<tblEmployees> LoadEmployeeData()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblEmployees.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.BursaryID).ToArray();
            return query;


                      
        }



        [HttpGet, HttpPost]
        [ActionName("LoadEmployeeAcademics")]
        public IEnumerable<tblAcademicBackgrounds> LoadEmployeeAcademics()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblAcademicBackgrounds.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.AcademicID).ToArray();
            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("DeleteEmployeeAcad")]

        public int DeleteEmployeeAcad(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblAcademicBackgrounds where CompanyID = " + CompanyID + " and AcademicID = '" + id + "'");


            Db.SaveChanges();





            return query;

        }







        [HttpGet, HttpPost]
        [ActionName("LoadEmployeeBank")]
        public IEnumerable<tblBankDetails> LoadEmployeeBank()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblBankDetails.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.BankID).ToArray();
            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("DeleteEmployeeBank")]

        public int DeleteEmployeeBank(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblBankDetails where CompanyID = " + CompanyID + " and BankID = '" + id + "'");


            Db.SaveChanges();





            return query;

        }









        [HttpGet, HttpPost]
        [ActionName("LoadEmployeeNextofKin")]
        public IEnumerable<tblNextofKins> LoadEmployeeNextofKin()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblNextofKins.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.NextofKinID).ToArray();
            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteEmployeeNextKin")]

        public int DeleteEmployeeNextKin(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblNextofKins where CompanyID = " + CompanyID + " and NextofKinID = '" + id + "'");


            Db.SaveChanges();





            return query;

        }











        [HttpGet, HttpPost]
        [ActionName("LoadEmployeePensionDetail")]
        public IEnumerable<tblPensionDetails> LoadEmployeePensionDetail()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblPensionDetails.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.PensionID).ToArray();
            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteEmployeePension")]

        public int DeleteEmployeePension(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblPensionDetails where CompanyID = " + CompanyID + " and PensionID = '" + id + "'");


            Db.SaveChanges();





            return query;

        }









        [HttpGet, HttpPost]
        [ActionName("LoadEmployeeList")]

        public IEnumerable<tblEmployees> LoadEmployeeList()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblEmployees.Where(x=>x.CompanyID==comid).ToArray();
            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("DeleteEmployeelist")]

        public int DeleteEmployeelist(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblEmployees where CompanyID = " + CompanyID + " and BursaryID = '" + id + "'");


            Db.SaveChanges();

          



            return query;

        }




        [HttpGet, HttpPost]

        public IEnumerable<tblSchoolDetails> LoadSchool()
        {

            var query = Db.tblSchoolDetails.ToArray();
            return query;
            
        }


        [HttpGet, HttpPost]
        [ActionName("DeleteSchool")]

        public int DeleteSchool(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblSchoolDetails where CompanyID = " + CompanyID + " and SchoolID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }





        [HttpGet, HttpPost]
        [ActionName("LoadStaffDesignation")]

        public IEnumerable<tblStaffDesignation> LoadStaffDesignation()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblStaffDesignation.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.StaffDesnID).ToArray();
            return query;
           
        }




        [HttpGet, HttpPost]
        [ActionName("DeleteStaffDesg")]

        public int DeleteStaffDesg(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblStaffDesignation where CompanyID = " + CompanyID + " and StaffDesnID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }





        [HttpGet, HttpPost]
        [ActionName("LoadSalaryAllowance")]

        public IEnumerable<tblSalaryAllowance> LoadSalaryAllowance()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblSalaryAllowance.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.SalaryAllowanceID).ToArray();
            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("LoadTaxTable")]

        public IEnumerable<tblTax> LoadTaxTable()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblTax.Where(x=>x.CompanyID==comid).OrderByDescending(x=> x.TaxID).ToArray();
            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("LoadSalaryDeduction")]

        public IEnumerable<tblSalaryDeduction> LoadSalaryDeduction()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblSalaryDeduction.Where(x=>x.CompanyID== comid).OrderByDescending(x=>x.SalaryDeductionID).ToArray();
            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("LoadNetPayForm")]

        public IEnumerable<tblNetPay> LoadNetPayForm()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblNetPay.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.NetPayID).ToArray();
            return query;

        }

        

        [HttpGet, HttpPost]
        [ActionName("LoadSalaryGroup")]

        public IEnumerable<tblSalaryGroup> LoadSalaryGroup()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblSalaryGroup.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.SalaryGroupID).ToArray();
            return query;

        }




        [HttpGet, HttpPost]
        [ActionName("DeleteSalaryGroup")]

        public int DeleteSalaryGroup(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblSalaryGroup where CompanyID = " + CompanyID + " and SalaryGroupID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }






        [HttpGet, HttpPost]
        [ActionName("LoadPaymentType")]
        public IEnumerable<tblPaymentType> LoadPaymentType()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblPaymentType.Where(x=>x.CompanyID==comid).ToArray();
            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("LoadAllowanceScaleSetup")]
        public IEnumerable<tblAllowanceScale> LoadAllowanceScaleSetup()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblAllowanceScale.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.AllowanceScaleID).ToArray();
            return query;
            
        }

        [HttpGet, HttpPost]
        [ActionName("DeleteAllowanceDetail")]

        public int DeleteAllowanceDetail(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblAllowanceScale where CompanyID = " + CompanyID + " and AllowanceScaleID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }












        [HttpGet, HttpPost]
        [ActionName("LoadAllowanceScaleFlatSetup")]
        public IEnumerable<tblAllowanceScaleFlat> LoadAllowanceScaleFlatSetup()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblAllowanceScaleFlat.Where(x=>x.CompanyID == comid).OrderByDescending(x=>x.AllowanceScaleID).ToArray();
            return query;
            
        }


        [HttpGet, HttpPost]
        [ActionName("DeleteAllowanceScale")]

        public int DeleteAllowanceScale(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblAllowanceScaleFlat where CompanyID = " + CompanyID + " and AllowanceScaleID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }








        [HttpGet, HttpPost]
        [ActionName("LoadDeductionScaleFlatSetup")]

        public IEnumerable<tblDeductionScaleFlat> LoadDeductionScaleFlatSetup()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblDeductionScaleFlat.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.DeductionScaleID).ToArray();
            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("DeleteDeductionScaleFlat")]

        public int DeleteDeductionScaleFlat(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblDeductionScaleFlat where CompanyID = " + CompanyID + " and DeductionScaleID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }








        [HttpGet, HttpPost]
        [ActionName("LoadDeductionScaleSetup")]
        public IEnumerable<tblDeductionScale> LoadDeductionScaleSetup()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblDeductionScale.Where(x=>x.CompanyID == comid).OrderByDescending(x=>x.DeductionScaleID).ToArray();
            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("DeleteDeductionScale")]

        public int DeleteDeductionScale(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblDeductionScale where CompanyID = " + CompanyID + " and DeductionScaleID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }




        [HttpGet, HttpPost]
        [ActionName("LoadPensionForm")]
        public IEnumerable<tblPensionAmount> LoadPensionForm()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblPensionAmount.Where(x=>x.CompanyID == comid).OrderByDescending(x => x.PensionID).ToArray();
            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("DeletePensionAmount")]

        public int DeletePensionAmount(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblPensionAmount where CompanyID = " + CompanyID + " and PensionID = '" + id + "'");


            Db.SaveChanges();





            return query;

        }









        [HttpGet, HttpPost]
        [ActionName("LoadTaxReliefForm")]
        public IEnumerable<tblTaxRelief> LoadTaxReliefForm()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }



            var query = Db.tblTaxRelief.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.TaxReliefID).ToArray();
            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("DeleteTaxRelief")]

        public int DeleteTaxRelief(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblTaxRelief where CompanyID = " + CompanyID + " and TaxReliefID = '" + id + "'");


            Db.SaveChanges();





            return query;

        }




        [HttpGet, HttpPost]
        [ActionName("LoadAdminUsers")]
        public IEnumerable<tblCreateAdminUser> LoadAdminUsers()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }



            var query = Db.tblCreateAdminUser.OrderByDescending(x => x.AdminID).ToArray();
            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("DeleteAdminUsers")]

        public int DeleteAdminUsers(int id)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblCreateAdminUser where AdminID = '" + id + "'");


            Db.SaveChanges();





            return query;

        }














        [HttpGet, HttpPost]
        [ActionName("LoadPayrollCreated")]
        public IEnumerable<tblCreatePayroll> LoadPayrollCreated()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            string currentMonth = DateTime.Now.ToString("MMMM");
            string currentYear = DateTime.Now.Year.ToString();

            var query = Db.tblCreatePayroll.Where(x => x.Month == currentMonth && x.Year == currentYear && x.CompanyID == comid).GroupBy(x => x.StaffCode).Select(x => x.FirstOrDefault()).ToArray();
                       
            return query;

        }
        


        [HttpGet, HttpPost]
        [ActionName("LoadPayrollBarchart")]
        public IEnumerable<ReportTotalList> LoadPayrollBarchart()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            string currentYear = DateTime.Now.Year.ToString();

                          
                              var query = Db.tblReportPayrollTotal.Where(x => x.Year == currentYear && x.CompanyID==comid)
                             .Select(x => new ReportTotalList()
                             {
                                 Month = x.Month, 
                                 totalGrossPay  =x.totalGrossPay,
                                 totalPayID = x.totalPayID,
                             }).Distinct().ToArray();


            return query.OrderBy(x=>x.totalPayID);




           


            }



        [HttpGet, HttpPost]
        [ActionName("LoadTaxBarchart")]
        public IEnumerable<ReportTotalList> LoadTaxBarchart()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            string currentYear = DateTime.Now.Year.ToString();


            var query = Db.tblReportPayrollTotal.Where(x =>  x.Year == currentYear && x.CompanyID==comid)
           .Select(x => new ReportTotalList()
           {
               Month = x.Month,
              totalTax = x.totalTax,
               totalPayID = x.totalPayID,
           }).Distinct().ToArray();


            return query.OrderBy(x => x.totalPayID);







        }




        [HttpGet, HttpPost]
        [ActionName("LoadStaffBarchart")]
        public IEnumerable<StaffChart> LoadStaffBarchart()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblEmployees.Where(x=>x.CompanyID==comid).GroupBy(x=>x.Faculty)
                            .Select(x => new StaffChart()
                            {

                                BursaryID = x.Count(),
                                Faculty = x.Key,
                              
                            }).Distinct().ToArray();


            return query;




          //  return query.ToArray();

        }




        [HttpGet, HttpPost]
        [ActionName("LoadPayrollList")]
        public IEnumerable<ListPayrollID> LoadPayrollList()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }



            var query = Db.tblCreatePayroll.Where(x=>x.CompanyID==comid)
                             .Select(x => new ListPayrollID()
                             {

                                 PayrollID = x.PayrollID,
                                 Month = x.Month,
                                 Year = x.Year,
                             }).Distinct().ToArray();
                            

                return query;


            }


        [HttpGet, HttpPost]
        [ActionName("LoadTotalStaffs")]
        public string LoadTotalStaffs()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblEmployees.Where(x => x.CompanyID == comid && (x.StaffStatus == "ACTIVE" || x.StaffStatus == "LEAVE"))
                .Select(x => new CountTotal_Staffs()
                {

                    totalnumber = x.BursaryID,

                }).Count();
            string total = Convert.ToString(query);

            return total;

        }

        [HttpGet, HttpPost]
        [ActionName("LoadAcadTotalStaffs")]
        public string LoadAcadTotalStaffs()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblEmployees.Where(x => x.CompanyID == comid &&  x.StaffType=="ACADEMIC" && (x.StaffStatus == "ACTIVE" || x.StaffStatus == "LEAVE"))
                .Select(x => new CountTotal_Staffs()
                {

                    totalnumber = x.BursaryID,

                }).Count();
            string total = Convert.ToString(query);

            return total;

        }


        [HttpGet, HttpPost]
        [ActionName("LoadTotalSystemUser")]
        public int LoadTotalSystemUser()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            int total = Db.tblCreateAdmin.Where(x => x.CompanyID == comid).Count();
            //    .Select(x => new CountTotal_Staffs()
            //    {

            //        totalnumber = x.BursaryID,

            //    }).Count();
            //string total = Convert.ToString(query);

            return total;

        }







        [HttpGet, HttpPost]
        [ActionName("LoadNonAcadTotalStaffs")]
        public string LoadNonAcadTotalStaffs()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblEmployees.Where(x => x.CompanyID == comid &&  x.StaffType == "NON-ACADEMIC" && (x.StaffStatus == "ACTIVE" || x.StaffStatus == "LEAVE"))
                .Select(x => new CountTotal_Staffs() 
                {

                    totalnumber = x.BursaryID,

                }).Count();
            string total = Convert.ToString(query);

            return total;

        }


        [HttpGet, HttpPost]
        [ActionName("LoadAccountingYear")]

        public IEnumerable<tblAccountingYear> LoadAccountingYear()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblAccountingYear.Where(x=>x.CompanyID == comid).OrderByDescending(x=>x.AccountingYearID).ToArray();
            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("DeleteAccountingYear")]

        public int DeleteAccountingYear(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblAccountingYear where CompanyID = " + CompanyID + " and AccountingYearID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("LoadBankNames")]

        public IEnumerable<tblBankName> LoadBankNames()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblBankName.ToArray();
            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("DeleteBankName")]

        public int DeleteBankName(int id)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblBankName where BankNameID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }






        [HttpGet, HttpPost]
        [ActionName("LoadBudgetYear")]

        public IEnumerable<tblBudgetYear> LoadBudgetYear()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblBudgetYear.Where(x=>x.CompanyID == comid).ToArray();

            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("LoadContractRegistration")]

        public IEnumerable<tblContractRegistration> LoadContractRegistration()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblContractRegistration.Where(x=>x.CompanyID==comid).OrderByDescending(x=>x.ContractRegistrationID).ToArray();

            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteContractRegistration")]

        public int DeleteContractRegistration(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblContractRegistration where COMPANYID = " + CompanyID + " and ContractRegistrationID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("LoadContractorAdvanceInvoiceReg")]

        public IEnumerable<tblContractorAdvanceInvoiceRegistration> LoadContractorAdvanceInvoiceReg()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblContractorAdvanceInvoiceRegistration.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.ContractorAdvanceInvoiceID).ToArray();

            return query;

        }


        

          [HttpGet, HttpPost]
        [ActionName("LoadTaxTypes")]

        public IEnumerable<tblTaxTypes> LoadTaxTypes()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblTaxTypes.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.TaxTypesID).ToArray();

            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("DeleteTaxType")]

        public int DeleteTaxType(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblTaxTypes where CompanyID = " + CompanyID + " and TaxTypesID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }





        [HttpGet, HttpPost]
        [ActionName("LoadChartHeading")]

        public IEnumerable<tblChartofAccountHeading> LoadChartHeading()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblChartofAccountHeading.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.HeadingID).ToArray();

            return query;
            
        }

   
        [HttpGet, HttpPost]
        [ActionName("DeleteChartHead")]
    
        public  int DeleteChartHead(int id, int CompanyID)
        {
            
          

           var query = Db.Database.ExecuteSqlCommand("Delete from tblChartofAccountHeading where CompanyID = " + CompanyID + " and HeadingID = '" + id + "'");

          
            Db.SaveChanges();
            return query;

        }

        

             [HttpGet, HttpPost]
             [ActionName("LoadChartAccount")]

        public IEnumerable<tblChartofAccountRealTable> LoadChartAccount()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }



            var query = Db.tblChartofAccountRealTable.Where(x=>x.COMPANYID==comid).OrderByDescending(x=>x.CHARTID).ToArray();

            
                     return query;

        }


        

              [HttpGet, HttpPost]
        [ActionName("DeleteChartAccount")]

        public int DeleteChartAccount(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblChartofAccountRealTable where COMPANYID = " + CompanyID + " and CHARTID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("LoadBudgetCategory")]

        public IEnumerable<tblBudgetCategory> LoadBudgetCategory()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblBudgetCategory.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.BudgetCatID).ToArray();


            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("DeleteBudgetCategory")]

        public int DeleteBudgetCategory(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblBudgetCategory where CompanyID = " + CompanyID + " and BudgetCatID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }

      

          [HttpGet, HttpPost]
        [ActionName("LoadFacultyBudgetCode")]

        public IEnumerable<tblFacultyBudgetCode> LoadFacultyBudgetCode()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }



            var query = Db.tblFacultyBudgetCode.Where(x=>x.CompanyID == comid).OrderByDescending(x => x.BudgetCodeID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteFacultyBudgetCode")]

        public int DeleteFacultyBudgetCode(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblFacultyBudgetCode where CompanyID = " + CompanyID + " and BudgetCodeID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }





        [HttpGet, HttpPost]
        [ActionName("LoadDeptBudgetCode")]

        public IEnumerable<tblDeptBudgetCode> LoadDeptBudgetCode()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblDeptBudgetCode.Where(x=>x.CompanyID == comid).OrderByDescending(x => x.DeptBudgetCodeID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteDeptBudgetCode")]

        public int DeleteDeptBudgetCode(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblDeptBudgetCode where CompanyID = " + CompanyID + " and DeptBudgetCodeID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }




        


        [HttpGet, HttpPost]
        [ActionName("LoadBudgetItem")]

        public IEnumerable<tblFinancialBudget> LoadBudgetItem()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblFinancialBudget.Where(x=>x.CompanyID == comid).OrderByDescending(x => x.BudgetID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteBudgetItem")]

        public int DeleteBudgetItem(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblFinancialBudget where CompanyID = " + CompanyID + " and BudgetID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("LoadVoteBook")]

        public IEnumerable<tblVoteBook> LoadVoteBook()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblVoteBook.Where(x=>x.CompanyID == comid).OrderByDescending(x => x.VoteBookID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteVoteBook")]

        public int DeleteVoteBook (int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblVoteBook where CompanyID = " + CompanyID + " and VoteBookID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }



        

         [HttpGet, HttpPost]
        [ActionName("LoadVendorDetail")]

        public IEnumerable<tblVendorDetail> LoadVendorDetail()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblVendorDetail.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.VendorID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteVendorDetail")]

        public int DeleteVendorDetail(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblVendorDetail where CompanyID = " + CompanyID + " and VendorID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }


        

        


               [HttpGet, HttpPost]
        [ActionName("LoadVendorBankDetails")]

        public IEnumerable<tblVendorBankDetails> LoadVendorBankDetails()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblVendorBankDetails.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.VendorCode).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteVendorBankDetail")]

        public int DeleteVendorBankDetail(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblVendorBankDetails where CompanyID = " + CompanyID + " and BankID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }





        [HttpGet, HttpPost]
        [ActionName("LoadConfig")]

        public IEnumerable<tblConfig> LoadConfig()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblConfig.Where(x => x.CompanyID == comid).OrderByDescending(x => x.ConfigID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteEmail")]

        public int DeleteEmail(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblConfig where CompanyID = " + CompanyID + " and ConfigID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }




        [HttpGet, HttpPost]
        [ActionName("LoadCompanyBankDetails")]

        public IEnumerable<tblCompanyBankDetails> LoadCompanyBankDetails()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }
            var query = Db.tblCompanyBankDetails.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.BankID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteCompanyBankDetail")]

        public int DeleteCompanyBankDetail(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblCompanyBankDetails where CompanyID = " + CompanyID + " and BankID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }


        


       [HttpGet, HttpPost]
        [ActionName("LoadModeofPayment")]

        public IEnumerable<tblModeofPayment> LoadModeofPayment()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblModeofPayment.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.ModePaymentID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeletePaymentMode")]

        public int DeletePaymentMode(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblModeofPayment where CompanyID = " + CompanyID + " and ModePaymentID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }



        

        [HttpGet, HttpPost]
        [ActionName("LoadLPOItems")]

        public IEnumerable<tblLPOItems> LoadLPOItems()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblLPOItems.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.LPOItemID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteLPOItem")]

        public int DeleteLPOItem(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblLPOItems where CompanyID = " + CompanyID + " and LPOItemID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }




        [HttpGet, HttpPost]
        [ActionName("LoadLPODetails")]

        public IEnumerable<tblLPODetails> LoadLPODetails()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblLPODetails.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.LPOID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteLPODetail")]

        public int DeleteLPODetail(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblLPODetails where CompanyID = " + CompanyID + " and LPOID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }





        [HttpGet, HttpPost]
        [ActionName("LoadNatureofPayment")]

        public IEnumerable<tblNatureofPayment> LoadNatureofPayment()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblNatureofPayment.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.PaymentNature).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeletePaymentNature")]

        public int DeletePaymentNature(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblNatureofPayment where CompanyID = " + CompanyID + " and PaymentNatureID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }

        

          [HttpGet, HttpPost]
        [ActionName("LoadGECPVItems")]

        public IEnumerable<tblGeneralExpCommit> LoadGECPVItems()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblGeneralExpCommit.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.ItemID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteGECPVItem")]

        public int DeleteGECPVItem(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblGeneralExpCommit where CompanyID = " + CompanyID + " and ItemID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("LoadGECPVDetails")]

        public IEnumerable<tblGeneralExpenditurePaymentVoucher> LoadGECPVDetails()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblGeneralExpenditurePaymentVoucher.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.PaymentVoucherExpenditure).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteGECPVDetail")]

        public int DeleteGECPVDetail(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblGeneralExpenditurePaymentVoucher where CompanyID = " + CompanyID + " and PaymentVoucherExpenditure = '" + id + "'");


            Db.SaveChanges();
            return query;

        }





        [HttpGet, HttpPost]
        [ActionName("LoadRequisitionType")]

        public IEnumerable<tblRequistionTypes> LoadRequisitionType()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblRequistionTypes.Where(x=>x.CompanyID == comid).OrderByDescending(x => x.RequistionTypeID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteRequisitionType")]

        public int DeleteRequisitionType(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblRequistionTypes where CompanyID = " + CompanyID + " and RequistionTypeID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("LoadCPPItems")]

        public IEnumerable<tblContractorPayFinalAcct> LoadCPPItems()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblContractorPayFinalAcct.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.ItemID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteCPPItem")]

        public int DeleteCPPItem(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblContractorPayFinalAcct where CompanyID = " + CompanyID + " and ItemID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("LoadCPPDetails")]

        public IEnumerable<tblContractorProcessingDetails> LoadCPPDetails()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblContractorProcessingDetails.Where(x=>x.CompanyID== comid).OrderByDescending(x => x.CPPID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeleteCPPDetails")]

        public int DeleteCPPDetails(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblContractorProcessingDetails where CompanyID = " + CompanyID + " and CPPID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("LoadPFANames")]

        public IEnumerable<tblPensionFundAdministrator> LoadPFANames()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblPensionFundAdministrator.Where(x => x.CompanyID == comid).OrderByDescending(x => x.PFAID).ToArray();


            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("DeletePFAName")]

        public int DeletePFAName(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblPensionFundAdministrator where CompanyID = " + CompanyID + " and PFAID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }










        [HttpGet, HttpPost]
        [ActionName("LoadCashAdvanceCleared")]

        public IEnumerable<tblCashAdvanceClearAudit> LoadCashAdvanceCleared()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblCashAdvanceClearAudit.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.CashAdvanceClearedID).ToArray();


            return query;

        }

        


        [HttpGet, HttpPost]
        [ActionName("LoadAuditedCashAdvanceCleared")]

        public IEnumerable<tblCashAdvanceClearAudit> LoadAuditedCashAdvanceCleared()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }


            var query = Db.tblCashAdvanceClearAudit.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.CashAdvanceClearedID).ToArray();


            return query;

        }


        

        [HttpGet, HttpPost]
        [ActionName("DeleteStaffAllowanceItems")]

        public int DeleteStaffAllowanceItems (int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblSalaryAllowance where CompanyID = " + CompanyID + " and SalaryAllowanceID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }


        

        [HttpGet, HttpPost]
        [ActionName("DeleteStaffDeductionItems")]

        public int DeleteStaffDeductionItems(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblSalaryDeduction where CompanyID = " + CompanyID + " and SalaryDeductionID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }


        


         [HttpGet, HttpPost]
        [ActionName("LoadBudgetCommitmentProcessing")]

        public IEnumerable<tblBudgetProcessingCommitment> LoadBudgetCommitmentProcessing()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblBudgetProcessingCommitment.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.BCPID).ToArray();


            return query;

        }




        [HttpGet, HttpPost]
        [ActionName("DeleteBudgetCommitmentProcess")]

        public int DeleteBudgetCommitmentProcess(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblBudgetProcessingCommitment where CompanyID = " + CompanyID + " and BCPID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("LoadJobStatus")]

        public IEnumerable<tblJobStatus> LoadJobStatus()
        {

            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblJobStatus.Where(x=>x.CompanyID ==comid).OrderByDescending(x => x.JobstatusID).ToArray();


            return query;

        }




        [HttpGet, HttpPost]
        [ActionName("DeleteJobStatus")]

        public int DeleteJobStatus(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblJobStatus where CompanyID = " + CompanyID + " and JobstatusID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("LoadAccountingPoint")]

        public IEnumerable<tblAccountingPoint> LoadAccountingPoint()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblAccountingPoint.Where(x=>x.CompanyID==comid).OrderByDescending(x => x.AccountingPointID).ToArray();


            return query;

        }




        [HttpGet, HttpPost]
        [ActionName("DeleteAccountingPoint")]

        public int DeleteAccountingPoint(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblAccountingPoint where CompanyID = " + CompanyID + " and AccountingPointID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }



        [HttpGet, HttpPost]
        [ActionName("LoadAccountingUnit")]

        public IEnumerable<tblAccountingUnit> LoadAccountingUnit()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblAccountingUnit.Where(x=>x.CompanyID == comid).OrderByDescending(x => x.AccountingUnitID).ToArray();


            return query;

        }


        

            [HttpGet, HttpPost]
        [ActionName("LoadInvoiceRegistration")]

        public IEnumerable<tblInvoiceRegistration> LoadInvoiceRegistration()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblInvoiceRegistration.Where(x => x.CompanyID == comid).OrderByDescending(x => x.InvoiceRegistrationID).ToArray();


            return query;

        }


        [HttpGet, HttpPost]
        [ActionName("LoadInvoiceCoding")]

        public IEnumerable<tblInvoiceCoding> LoadInvoiceCoding()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblInvoiceCoding.Where(x => x.CompanyID == comid).OrderByDescending(x => x.InvoiceCodingID).ToArray();


            return query;

        }





        [HttpGet, HttpPost]
        [ActionName("DeleteAccountingUnit")]

        public int DeleteAccountingUnit(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblAccountingUnit where CompanyID = " + CompanyID + " and AccountingUnitID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }

        [HttpGet, HttpPost]
        [ActionName("LoadRevenueTemplate")]

        public IEnumerable<tblUploadTemplate> LoadRevenueTemplate()
        {
            int comid = 0;

            var session = HttpContext.Current.Session;
            if (session != null)
            {
                comid = int.Parse(session["Companyid"].ToString());

            }

            else
            {
                Redirect("LoginPage.aspx");

            }

            var query = Db.tblUploadTemplate.Where(x => x.CompanyID == comid).OrderByDescending(x => x.UploadTemplateID).ToArray();


            return query;

        }





        [HttpGet, HttpPost]
        [ActionName("DeleteRevenueTemplate")]

        public int DeleteRevenueTemplate(int id, int CompanyID)
        {



            var query = Db.Database.ExecuteSqlCommand("Delete from tblUploadTemplate where CompanyID = " + CompanyID + " and UploadTemplateID = '" + id + "'");


            Db.SaveChanges();
            return query;

        }





        public class faculty
        {
            int FacultyID { get; set; }
            string Name { get; set; }
        }




    }
}
