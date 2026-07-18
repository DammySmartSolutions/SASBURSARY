using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PayrollManager.Models;
using System.Data.Entity;


namespace PayrollManager
{
    public partial class CreatePayroll : System.Web.UI.Page
    {
        int comid;
        Models.PayrollEntities Db = new Models.PayrollEntities();
        private IQueryable<tblCreatePayroll> checksifitexist;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Companyid"] == null)
            {
                Response.Redirect("LoginPage.aspx");

            }


            else
            {
                comid = int.Parse(Session["Companyid"].ToString());

                if (!IsPostBack)
                {
                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                }

            }


                


           

        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }

        protected void btnCreatePayroll_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("CreatePayroll.aspx");
            }

            if (txtmonth.Value== "")

            {
                ShowMessage("Select Month and Year ");
                txtmonth.Focus();
                return;

            }

            try
            {
               string getmonthandyear = txtmonth.Value;
                string [] monthyear = getmonthandyear.Split('-');
                string year = monthyear[0];
                string month = monthyear[1];
                if(month =="01")
                { month = "January"; }
               else if (month == "02")
                { month = "February"; }

                else if (month == "03")
                { month = "March"; }

                else if (month == "04")
                { month = "April"; }

                else if (month == "05")
                { month = "May"; }

                else if (month == "06")
                { month = "June"; }

                else if (month == "07")
                { month = "July"; }

                else if (month == "08")
                { month = "August"; }

                else if (month == "09")
                { month = "September"; }

                else if (month == "10")
                { month = "October"; }

                else if (month == "11")
                { month = "November"; }

                else if (month == "12")
                { month = "December"; }

                else { }




                CreateTerminationList(month, year);


                checksifitexist = Db.tblCreatePayroll.Where(x => x.Month == month && x.Year == year && x.CompanyID == comid );

                int noofvalue = checksifitexist.Count();

                if (noofvalue != 0)
                {

                                  

                    Db.Database.ExecuteSqlCommand("Delete from tblCreatePayroll where CompanyID = " + comid + " and Month = '" + month + "' and Year= '" + year + "'");
                    Db.SaveChanges();



                }
               
                var getpayrollid = Db.tblAutoPayrollID.ToArray();
                int payid = getpayrollid[0].PayrollID;
                int newpayid= payid + 1;

                var updatepayrollid = Db.tblAutoPayrollID.Where(x => x.PayrollID == payid).FirstOrDefault();
                updatepayrollid.PayrollID = newpayid;
                Db.Entry(updatepayrollid).State = EntityState.Modified;
                Db.SaveChanges();



                Models.PayrollEntities SqlDb = new Models.PayrollEntities();


                Db.Database.ExecuteSqlCommand("Delete from tblEmpSalAllowance where CompanyID = " + comid + "");
                Db.SaveChanges();



                string insertempsal = " Insert into tblEmpSalAllowance(Staffid, BursaryID, EmpFullName, StaffType, StaffStatus, CompanyID, Allowance," +
                    "                     Amount, BasicPay)" +
                    "                   Select DISTINCT  A.Staffid, A.BursaryID, A.EmpFullName, A.StaffType, A.StaffStatus, A.CompanyID,  B.Allowance, " +
                     "                  B.Amount, C.BasicPay  from tblemployees A " +

                      "                   INNER JOIN tblAllowanceScaleFlat B " +
                      "                   INNER JOIN tblSalaryScale C        " +

                                      "     ON C.GradeLevel = B.GradeLevel " +
                                      "     ON B.GradeLevel = A.GradeLevel " +
                                      "    AND C.Step = B.Step          " +
                                      "    AND B.Step = A.Step " +
                                      "     AND C.SalaryGroup = B.SalaryGroup " +
                                      "     AND B.SalaryGroup = A.SalaryGroup " +
                                       "   AND C.StaffType = B.StaffType " +
                                       "   AND B.StaffType = A.StaffType " +

"WHERE A.CompanyID = " + comid + "      AND B.CompanyID = " + comid + "  and C.CompanyID = " + comid + " AND (A.StaffStatus = 'ACTIVE'   OR A.StaffStatus = 'LEAVE')";


                SqlDb.Database.ExecuteSqlCommand(insertempsal);
                SqlDb.SaveChanges();



           string updateempsal ="Insert into tblEmpSalAllowance(Staffid, BursaryID, EmpFullName, StaffType, StaffStatus, CompanyID, Allowance, Amount, BasicPay) "+
              " Select DISTINCT  A.Staffid, A.StaffCode, B.EmpFullName, A.StaffType, A.StaffStatus, A.CompanyID, A.AllowanceName, A.AllowanceAmount, A.BasicPay "+
           "  from tblSalaryAllowance A "+
           "  inner join tblEmployees B "+
           " on B.BursaryID = A.StaffCode "+
           "  AND B.StaffID = A.StaffID "+
            "  WHERE A.CompanyID = " + comid + " AND B.CompanyID = " + comid + "";

                SqlDb.Database.ExecuteSqlCommand(updateempsal);
                SqlDb.SaveChanges();






                string insertpay = "INSERT INTO tblCreatePayroll(PayrollID, StaffID, StaffCode, Staff_Names, StaffType, StaffStatus, BasicPay, AllowanceNames, " +
"   AllowancesAmount, DeductionNames, DeductionsAmount, Pension, Tax, GrossPay, Netpay, CompanyID, Month, Year) " +
 "    select DISTINCT PayrollID = " + newpayid + ",  A.Staffid, A.BursaryID, A.EmpFullName, A.StaffType, A.StaffStatus, A.BasicPay, A.Allowance, A.Amount, " +
 "  B.DeductionName, B.DeductionAmount, C.IndividualPenAmt, D.MonthlyTax, E.GrossPay, E.NetPay, A.CompanyID, Month = '" + month + "', Year = '" + year + "' " +

                              "        from tblEmpSalAllowance A " +

                                    "        INNER   JOIN tblsalarydeduction B " +
                                     "        INNER JOIN tblpensionamount C " +
                                     "       INNER JOIN tblTax D " +
                                      "       INNER JOIN tblNetPay E " +

                                        "   ON E.StaffCode = D.StaffCode " +
                                        "    ON D.StaffCode = C.StaffCode " +
                                        "    ON C.StaffCode = B.StaffCode " +
                                        "   ON B.StaffCode = A.BursaryID " +

     "   WHERE A.CompanyID = " + comid + "      AND B.CompanyID = " + comid + "    AND C.CompanyID = " + comid + "    AND D.CompanyID = " + comid + "    AND E.CompanyID = " + comid + " " +
     "   AND (A.StaffStatus = 'ACTIVE'   OR A.StaffStatus = 'LEAVE')";




                SqlDb.Database.ExecuteSqlCommand(insertpay);
                SqlDb.SaveChanges();




                string insertpending = "INSERT INTO tblPendingList(PayrollID, StaffID, StaffCode, Staff_Names, StaffType, StaffStatus, BasicPay, AllowanceNames, " +
"   AllowancesAmount, DeductionNames, DeductionsAmount, Pension, Tax, GrossPay, Netpay, CompanyID, Month, Year) " +
 "    Select DISTINCT PayrollID = " + newpayid + ",  A.Staffid, A.BursaryID, A.EmpFullName, A.StaffType, A.StaffStatus, B.BasicPay, B.Allowance, B.Amount, " +
 "  C.DeductionName, C.DeductionAmount, D.IndividualPenAmt, E.MonthlyTax, F.GrossPay, F.NetPay, A.CompanyID, Month = '" + month + "', Year = '" + year + "' " +

              " from tblemployees A " +

                 "   INNER JOIN tblEmpSalAllowance B " +
                  "  INNER JOIN tblsalarydeduction C " +
                   " INNER JOIN tblpensionamount D " +
                 "   INNER JOIN tblTax E " +
                  "  INNER JOIN tblNetPay F " +

                  " ON F.StaffCode = E.StaffCode " +
                   " ON E.StaffCode = D.StaffCode " +
                   " ON D.StaffCode = C.StaffCode " +
                  " ON C.StaffCode = B.BursaryID " +
                  "  ON B.BursaryID = A.BursaryID " +



       " WHERE (A.CompanyID = " + comid + "  AND B.CompanyID = " + comid + " AND C.CompanyID = " + comid + " AND D.CompanyID = " + comid + " AND E.CompanyID = " + comid + " AND F.CompanyID = " + comid + ") " +
      "  AND (A.StaffStatus = 'ACTIVE'   OR A.StaffStatus = 'LEAVE') AND (A.PendingMonth='" + month + "' AND A.PendingYear ='" + year + "') ";



                SqlDb.Database.ExecuteSqlCommand(insertpending);
                SqlDb.SaveChanges();





                var   checksifitexisttotalpay = Db.tblTotalPay.Where(x => x.Month == month && x.Year == year && x.CompanyID == comid);

                int noofvaluetotalpay = checksifitexisttotalpay.Count();

                if (noofvaluetotalpay != 0)
                {



                    Db.Database.ExecuteSqlCommand("Delete from tblTotalPay where CompanyID = " + comid + " and Month = '" + month + "' and Year= '" + year + "'");
                    Db.SaveChanges();



                }




                string insertintotbltotalpay = "Insert into tblTotalPay(StaffCode, StaffID, totalPension, totalTax, totalGrossPay, totalNetPay, Month, Year, CompanyID, PayrollID) " +

                   " select distinct StaffCode, StaffID, Pension, Tax, GrossPay, Netpay, Month, Year, CompanyID, PayrollID from tblCreatePayroll " +

                   "where CompanyID = " + comid + " and Month = '" + month + "' and Year ='" + year + "' ";

                SqlDb.Database.ExecuteSqlCommand(insertintotbltotalpay);
                SqlDb.SaveChanges();

                decimal totgross = 0;
                decimal totnet = 0;
                decimal totpension = 0;
                decimal tottax = 0;
             ///int Companyid;
              ///tring rptyear, rptmonth;

                var checksvalue = Db.tblTotalPay.Where(x => x.CompanyID == comid && x.Month == month && x.Year ==year);

                 int noofvaluetotal = checksvalue.Count();


                for (int i = 0; i < noofvaluetotal; i++)
                {

                    var getvalues = (from t in Db.tblTotalPay.Where(x => x.CompanyID == comid && x.Month == month && x.Year == year)
                                     select new TotalPayList
                                     {

                                         totalGrossPay = t.totalGrossPay,
                                         totalNetPay = t.totalNetPay,
                                         totalPension = t.totalPension,
                                         totalTax = t.totalTax,
                                         Month = t.Month,
                                         Year = t.Year,
                                         CompanyID = t.CompanyID,

                                     }).ToArray();

                    //rptyear = getvalues[i].Year;
                    //rptmonth = getvalues[i].Month;
                    //Companyid = getvalues[i].CompanyID;

                    string allamount = getvalues[i].totalGrossPay;
                    string alamt = allamount.Replace(",", "");
                    decimal deductamt = decimal.Parse(alamt);
                    totgross = totgross + deductamt;


                    string totalnet = getvalues[i].totalNetPay;
                    string totalnetp = totalnet.Replace(",", "");
                    decimal totalnetpay = decimal.Parse(totalnetp);
                    totnet = totnet + totalnetpay;

                    string totalpen = getvalues[i].totalPension;
                    string totalpens = totalpen.Replace(",", "");
                    decimal totalpension = decimal.Parse(totalpens);
                    totpension = totpension + totalpension;

                    string totalt = getvalues[i].totalTax;
                    string totalta = totalt.Replace(",", "");
                    decimal totaltax = decimal.Parse(totalta);
                    tottax = tottax + totaltax;



                }

                var checksifitexistrpttotalpay = Db.tblReportPayrollTotal.Where(x => x.Month == month && x.Year == year && x.CompanyID == comid);

                int noofvaluerpttotalpay = checksifitexistrpttotalpay.Count();

                if (noofvaluerpttotalpay != 0)
                {
                    
                    Db.Database.ExecuteSqlCommand("Delete from tblReportPayrollTotal where CompanyID = " + comid + " and Month = '" + month + "' and Year= '" + year + "'");
                    Db.SaveChanges();

                 }


                var NewStaffClass = new tblReportPayrollTotal();
                NewStaffClass.CompanyID= comid;
                NewStaffClass.Month = month;
                NewStaffClass.Year = year;
                NewStaffClass.totalGrossPay = totgross.ToString("#,##0.00");
                NewStaffClass.totalNetPay= totnet.ToString("#,##0.00");
                NewStaffClass.totalPension = totpension.ToString("#,##0.00");
                NewStaffClass.totalTax = tottax.ToString("#,##0.00");
                Db.tblReportPayrollTotal.Add(NewStaffClass);
                Db.SaveChanges();



                var checksifitexistrpttotaldeduct = Db.tblReportDeduction.Where(x => x.Month == month && x.Year == year && x.CompanyID == comid);

                int noofvaluerpttotaldeduct = checksifitexistrpttotaldeduct.Count();

                if (noofvaluerpttotaldeduct != 0)
                {

                    Db.Database.ExecuteSqlCommand("Delete from tblReportDeduction where CompanyID = " + comid + " and Month = '" + month + "' and Year= '" + year + "'");
                    Db.SaveChanges();

                }


                string insertintotbltotaldeduct = "Insert into tblReportDeduction(StaffCode, StaffID, Staff_Names, DeductionNames, Amount, Month,Year, CompanyID) "+
    " SELECT distinct StaffCode, StaffID, Staff_Names, DeductionNames,   TRY_CAST(REPLACE(DeductionsAmount, ',', '') AS decimal(10, 2)) as Amount, Month,Year, "+
     "   CompanyID  FROM tblCreatePayroll "+
     "where CompanyID = " + comid + " and Month = '" + month + "' and Year ='" + year + "' ";

                SqlDb.Database.ExecuteSqlCommand(insertintotbltotaldeduct);
                SqlDb.SaveChanges();




                var checksifitexistrpttotalpension = Db.tblPensionReport.Where(x => x.Month == month && x.Year == year && x.CompanyID == comid);

                int noofvaluerpttotalpension = checksifitexistrpttotalpension.Count();

                if (noofvaluerpttotalpension != 0)
                {

                    Db.Database.ExecuteSqlCommand("Delete from tblPensionReport where CompanyID = " + comid + " and Month = '" + month + "' and Year= '" + year + "'");
                    Db.SaveChanges();

                }


                string insertintotbltotalpension = " Insert Into tblPensionReport (PFA,PinNumber,EmployeePension,StaffID, StaffCode,Staff_Names, CompanyID, Month, Year, TotalPenAmt) " +
 " Select DISTINCT A.PFA, A.PinNumber, TRY_CAST(REPLACE(B.Pension, ',', '') AS decimal(10, 2)) as EmployeePension , B.StaffID, B.StaffCode,B.Staff_Names,B.CompanyID, " +
 " B.Month, B.Year,  TRY_CAST(REPLACE(C.TotalPenAmt, ',', '') AS decimal(10, 2)) as TotalPenAmt  from tblPensionDetails A  " +
 " inner join tblcreatepayroll B " +
 " inner join tblPensionAmount C " +
 " on C.StaffCode = B.StaffCode " +
 " on B.StaffCode = A.BursaryID " +
 " and C.StaffID = B.StaffID " +
 " and B.StaffID = A.StaffID " +
 " where A.CompanyID = " + comid + " and B.CompanyID = " + comid + " and C.CompanyID = " + comid + "   " +
 " and B.Month = '" + month + "' and B.Year = '" + year + "' ";

                 SqlDb.Database.ExecuteSqlCommand(insertintotbltotalpension);
                SqlDb.SaveChanges();



                ShowMessage("Payroll Created Successfully");



            }

            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                string rs = "";
                foreach (var eve in ex.EntityValidationErrors)
                {
                    rs = string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    Console.WriteLine(rs);

                    foreach (var ve in eve.ValidationErrors)
                    {
                        rs += "<br />" + string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                    }
                }
                throw new Exception(rs);
            }


        }

        private void CreateTerminationList(string month, string year)
        {


           PayrollEntities SqlDb = new PayrollEntities();

            try
            {



                string insertterminate = "Insert into tblEmployeeTerminationList  " +
                                          "  select * from tblEmployees " +
          " where TerminationMonth = '" + month + "' and TerminationYear = '" + year + "' and CompanyID = " + comid + "";

                        

                SqlDb.Database.ExecuteSqlCommand(insertterminate);
                SqlDb.SaveChanges();



                Db.Database.ExecuteSqlCommand("Delete from tblEmployees where CompanyID = " + comid + " and TerminationMonth = '" + month + "' and TerminationYear = '" + year + "'");
                Db.SaveChanges();

            }

            
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                string rs = "";
                foreach (var eve in ex.EntityValidationErrors)
                {
                    rs = string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    Console.WriteLine(rs);

                    foreach (var ve in eve.ValidationErrors)
                    {
                        rs += "<br />" + string.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage);
                    }
                }
                throw new Exception(rs);
            }

        }

        private void ShowMessage(string Message)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

        }



    }
}