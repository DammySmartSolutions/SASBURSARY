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
    public partial class CaptureSalary : System.Web.UI.Page
    {

        int comid;
        string taball;
        Models.PayrollEntities Db = new Models.PayrollEntities();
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
                    LoadAllowances();
                    LoadDeductions();
                    LoadOtherDeductions();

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


           



          

           


        }

        private void LoadOtherDeductions()
        {
            var allow = (from s in Db.tblDeduction.Where(x => x.CompanyID == comid)
                         select new { s.DeductionName, s.DeductionID }).ToList();


            ddlotherdeduct.DataTextField = "DeductionName";
            ddlotherdeduct.DataValueField = "DeductionID";
            ddlotherdeduct.DataSource = allow;
            ddlotherdeduct.DataBind();
            ddlotherdeduct.Items.Insert(0, "Select Deduction Name");
        }

        private void LoadDeductions()
        {
            var allow = (from s in Db.tblDeduction.Where(x => x.CompanyID == comid)
                         select new { s.DeductionName, s.DeductionID }).ToList();


            ddldeduct.DataTextField = "DeductionName";
            ddldeduct.DataValueField = "DeductionID";
            ddldeduct.DataSource = allow;
            ddldeduct.DataBind();
            ddldeduct.Items.Insert(0, "Select Deduction Name");


        }

        private void LoadAllowances()
        {
            var allow = (from s in Db.tblAllowances.Where(x => x.CompanyID == comid)
                         select new { s.AllowanceName, s.AllowanceID }).ToList();


            ddlallowname.DataTextField = "AllowanceName";
            ddlallowname.DataValueField = "AllowanceID";
            ddlallowname.DataSource = allow;
            ddlallowname.DataBind();
            ddlallowname.Items.Insert(0, "Select Allowance Name");

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }




        protected void ddlallowname_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            //{

            //    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            //}

            //else
            //{

            //    Response.Redirect("CaptureSalary.aspx");
            //}

       //////     try {
       //////     int staffcode = int.Parse(txtstaffcode.Value);

       //////     var getstaffid= (from t in Db.tblEmployees.Where(x => x.CompanyID == comid && x.BursaryID == staffcode)
       //////                       select new EmployeeData 
       //////                       {
       //////                           StaffID   = t.StaffID,

       //////                       }).ToArray();

       //////     string  staffid = getstaffid[0].StaffID;
            


       //////     var getdetail = (from t in Db.tblEmployees.Where(t => t.StaffID  == staffid && t.CompanyID == comid  && t.BursaryID == staffcode)
       //////                   select new EmployeeData 
       //////                   {

       //////                       StaffType = t.StaffType,
       //////                       SalaryGroup = t.SalaryGroup,
       //////                       GradeLevel = t.GradeLevel,
       //////                       Step = t.Step,
       //////                    //   StaffStatus = t.StaffStatus,
                             
       //////                   }).ToArray();

       //////     string sttype = getdetail[0].StaffType;
       //////     string slygroup = getdetail[0].SalaryGroup;
       ////////     string ststatus = getdetail[0].StaffStatus;
       //////     int gl = getdetail[0].GradeLevel ;
       //////     int step = getdetail[0].Step;

       //////     string allowname = ddlallowname.SelectedItem.Text;

           



       //////     var getpaytype = (from t in Db.tblPaymentType.Where(x => x.CompanyID == comid)
       //////                       select new PaymentTypeName
       //////                       {
       //////                           PaymentType = t.PaymentType,

       //////                       }).ToArray();

       //////     string paytype = getpaytype[0].PaymentType;

       //////     string name = "Percentage";


       //////     if (paytype == name)
       //////     {

       //////         var getamount = (from t in Db.tblAllowanceScale.Where(t => t.CompanyID == comid && t.GradeLevel == gl && t.Step== step && t.SalaryGroup== slygroup && t.StaffType == sttype && t.Allowance == allowname)
       //////                          select new AllowanceScaleList
       //////                          {
       //////                              Amount = t.Amount,
                                    

       //////                          }).ToArray();
                
               
               
       //////             string allamount = getamount[0].Amount;
       //////             txtamount.Value = allamount.Replace(",", "");
         

               

       //////     }


       //////     else
       //////     {
       //////         var getamount = (from t in Db.tblAllowanceScaleFlat.Where(t => t.CompanyID == comid && t.GradeLevel == gl && t.Step == step && t.SalaryGroup == slygroup && t.StaffType == sttype && t.Allowance == allowname)
       //////                          select new AllowanceScaleFlatList
       //////                          {
       //////                              Amount = t.Amount,


       //////                          }).ToArray();

       //////             //if (getamount[0].Amount!=null)
       //////             //{


       //////             //}
              
       //////             string allamount = getamount[0].Amount;
       //////             txtamount.Value = allamount.Replace(",", "");
                







       //////     }
       //////         taball = "0";
       //////         selected_tab.Value = taball;


       //////     }


       //////     catch (Exception ex)
       //////     {
       //////         ShowMessage(ex.Message);

       //////     }




        }

        protected void btnAllowance_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("CaptureSalary.aspx");
            }



            if (txtamount.Value == "")
            {

                ShowMessage("Enter Value");
                txtamount.Focus();
                return;
            }


            if (txtstaffcode.Value == "")
            {

                ShowMessage("Enter Staff Code/Bursary Number");
                txtstaffcode.Focus();
                return;
            }

            int staffcode = int.Parse(txtstaffcode.Value);

            //var getstaffid = (from t in Db.tblEmployees.Where(x => x.CompanyID == comid && x.BursaryID == staffcode)
            //                  select new EmployeeData
            //                  {
            //                      StaffID = t.StaffID,

            //                  }).ToArray();

         //   string staffid = getstaffid[0].StaffID;

            


            var getdetail = (from t in Db.tblEmployees.Where(t =>  t.CompanyID == comid && t.BursaryID == staffcode)
                             select new EmployeeData
                             {
                                 StaffID = t.StaffID,
                                 StaffType = t.StaffType,
                                 SalaryGroup = t.SalaryGroup,
                                 GradeLevel = t.GradeLevel,
                                 Step = t.Step,
                               StaffStatus = t.StaffStatus,

                             }).ToArray();

            string staffid = getdetail[0].StaffID;

            string sttype = getdetail[0].StaffType;
            string slygroup = getdetail[0].SalaryGroup;
           string ststatus = getdetail[0].StaffStatus;
            int gl = getdetail[0].GradeLevel;
            int step = getdetail[0].Step;

            string allowname = ddlallowname.SelectedItem.Text;


            var getbasic = (from t in Db.tblSalaryScale.Where(t =>  t.CompanyID == comid && t.GradeLevel == gl && t.Step== step && t.SalaryGroup == slygroup && t.StaffType== sttype)
                             select new SalaryScaleList
                             {
                                 BasicPay = t.BasicPay,
                                

                             }).ToArray();

            string basicp = getbasic[0].BasicPay;



            decimal allamt = Decimal.Parse(txtamount.Value);
            string Amtforallow = allamt.ToString("#,##0.00");


            string staffno = "0";
            if (!string.IsNullOrEmpty(Staffid.Value))
            {
                staffno = (Staffid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }


            int Burid = 0;
            if (!string.IsNullOrEmpty(Bursaryid.Value))
            {
                Burid = int.Parse(Bursaryid.Value);
            }

            int allowid = 0;
            if (!string.IsNullOrEmpty(allowanceid.Value))
            {
                allowid = int.Parse(allowanceid.Value);
            }

           




         


            var allowscale = Db.tblSalaryAllowance.Where(x => x.CompanyID == comid && x.StaffCode == staffcode && x.AllowanceName == ddlallowname.SelectedItem.Text).FirstOrDefault();



            try
            {
                if (allowscale == null)
                {
                    var Newsalaryscale = new tblSalaryAllowance();


                    Newsalaryscale.StaffID = staffid;
                    Newsalaryscale.StaffCode = staffcode;
                    Newsalaryscale.CompanyID = comid;
                    Newsalaryscale.StaffType = sttype;
                    Newsalaryscale.StaffStatus = ststatus;
                    Newsalaryscale.SalaryGroup = slygroup;
                    Newsalaryscale.GradeLevel = gl;
                    Newsalaryscale.Step = step;
                    Newsalaryscale.BasicPay = basicp;
                    Newsalaryscale.AllowanceName = allowname;
                    Newsalaryscale.AllowanceAmount = Amtforallow;
                    
                    Db.tblSalaryAllowance.Add(Newsalaryscale);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtamount.Value = "";
                   
                  
                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    allowanceid.Value = "0";
                    LoadAllowances();

                }
                else
                {


                    allowscale.StaffID = staffid;
                    allowscale.StaffCode = staffcode;
                    allowscale.CompanyID = comid;
                    allowscale.StaffType = sttype;
                    allowscale.StaffStatus = ststatus;
                    allowscale.SalaryGroup = slygroup;
                    allowscale.GradeLevel = gl;
                    allowscale.Step = step;
                    allowscale.BasicPay = basicp;
                    allowscale.AllowanceName = ddlallowname.SelectedItem.Text;
                    decimal aamt = Decimal.Parse(txtamount.Value);
                    string Amforallow = aamt.ToString("#,##0.00");

                    allowscale.AllowanceAmount = Amforallow;

                    Db.Entry(allowscale).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtamount.Value = "";


                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    allowanceid.Value = "0";
                    LoadAllowances();


                }
                 taball = "0";
                selected_tab.Value =  taball;

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }



        }

        private void ShowMessage(string Message)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

        }

        protected void btnGetAnnGross_Click(object sender, EventArgs e)
        {
            //if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            //{

            //    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            //}

            //else
            //{

            //    Response.Redirect("CaptureSalary.aspx");
            //}


            //string staffno = "0";
            //if (!string.IsNullOrEmpty(txttaxstaffid.Value))
            //{
            //    staffno = (txttaxstaffid.Value);
            //}

            //int Instid = 0;
            //if (!string.IsNullOrEmpty(companyid.Value))
            //{
            //    Instid = int.Parse(companyid.Value);
            //}


            ////int Burid = 0;
            ////if (!string.IsNullOrEmpty(Bursaryid.Value))
            ////{
            ////    Burid = int.Parse(Bursaryid.Value);
            ////}

            //int taxcalcid = 0;
            //if (!string.IsNullOrEmpty(taxformid.Value))
            //{
            //    taxcalcid = int.Parse(taxformid.Value);
            //}



          
        }

        protected void btnCalcTax_Click(object sender, EventArgs e)
        {

        }

        protected void btnSaveTax_Click(object sender, EventArgs e)
        {

        }

        protected void ddldeduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
              ////  int staffcode  = int.Parse(txtdeductstaffcode.Value);

              ////  var getstaffcode = (from t in Db.tblEmployees.Where(x => x.CompanyID == comid && x.BursaryID == staffcode)
              ////                      select new EmployeeData
              ////                      {
              ////                          StaffID = t.StaffID,

              ////                      }).ToArray();

              ////  string staffid = getstaffcode[0].StaffID;



              ////  var getdetail = (from t in Db.tblEmployees.Where(t => t.StaffID == staffid && t.CompanyID == comid && t.BursaryID == staffcode)
              ////                   select new EmployeeData
              ////                   {

              ////                       StaffType = t.StaffType,
              ////                       SalaryGroup = t.SalaryGroup,
              ////                       GradeLevel = t.GradeLevel,
              ////                       Step = t.Step,
              ////                  //     StaffStatus = t.StaffStatus,

              ////                   }).ToArray();

              ////  string sttype = getdetail[0].StaffType;
              ////  string slygroup = getdetail[0].SalaryGroup;
              //////  string ststatus = getdetail[0].StaffStatus;
              ////  int gl = getdetail[0].GradeLevel;
              ////  int step = getdetail[0].Step;

                string deductname = ddldeduct.SelectedItem.Text;
                





                var getpaytype = (from t in Db.tblPaymentType.Where(x => x.CompanyID == comid)
                                  select new PaymentTypeName
                                  {
                                      PaymentType = t.PaymentType,

                                  }).ToArray();

                string paytype = getpaytype[0].PaymentType;

                string name = "Percentage";

                string allamount = "0,";


                if (paytype == name)
                {

                    var getamount = (from t in Db.tblDeductionScale.Where(t => t.CompanyID == comid &&  t.Deduction == deductname)
                                     select new DeductionScaleList
                                     {
                                         Amount = t.Amount,


                                     }).ToArray();

                  
                  
                    
                     allamount = getamount[0].Amount;
                    txtdeductamt.Value = allamount.Replace(",", "");
                    




                }


                else
                {
                    var getamount = (from t in Db.tblDeductionScaleFlat.Where(t => t.CompanyID == comid &&  t.Deduction == deductname)
                                     select new DeductionScaleFlatList
                                     {
                                         Amount = t.Amount,


                                     }).ToArray();




                    allamount = getamount[0].Amount;
                    txtdeductamt.Value = allamount.Replace(",", "");








                }

                taball = "1";
                selected_tab.Value = taball;

            }


            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }


        }

        protected void btnDeduction_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("CaptureSalary.aspx");
            }


            if (txtdeductstaffcode.Value == "")
            {

                ShowMessage("Enter Staff Code/Bursary Number");
                txtdeductstaffcode.Focus();
                taball = "1";
                selected_tab.Value = taball;
                return;
               
            }

            int staffcode = int.Parse(txtdeductstaffcode.Value);

            var getstaffcode = (from t in Db.tblEmployees.Where(x => x.CompanyID == comid && x.BursaryID == staffcode)
                                select new EmployeeData
                                {
                                    StaffID = t.StaffID,

                                }).ToArray();

            string staffid = getstaffcode[0].StaffID;



            var getdetail = (from t in Db.tblEmployees.Where(t => t.StaffID == staffid && t.CompanyID == comid && t.BursaryID == staffcode)
                             select new EmployeeData
                             {

                                 StaffType = t.StaffType,
                                 SalaryGroup = t.SalaryGroup,
                                 GradeLevel = t.GradeLevel,
                                 Step = t.Step,
                                 StaffStatus = t.StaffStatus,

                             }).ToArray();

            string sttype = getdetail[0].StaffType;
            string slygroup = getdetail[0].SalaryGroup;
            string ststatus = getdetail[0].StaffStatus;
            int gl = getdetail[0].GradeLevel;
            int step = getdetail[0].Step;

            string deductname = ddldeduct.SelectedItem.Text;


            var getbasic = (from t in Db.tblSalaryScale.Where(t => t.CompanyID == comid && t.GradeLevel == gl && t.Step == step && t.SalaryGroup == slygroup && t.StaffType == sttype)
                            select new SalaryScaleList
                            {
                                BasicPay = t.BasicPay,


                            }).ToArray();

            string basicp = getbasic[0].BasicPay;



            decimal allamt = Decimal.Parse(txtdeductamt.Value);
            string Amtforallow = allamt.ToString("#,##0.00");


            string staffno = "0";
            if (!string.IsNullOrEmpty(Staffid.Value))
            {
                staffno = (Staffid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }


            int Burid = 0;
            if (!string.IsNullOrEmpty(Bursaryid.Value))
            {
                Burid = int.Parse(Bursaryid.Value);
            }

            int allowid = 0;
            if (!string.IsNullOrEmpty(deductionid.Value))
            {
                allowid = int.Parse(deductionid.Value);
            }

            

            var allowscale = Db.tblSalaryDeduction.Where(x => x.CompanyID == comid && x.StaffCode== staffcode && x.DeductionName==ddldeduct.SelectedItem.Text).FirstOrDefault();



            try
            {
                if (allowscale == null)
                {
                    var Newsalaryscale = new tblSalaryDeduction ();


                    Newsalaryscale.StaffID = staffid;
                    Newsalaryscale.StaffCode = staffcode;
                    Newsalaryscale.CompanyID = comid;
                    Newsalaryscale.StaffType = sttype;
                    Newsalaryscale.StaffStatus = ststatus;
                    Newsalaryscale.SalaryGroup = slygroup;
                    Newsalaryscale.GradeLevel = gl;
                    Newsalaryscale.Step = step;
                    Newsalaryscale.BasicPay = basicp;
                    Newsalaryscale.DeductionName = deductname;
                    Newsalaryscale.DeductionAmount = Amtforallow;

                    Db.tblSalaryDeduction.Add(Newsalaryscale);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtdeductamt.Value = "";


                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    deductionid.Value = "0";
                    LoadAllowances();
                    LoadDeductions();

                }
                else
                {


                    allowscale.StaffID = staffid;
                    allowscale.StaffCode = staffcode;
                    allowscale.CompanyID = comid;
                    allowscale.StaffType = sttype;
                    allowscale.StaffStatus = ststatus;
                    allowscale.SalaryGroup = slygroup;
                    allowscale.GradeLevel = gl;
                    allowscale.Step = step;
                    allowscale.BasicPay = basicp;
                    allowscale.DeductionName = ddldeduct.SelectedItem.Text;
                    decimal aamt = Decimal.Parse(txtdeductamt.Value);
                    string Amforallow = aamt.ToString("#,##0.00");

                    allowscale.DeductionAmount = Amforallow;

                    Db.Entry(allowscale).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtdeductamt.Value = "";
                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    deductionid.Value = "0";
                    LoadAllowances();
                    LoadDeductions();

                }
                taball = "1";
                selected_tab.Value = taball;

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }


        }

        protected void btnGetValue_Click(object sender, EventArgs e)
        {

        }

        protected void btnCalcNet_Click(object sender, EventArgs e)
        {

        }

        protected void btnSaveNetPay_Click(object sender, EventArgs e)
        {

        }

        protected void BtnOtherDeduct_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("CaptureSalary.aspx");
            }


            if (txtotherdeductstaffcode.Value == "")
            {

                ShowMessage("Enter Staff Code/Bursary Number");
                txtotherdeductstaffcode.Focus();
                taball = "2";
                selected_tab.Value = taball;
                return;

            }

            

            if (txtotherdeductamt.Value == "")
            {

                ShowMessage("Enter Value");
                txtotherdeductamt.Focus();
                taball = "2";
                selected_tab.Value = taball;
                return;

            }
            int staffcode = int.Parse(txtotherdeductstaffcode.Value);

            var getstaffcode = (from t in Db.tblEmployees.Where(x => x.CompanyID == comid && x.BursaryID == staffcode)
                                select new EmployeeData
                                {
                                    StaffID = t.StaffID,

                                }).ToArray();

            string staffid = getstaffcode[0].StaffID;



            var getdetail = (from t in Db.tblEmployees.Where(t => t.StaffID == staffid && t.CompanyID == comid && t.BursaryID == staffcode)
                             select new EmployeeData
                             {

                                 StaffType = t.StaffType,
                                 SalaryGroup = t.SalaryGroup,
                                 GradeLevel = t.GradeLevel,
                                 Step = t.Step,
                                 StaffStatus = t.StaffStatus,

                             }).ToArray();

            string sttype = getdetail[0].StaffType;
            string slygroup = getdetail[0].SalaryGroup;
            string ststatus = getdetail[0].StaffStatus;
            int gl = getdetail[0].GradeLevel;
            int step = getdetail[0].Step;

            string deductname = ddlotherdeduct.SelectedItem.Text;


            var getbasic = (from t in Db.tblSalaryScale.Where(t => t.CompanyID == comid && t.GradeLevel == gl && t.Step == step && t.SalaryGroup == slygroup && t.StaffType == sttype)
                            select new SalaryScaleList
                            {
                                BasicPay = t.BasicPay,


                            }).ToArray();

            string basicp = getbasic[0].BasicPay;



            decimal allamt = Decimal.Parse(txtotherdeductamt.Value);
            string Amtforallow = allamt.ToString("#,##0.00");


            string staffno = "0";
            if (!string.IsNullOrEmpty(Staffid.Value))
            {
                staffno = (Staffid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }


            int Burid = 0;
            if (!string.IsNullOrEmpty(Bursaryid.Value))
            {
                Burid = int.Parse(Bursaryid.Value);
            }

            int allowid = 0;
            if (!string.IsNullOrEmpty(OtherDeductID.Value))
            {
                allowid = int.Parse(OtherDeductID.Value);
            }



            var allowscale = Db.tblSalaryDeduction.Where(x => x.CompanyID == comid && x.StaffCode == staffcode && x.DeductionName == ddlotherdeduct.SelectedItem.Text).FirstOrDefault();



            try
            {
                if (allowscale == null)
                {
                    var Newsalaryscale = new tblSalaryDeduction();


                    Newsalaryscale.StaffID = staffid;
                    Newsalaryscale.StaffCode = staffcode;
                    Newsalaryscale.CompanyID = comid;
                    Newsalaryscale.StaffType = sttype;
                    Newsalaryscale.StaffStatus = ststatus;
                    Newsalaryscale.SalaryGroup = slygroup;
                    Newsalaryscale.GradeLevel = gl;
                    Newsalaryscale.Step = step;
                    Newsalaryscale.BasicPay = basicp;
                    Newsalaryscale.DeductionName = deductname;
                    Newsalaryscale.DeductionAmount = Amtforallow;

                    Db.tblSalaryDeduction.Add(Newsalaryscale);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                  
                    txtotherdeductamt.Value = "";

                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    deductionid.Value = "0";
                    LoadAllowances();
                    LoadDeductions();
                    LoadOtherDeductions();

                }
                else
                {


                    allowscale.StaffID = staffid;
                    allowscale.StaffCode = staffcode;
                    allowscale.CompanyID = comid;
                    allowscale.StaffType = sttype;
                    allowscale.StaffStatus = ststatus;
                    allowscale.SalaryGroup = slygroup;
                    allowscale.GradeLevel = gl;
                    allowscale.Step = step;
                    allowscale.BasicPay = basicp;
                    allowscale.DeductionName = ddlotherdeduct.SelectedItem.Text;
                    decimal aamt = Decimal.Parse(txtotherdeductamt.Value);
                    string Amforallow = aamt.ToString("#,##0.00");

                    allowscale.DeductionAmount = Amforallow;

                    Db.Entry(allowscale).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtotherdeductstaffcode.Value = "";
                    txtotherdeductamt.Value = "";
                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    OtherDeductID.Value = "0";
                    LoadAllowances();
                    LoadDeductions();
                    LoadOtherDeductions();

                }
                taball = "2";
                selected_tab.Value = taball;

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }
        }
    }
}