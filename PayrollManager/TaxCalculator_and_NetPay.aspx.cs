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
    public partial class TaxCalculator_and_NetPay : System.Web.UI.Page
    {
        string taball;
        int comid;
        Models.PayrollEntities Db = new Models.PayrollEntities();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Companyid"].ToString() != null)
            {
                comid = int.Parse(Session["Companyid"].ToString());
                if (!IsPostBack)
                {
                   

                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());
                }

                if (taball != null)
                {
                    selected_tab.Value = taball;

                }

                else
                {
                    selected_tab.Value = "0";

                }

            }


            else
            {
                Response.Redirect("LoginPage.aspx");
            }




           
        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }

        protected void btnGetAnnGross_Click(object sender, EventArgs e)
        {
            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("TaxCalculator_and_NetPay.aspx");
            }


            if (txttaxstaffcode.Value == "")
            {
                ShowMessage("Enter Staff Code");

                txttaxstaffcode.Focus();
                return;

            }

            int staffcode = int.Parse(txttaxstaffcode.Value);

            var getstaffid = (from t in Db.tblEmployees.Where(x => x.CompanyID == comid && x.BursaryID == staffcode)
                              select new EmployeeData
                              {
                                  StaffID = t.StaffID,
                                  StaffType = t.StaffType,
                                  SalaryGroup = t.SalaryGroup,
                                  GradeLevel = t.GradeLevel,
                                  Step = t.Step,
                                  StaffStatus = t.StaffStatus,


                              }).ToArray();





            string staffid = getstaffid[0].StaffID;
            string sttype = getstaffid[0].StaffType;
        string slygroup = getstaffid[0].SalaryGroup;
        string ststatus = getstaffid[0].StaffStatus;
        int gl = getstaffid[0].GradeLevel;
        int step = getstaffid[0].Step;



        
          
            decimal gross;
            decimal basicpay = 0;
            decimal totalallow = 0;
            decimal totalallowscale = 0;
            decimal annualgross;
            decimal completeallow = 0;

            var Allowchecks = Db.tblAllowanceScaleFlat.Where(x =>x.StaffType == sttype && x.SalaryGroup== slygroup && x.GradeLevel == gl && x.Step == step && x.CompanyID == comid);

            int Allownoofvalue = Allowchecks.Count();

            for (int i = 0; i < Allownoofvalue; i++)
            {

                var getvalues = (from t in Db.tblAllowanceScaleFlat.Where(x => x.StaffType == sttype && x.SalaryGroup == slygroup && x.GradeLevel == gl && x.Step == step && x.CompanyID == comid)
                                 select new AllowanceScaleFlatList
                                 {
                                     BasicPay = t.BasicPay,
                                     Amount = t.Amount,

                                 }).ToArray();

                string basic = getvalues[i].BasicPay;
                string allamount = getvalues[i].Amount;


                string pay = basic.Replace(",", "");

                basicpay = decimal.Parse(pay);

                string alamt = allamount.Replace(",", "");

                decimal allowamt = decimal.Parse(alamt);



                totalallowscale = totalallowscale + allowamt;

            }

           var checks = Db.tblSalaryAllowance.Where(x => (x.StaffID == staffid  || x.StaffCode== staffcode) && x.CompanyID == comid);

            int noofvalue = checks.Count();

            if (noofvalue == 0)
            {

                completeallow = totalallowscale + 0;

            }

            else {       

            for (int i = 0; i < noofvalue; i++)
            {

                var getvalues = (from t in Db.tblSalaryAllowance.Where(x => x.CompanyID == comid && (x.StaffID == staffid || x.StaffCode == staffcode))
                                 select new SalaryAllowanceList
                                 {
                                     BasicPay = t.BasicPay,
                                     AllowanceAmount = t.AllowanceAmount,

                                 }).ToArray();

                string basic = getvalues[i].BasicPay;
                string allamount = getvalues[i].AllowanceAmount;


                string pay = basic.Replace(",", "");

                basicpay = decimal.Parse(pay);

                string alamt = allamount.Replace(",", "");

                decimal allowamt = decimal.Parse(alamt);



                totalallow = totalallow + allowamt;





            }

            }

            completeallow = totalallowscale + totalallow;
            gross = (basicpay + completeallow);
            annualgross = gross * 12;

            string newgetgross = gross.ToString("#,##0.00");
            string newannualgetgross = annualgross.ToString("#,##0.00");

            txtgross.Value = newgetgross;
            txtannualgross.Value = newannualgetgross;

            btnGetAnnGross.Enabled = false;
            btnGetAnnGross.Style.Add("background-color", "red");
            btnGetAnnGross.ForeColor = System.Drawing.Color.White;


            taball = "0";
            selected_tab.Value = taball;

        }

        protected void btnCalcTax_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("TaxCalculator_and_NetPay.aspx");
            }

            int staffcode = int.Parse(txttaxstaffcode.Value);

            var getstaffid = (from t in Db.tblEmployees.Where(x => x.CompanyID == comid && x.BursaryID == staffcode)
                              select new EmployeeData
                              {
                                  StaffID = t.StaffID,

                              }).ToArray();

            string staffid = getstaffid[0].StaffID;


          

            string  anngross = txtannualgross.Value;

            string anngrosspay = anngross.Replace(",", "");

            decimal Annualgrosspay;


            Annualgrosspay = decimal.Parse(anngrosspay);

           // // Get pension perannum from tblPensionAmount

            var getvalues = (from t in Db.tblPensionAmount.Where(x => x.CompanyID == comid && (x.StaffID == staffid || x.StaffCode==staffcode))
                             select new PensionAmountList
                             {
                                 AnnualPensionAmt = t.AnnualPensionAmt,

                               

                             }).ToArray();

            string annpsion = getvalues[0].AnnualPensionAmt;
            string annupension = annpsion.Replace(",", "");

            decimal annualpensionamt;

            annualpensionamt = decimal.Parse(annupension);

            // // Get taxrelief parameters from tblTaxRelief

            var gettaxrelief = (from t in Db.tblTaxRelief.Where(x => x.CompanyID == comid)
                             select new TaxReliefList
                             {
                                 NHF = t.NHF,
                                 NHIS = t.NHIS,
                                 NSITF = t.NSITF,

                             }).ToArray();

            string getnhf = gettaxrelief[0].NHF;
            string getnhis = gettaxrelief[0].NHIS;
            string getnsitf = gettaxrelief[0].NSITF;

            // // Get basicpay  from tblSalaryAllowance

            var getbasicpay = (from t in Db.tblSalaryAllowance.Where(x => x.CompanyID == comid && x.StaffID == staffid)
                                select new SalaryAllowanceList
                                {
                                    BasicPay = t.BasicPay,
                                    
                                }).ToArray();

            string bpay = getbasicpay[0].BasicPay;
            string baspay = bpay.Replace(",", "");

            decimal basicpy;

            basicpy = decimal.Parse(baspay);

            decimal annualbasic;

            annualbasic = basicpy * 12;


            decimal nhf, nhis, nsitf;
            decimal nhfcalc;
            

            nhfcalc = Convert.ToDecimal(2.5);

            string taxreliefvalue = "True";

            // // Calculate taxrelief parameters

            if (getnhf == taxreliefvalue)
            {
                nhf =( (nhfcalc/100) * annualbasic) ;

            }

            else
            {
                nhf = 0;
            }

            if (getnhis == taxreliefvalue)
            {
                nhis = ((5/100) * annualbasic);

            }

            else
            {
                nhis = 0;
            }



            if (getnsitf == taxreliefvalue)
            {
                nsitf = ((1/100) * annualbasic);

            }

            else
            {
                nsitf = 0;
            }

            // // Calculate Consolidated Relief Allowance (CRA) 

            decimal cra;

            if (Annualgrosspay >= 300000)
            {
                cra = 200000 + ((20 * Annualgrosspay) / 100);
            }

            else
            {
                cra = (1/100) + ((20 * Annualgrosspay) / 100);
            }

            decimal taxrelief;

            taxrelief = (cra + annualpensionamt + nhf + nhis + nsitf);

            decimal taxableincome;

            taxableincome = (Annualgrosspay - taxrelief);

            decimal Taxamount1, Taxamount2, Taxamount3, Taxamount4, Taxamount5, Taxamount6;

            Taxamount1 =0; Taxamount2 = 0; Taxamount3 =0; Taxamount4 =0; Taxamount5=0; Taxamount6 = 0;

            decimal balance;
            decimal totaltaxperannum;
            decimal monthlytax;
            ///// First 300,000

            if (taxableincome >= 300000)
            {
                Taxamount1 = 21000;
                balance = (taxableincome - 300000);
            }

            else
            {
                balance = (taxableincome * 7)/100;
                Taxamount1 = balance;
                goto TaxCalculation;
            }

            ///// Next 300,000

            if (balance >= 300000)
            {
                Taxamount2 = 33000;
                balance = (balance - 300000);
            }

            else
            {
                balance = (balance * 11) / 100;
                Taxamount2 = balance;
                goto TaxCalculation;
            }

            ///// First 500,000

            if (balance >= 500000)
            {
                Taxamount3 = 75000;
                balance = (balance - 500000);
            }

            else
            {
                balance = (balance * 15) / 100;
                Taxamount3 = balance;
                goto TaxCalculation;
            }

            ///// Next 500,000

            if (balance >= 500000)
            {
                Taxamount4 = 95000;
                balance = (balance - 500000);
            }

            else
            {
                balance = (balance * 19) / 100;
                Taxamount4 = balance;
                goto TaxCalculation;
            }


            ///// Next 1,600,000

            if (balance >= 1600000)
            {
                Taxamount5 = 336000;
                balance = (balance - 1600000);

            }

            else
            {
                balance = (balance * 21) / 100;
                Taxamount5 = balance;
                goto TaxCalculation;
            }

            ///// Above 3,200,000

            if (balance > 3200000)
            {
               
                balance = (balance - 3200000);

                Taxamount6 = (balance * 24)/100;
            }

            else
            {
                balance = (balance * 24) / 100;
                Taxamount6 = balance;
                goto TaxCalculation;
            }

            TaxCalculation:
            totaltaxperannum = (Taxamount1 + Taxamount2 + Taxamount3 + Taxamount4 + Taxamount5 + Taxamount6);

            monthlytax = (totaltaxperannum / 12);

            string annualtax = totaltaxperannum.ToString("#,##0.00"); 
            string monthtax = monthlytax.ToString("#,##0.00");

            txtannualtax.Value = annualtax;

            txtmonthlytax.Value = monthtax;
         ///   // btnCalcTax_Click;
            btnCalcTax.Enabled = false;
            btnCalcTax.Style.Add("background-color", "red");
            btnCalcTax.ForeColor = System.Drawing.Color.White;
            taball = "0";
            selected_tab.Value = taball;
        }

        protected void btnSaveTax_Click(object sender, EventArgs e)
        {
            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("TaxCalculator_and_NetPay.aspx");
            }

            try
            {


                int staffcode = int.Parse(txttaxstaffcode.Value);

                var getstaffid = (from t in Db.tblEmployees.Where(x => x.CompanyID == comid && x.BursaryID == staffcode)
                                  select new EmployeeData
                                  {
                                      StaffID = t.StaffID,

                                  }).ToArray();

                string staffid = getstaffid[0].StaffID;



                var savetax = Db.tblTax.Where(x => (x.StaffID == staffid || x.StaffCode ==staffcode)  && x.CompanyID == comid).FirstOrDefault();

            if (savetax == null)
            {
                var newsavetax = new tblTax();

                newsavetax.CompanyID = comid;
                newsavetax.StaffID = staffid;
                newsavetax.GrossPay = txtgross.Value;
                newsavetax.AnnualGrossIncome = txtannualgross.Value;
                newsavetax.MonthlyTax = txtmonthlytax.Value;
                newsavetax.YearlyTax = txtannualtax.Value;
                    newsavetax.StaffCode = staffcode;


                Db.tblTax.Add(newsavetax);
                Db.SaveChanges();

                ShowMessage("Successful");
                txtgross.Value = "";
                txtannualgross.Value = "";
                 txtmonthlytax.Value = "";
                txtannualtax.Value = "";
                txttaxstaffcode.Value = "";
                    taball = "0";
                    selected_tab.Value = taball;

                }
            else
            {
                savetax.CompanyID = comid;
                savetax.StaffID = staffid;
                savetax.GrossPay = txtgross.Value;
                savetax.AnnualGrossIncome = txtannualgross.Value;
                savetax.MonthlyTax = txtmonthlytax.Value;
                savetax.YearlyTax = txtannualtax.Value;
                savetax.StaffCode = staffcode;
                    Db.Entry(savetax).State = System.Data.Entity.EntityState.Modified;
                Db.SaveChanges();

                ShowMessage("Updated Successfully");
                txtgross.Value = "";
                txtannualgross.Value = "";
                txtmonthlytax.Value = "";
                txtannualtax.Value = "";
                    txttaxstaffcode.Value = "";
                    taball = "0";
                    selected_tab.Value = taball;
                }

                btnGetAnnGross.Enabled = true;
                btnGetAnnGross.Style.Add("background-color", "blue");
                btnGetAnnGross.ForeColor = System.Drawing.Color.White;

                btnCalcTax.Enabled = true;
                btnCalcTax.Style.Add("background-color", "blue");
                btnCalcTax.ForeColor = System.Drawing.Color.White;
                taball = "0";
                selected_tab.Value = taball;
            }

            catch (Exception E)
            {
                ShowMessage(E.Message);
            }

           


        }

        private void ShowMessage(string Message)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

        }

        protected void btnGetValue_Click(object sender, EventArgs e)
        {

        }

        protected void btnCalcNet_Click(object sender, EventArgs e)
        {


            if(txtnetstaffcode.Value == "")
            {
                ShowMessage("Enter Staff Code/Bursary Number");
                txtnetstaffcode.Focus();
                return;
            }


            int staffcode = int.Parse(txtnetstaffcode.Value);

            var getstaffid = (from t in Db.tblEmployees.Where(x => x.CompanyID == comid && x.BursaryID == staffcode)
                              select new EmployeeData
                              {
                                  StaffID = t.StaffID,

                              }).ToArray();

            string staffid = getstaffid[0].StaffID;
            decimal gross;
           
            decimal totaldeduct = 0;
            decimal taxvalue = 0;
            decimal pensionvalue = 0;
            decimal alldeduct;
            decimal alltotaldeduct;




            var getgrosspay = (from t in Db.tblTax.Where(x => (x.StaffID == staffid||x.StaffCode==staffcode) && x.CompanyID == comid)
                               select new TaxList
                               {
                                   GrossPay = t.GrossPay,
                                   MonthlyTax = t.MonthlyTax,

                               }).ToArray();

            string grosspay = getgrosspay[0].GrossPay;
            string monthlytax = getgrosspay[0].MonthlyTax;

            txtgrossnet.Value = grosspay;
            txttaxnet.Value = monthlytax;

            string grspay = grosspay.Replace(",", "");

            gross = decimal.Parse(grspay);

            string mnthtax = monthlytax.Replace(",", "");
            taxvalue = decimal.Parse(mnthtax);


            var getpension = (from t in Db.tblPensionAmount.Where(x => x.StaffID == staffid && x.CompanyID == comid)
                               select new PensionAmountList
                               {
                                   IndividualPenAmt = t.IndividualPenAmt,
                                 
                               

                               }).ToArray();

            string pensionpay = getpension[0].IndividualPenAmt;

            txtpensionnet.Value = pensionpay;

            string penpay = pensionpay.Replace(",", "");

            pensionvalue = decimal.Parse(penpay);


            var checks = Db.tblSalaryDeduction.Where(x => (x.StaffID == staffid || x.StaffCode==staffcode)  && x.CompanyID == comid);

            int noofvalue = checks.Count();


            if (noofvalue == 0)
            {
                totaldeduct = totaldeduct + 0;
            }

            else
            {

            

            for (int i = 0; i < noofvalue; i++)
            {

                var getvalues = (from t in Db.tblSalaryDeduction.Where(x => (x.StaffID == staffid || x.StaffCode == staffcode) && x.CompanyID == comid)
                select new SalaryDeductionList
                                 {
                                     
                                     DeductionAmount = t.DeductionAmount,

                                 }).ToArray();

               
                string allamount = getvalues[i].DeductionAmount;

                
                string alamt = allamount.Replace(",", "");

                decimal deductamt = decimal.Parse(alamt);



                totaldeduct = totaldeduct + deductamt;




                }
            }




            string displaytotaldeduct = totaldeduct.ToString("#,##0.00");

            txtdeductnet.Value = displaytotaldeduct;

            alldeduct = (taxvalue + pensionvalue + totaldeduct);

            alltotaldeduct = (gross - alldeduct);

            string comtotdeduct = alltotaldeduct.ToString("#,##0.00");
            txtnetpay.Value = comtotdeduct;



          
            btnCalcNet.Enabled = false;
            btnCalcNet.Style.Add("background-color", "red");
            btnCalcNet.ForeColor = System.Drawing.Color.White;
            taball = "1";
            selected_tab.Value = taball;

        }

        protected void btnSaveNetPay_Click(object sender, EventArgs e)
        {
            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("TaxCalculator_and_NetPay.aspx");
            }




            try
            {


                int staffcode = int.Parse(txtnetstaffcode.Value);

                var getstaffid = (from t in Db.tblEmployees.Where(x => x.CompanyID == comid && x.BursaryID == staffcode)
                                  select new EmployeeData
                                  {
                                      StaffID = t.StaffID,

                                  }).ToArray();

                string staffid = getstaffid[0].StaffID;


            

                var savetax = Db.tblNetPay.Where(x => (x.StaffID == staffid || x.StaffCode == staffcode)  && x.CompanyID == comid).FirstOrDefault();

                if (savetax == null)
                {
                    var newsavetax = new tblNetPay();

                    newsavetax.CompanyID = comid;
                    newsavetax.StaffID = staffid;
                    newsavetax.StaffCode = staffcode;
                    newsavetax.GrossPay = txtgrossnet.Value;
                    newsavetax.NetPay = txtnetpay.Value;
                    newsavetax.Tax = txttaxnet.Value;
                    newsavetax.Pension = txtpensionnet.Value;
                    newsavetax.Deductions = txtdeductnet.Value;

                    Db.tblNetPay.Add(newsavetax);
                    Db.SaveChanges();

                    ShowMessage("Successful");
                    txtgrossnet.Value ="";
                    txtnetpay.Value = "";
                    txttaxnet.Value = "";
                   txtpensionnet.Value = "";
                    txtdeductnet.Value = "";
                    txtnetstaffcode.Value = "";
                    taball = "1";
                    selected_tab.Value = taball;

                }
                else
                {
                    savetax.CompanyID = comid;
                    savetax.StaffID = staffid;
                    savetax.StaffCode = staffcode;
                    savetax.GrossPay = txtgrossnet.Value;
                    savetax.NetPay = txtnetpay.Value;
                    savetax.Tax = txttaxnet.Value;
                    savetax.Pension = txtpensionnet.Value;
                    savetax.Deductions = txtdeductnet.Value;


                    Db.Entry(savetax).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();

                    ShowMessage("Updated Successfully");
                    txtgrossnet.Value = "";
                    txtnetpay.Value = "";
                    txttaxnet.Value = "";
                    txtpensionnet.Value = "";
                    txtdeductnet.Value = "";
                    txtnetstaffcode.Value = "";
                    taball = "1";
                    selected_tab.Value = taball;
                }



                btnCalcNet.Enabled = true;
                btnCalcNet.Style.Add("background-color", "blue");
                btnCalcNet.ForeColor = System.Drawing.Color.White;
                taball = "1";
                selected_tab.Value = taball;

            }

            catch (Exception E)
            {
                ShowMessage(E.Message);
            }




        }
    }
}