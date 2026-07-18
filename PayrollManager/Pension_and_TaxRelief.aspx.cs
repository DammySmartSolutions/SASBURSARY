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
    public partial class Pension_and_TaxRelief : System.Web.UI.Page
    {

        string taball;
        int comid;
        Models.PayrollEntities Db = new Models.PayrollEntities();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Companyid"]!= null)
            {
                comid = int.Parse(Session["Companyid"].ToString());

                if (!IsPostBack)
                {
                    LoadSalaryGroup();
                    LoadStaffTypes();
                    LoadGradeLevel();
                    LoadSteps();
                    LoadPensionValues();
                    LoadNHFValues();
                    LoadNHISValues();
                    LoadNSITFValues();

                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());
                }

            //  //  txtemployerpercent.Value = "10";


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

        private void LoadNSITFValues()
        {
            var allow = (from s in Db.tblOptionValue
                         select new { s.OptionID, s.Options }).ToList();


            ddlnsitf.DataTextField = "Options";
            ddlnsitf.DataValueField = "Options";
            ddlnsitf.DataSource = allow;
            ddlnsitf.DataBind();
            ddlnsitf.Items.Insert(0, "Select Option");
        }

        private void LoadNHISValues()
        {
            var allow = (from s in Db.tblOptionValue
                         select new { s.OptionID, s.Options }).ToList();


            ddlnhis.DataTextField = "Options";
            ddlnhis.DataValueField = "Options";
            ddlnhis.DataSource = allow;
            ddlnhis.DataBind();
            ddlnhis.Items.Insert(0, "Select Option");
        }

        private void LoadNHFValues()
        {
            var allow = (from s in Db.tblOptionValue
                         select new { s.OptionID, s.Options }).ToList();


            ddlnhf.DataTextField = "Options";
            ddlnhf.DataValueField = "Options";
            ddlnhf.DataSource = allow;
            ddlnhf.DataBind();
            ddlnhf.Items.Insert(0, "Select Option");
        }

        private void LoadPensionValues()
        {
            var allow = (from s in Db.tblOptionValue
                         select new { s.OptionID, s.Options }).ToList();


            ddlpensionoption.DataTextField = "Options";
            ddlpensionoption.DataValueField = "Options";
            ddlpensionoption.DataSource = allow;
            ddlpensionoption.DataBind();
            ddlpensionoption.Items.Insert(0, "Select Option");
        }

        private void LoadSteps()
        {
            var allow = (from s in Db.tblGradeStep
                         select new { s.GradeLevel, s.Step }).ToList();


            ddlstep.DataTextField = "Step";
            ddlstep.DataValueField = "Step";
            ddlstep.DataSource = allow;
            ddlstep.DataBind();
            ddlstep.Items.Insert(0, "Select Step");
        }

        private void LoadGradeLevel()
        {
            var allow = (from s in Db.tblGradeStep
                         select new { s.GradeLevel, s.Step }).ToList();


            ddlgrade.DataTextField = "GradeLevel";
            ddlgrade.DataValueField = "GradeLevel";
            ddlgrade.DataSource = allow;
            ddlgrade.DataBind();
            ddlgrade.Items.Insert(0, "Select Grade Level");
        }

        private void LoadStaffTypes()
        {

            var allow = (from s in Db.tblStaffTypes.Where(x => x.CompanyID == comid)
                         select new { s.StaffTypeName, s.StaffTypeID }).ToList();


            ddlstafftype.DataTextField = "StaffTypeName";
            ddlstafftype.DataValueField = "StaffTypeID";
            ddlstafftype.DataSource = allow;
            ddlstafftype.DataBind();
            ddlstafftype.Items.Insert(0, "Select Staff Type");

        }

        private void LoadSalaryGroup()
        {
            var allow = (from s in Db.tblSalaryGroup.Where(x => x.CompanyID == comid)
                         select new { s.SalaryGroup, s.SalaryGroupID }).ToList();


            ddlsalarygrp.DataTextField = "SalaryGroup";
            ddlsalarygrp.DataValueField = "SalaryGroupID";
            ddlsalarygrp.DataSource = allow;
            ddlsalarygrp.DataBind();
            ddlsalarygrp.Items.Insert(0, "Select Salary Group");
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }




        protected void ddlsalarygrp_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlstafftype_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlgrade_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlstep_SelectedIndexChanged(object sender, EventArgs e)
        {

            //if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            //{

            //    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            //}

            //else
            //{

            //    Response.Redirect("Pension_and_TaxRelief.aspx");
            //}

            try
            {
                int staffcode = int.Parse(txtstaffcode.Value);

                var getstaffid = (from t in Db.tblEmployees.Where(x => x.CompanyID == comid && x.BursaryID == staffcode)
                                  select new EmployeeData
                                  {
                                      StaffID = t.StaffID,

                                  }).ToArray();

                string staffid = getstaffid[0].StaffID;


                
                string slygrp = ddlsalarygrp.SelectedItem.Text;
                string sttype = ddlstafftype.SelectedItem.Text;
                int gl =int.Parse( ddlgrade.SelectedItem.Text);
                int steps = int.Parse(ddlstep.SelectedItem.Text);



                var getbasic = (from t in Db.tblSalaryScale.Where(x => x.CompanyID == comid && x.SalaryGroup == slygrp && x.StaffType == sttype && x.GradeLevel==gl && x.Step==steps)
                                    select new SalaryScaleList
                                    {
                                        BasicPay = t.BasicPay,

                                    }).ToArray();

                string bpay = getbasic[0].BasicPay;

               string pay = bpay.Replace(",", "");

                decimal  basicpay = decimal.Parse(pay);

                

                var getpaytype = (from t in Db.tblPaymentType.Where(x => x.CompanyID == comid)
                                  select new PaymentTypeName
                                  {
                                      PaymentType = t.PaymentType,

                                  }).ToArray();

                string paytype = getpaytype[0].PaymentType;

                string name = "Percentage";

                
                if (paytype == name)
                {

                    var gethousing = (from t in Db.tblAllowanceScale.Where(t => t.CompanyID == comid && t.GradeLevel == gl && t.Step == steps && t.SalaryGroup == slygrp && t.StaffType == sttype && t.Allowance == "HOUSING")
                                     select new AllowanceScaleList
                                     {
                                         
                                         Amount = t.Amount,


                                     }).ToArray();



                    string allamount = gethousing[0].Amount;
                    string house = allamount.Replace(",", "");

                    decimal  housing = decimal.Parse(house);


                    var gettransport = (from t in Db.tblAllowanceScale.Where(t => t.CompanyID == comid && t.GradeLevel == gl && t.Step == steps && t.SalaryGroup == slygrp && t.StaffType == sttype && t.Allowance == "TRANSPORT")
                                      select new AllowanceScaleList
                                      {

                                          Amount = t.Amount,


                                      }).ToArray();



                    string tranamount = gettransport[0].Amount;
                    string trans = tranamount.Replace(",", "");

                    decimal transport = decimal.Parse(trans);


                     decimal pension = ((basicpay + housing + transport)  * 8)/100;

                      txtemployeepension.Value =Convert.ToString(pension);
                }




                else
                {
                    var gethousing = (from t in Db.tblAllowanceScaleFlat.Where(t => t.CompanyID == comid && t.GradeLevel == gl && t.Step == steps && t.SalaryGroup == slygrp && t.StaffType == sttype && t.Allowance == "HOUSING")
                                      select new AllowanceScaleFlatList
                                      {

                                          Amount = t.Amount,


                                      }).ToArray();



                    string allamount = gethousing[0].Amount;
                    string house = allamount.Replace(",", "");

                    decimal housing = decimal.Parse(house);


                    var gettransport = (from t in Db.tblAllowanceScaleFlat.Where(t => t.CompanyID == comid && t.GradeLevel == gl && t.Step == steps && t.SalaryGroup == slygrp && t.StaffType == sttype && t.Allowance == "TRANSPORT")
                                        select new AllowanceScaleFlatList
                                        {

                                            Amount = t.Amount,


                                        }).ToArray();



                    string tranamount = gettransport[0].Amount;
                    string trans = tranamount.Replace(",", "");

                    decimal transport = decimal.Parse(trans);


                     decimal pension = ((basicpay + housing + transport) * 8) / 100;

                     txtemployeepension.Value = Convert.ToString(pension);





                }


                taball = "0";
                selected_tab.Value = taball;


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

        protected void btnPension_Click(object sender, EventArgs e)
        {
            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("Pension_and_TaxRelief.aspx");
            }


            int pensionsid = 0;

            if (!string.IsNullOrEmpty(pensionformid.Value))
            {
                pensionsid = int.Parse(pensionformid.Value);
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


            if (txtemployerpercent.Value == "") 
              {
                ShowMessage("Enter Employer Percent");

                txtemployerpercent.Focus();
                return;
              } 


            int staffcode = int.Parse(txtstaffcode.Value);

            var getstaffid = (from t in Db.tblEmployees.Where(x => x.CompanyID == comid && x.BursaryID == staffcode)
                              select new EmployeeData
                              {
                                  StaffID = t.StaffID,

                              }).ToArray();

            string staffid = getstaffid[0].StaffID;
          
            string slygrp = ddlsalarygrp.SelectedItem.Text;
            string sttype = ddlstafftype.SelectedItem.Text;
            int gl = int.Parse(ddlgrade.SelectedItem.Text);
            int steps = int.Parse(ddlstep.SelectedItem.Text);
            decimal housing;
            decimal transport;
            decimal basicpay;

            var getbasic = (from t in Db.tblSalaryScale.Where(x => x.CompanyID == comid && x.SalaryGroup == slygrp && x.StaffType == sttype && x.GradeLevel == gl && x.Step == steps)
                            select new SalaryScaleList
                            {
                                BasicPay = t.BasicPay,

                            }).ToArray();

            string bpay = getbasic[0].BasicPay;

            string pay = bpay.Replace(",", "");

             basicpay = decimal.Parse(pay);



            var getpaytype = (from t in Db.tblPaymentType.Where(x => x.CompanyID == comid)
                              select new PaymentTypeName
                              {
                                  PaymentType = t.PaymentType,

                              }).ToArray();

            string paytype = getpaytype[0].PaymentType;

            string name = "Percentage";


            if (paytype == name)
            {

                var gethousing = (from t in Db.tblAllowanceScale.Where(t => t.CompanyID == comid && t.GradeLevel == gl && t.Step == steps && t.SalaryGroup == slygrp && t.StaffType == sttype && t.Allowance == "HOUSING")
                                  select new AllowanceScaleList
                                  {

                                      Amount = t.Amount,


                                  }).ToArray();



                string allamount = gethousing[0].Amount;
                string house = allamount.Replace(",", "");

                housing = decimal.Parse(house);


                var gettransport = (from t in Db.tblAllowanceScale.Where(t => t.CompanyID == comid && t.GradeLevel == gl && t.Step == steps && t.SalaryGroup == slygrp && t.StaffType == sttype && t.Allowance == "TRANSPORT")
                                    select new AllowanceScaleList
                                    {

                                        Amount = t.Amount,


                                    }).ToArray();



                string tranamount = gettransport[0].Amount;
                string trans = tranamount.Replace(",", "");

                transport = decimal.Parse(trans);


                //  decimal pension = ((basicpay + housing + transport) * 8) / 100;

                // txtemployeepension.Value = Convert.ToString(pension);
            }




            else
            {
                var gethousing = (from t in Db.tblAllowanceScaleFlat.Where(t => t.CompanyID == comid && t.GradeLevel == gl && t.Step == steps && t.SalaryGroup == slygrp && t.StaffType == sttype && t.Allowance == "HOUSING")
                                  select new AllowanceScaleFlatList
                                  {

                                      Amount = t.Amount,


                                  }).ToArray();



                string allamount = gethousing[0].Amount;
                string house = allamount.Replace(",", "");

                housing = decimal.Parse(house);


                var gettransport = (from t in Db.tblAllowanceScaleFlat.Where(t => t.CompanyID == comid && t.GradeLevel == gl && t.Step == steps && t.SalaryGroup == slygrp && t.StaffType == sttype && t.Allowance == "TRANSPORT")
                                    select new AllowanceScaleFlatList
                                    {

                                        Amount = t.Amount,


                                    }).ToArray();



                string tranamount = gettransport[0].Amount;
                string trans = tranamount.Replace(",", "");

                transport = decimal.Parse(trans);


                //  decimal pension = ((basicpay + housing + transport) * 8) / 100;

                //  txtemployeepension.Value = Convert.ToString(pension);
            }





                var pensionscale = Db.tblPensionAmount.Where(x => x.CompanyID == comid && x.StaffID == staffid && x.StaffCode == staffcode).FirstOrDefault();



            decimal pens = decimal.Parse(txtemployeepension.Value);
            string newpens = pens.ToString("#,##0.00");

            decimal  perc = decimal .Parse(txtemployerpercent.Value);
            

            decimal emppensioncalc = ((basicpay + housing + transport) * perc) / 100;

            decimal totalpension = (pens + emppensioncalc);
            string totpension = totalpension.ToString("#,##0.00");

            decimal annualpension = totalpension * 12;
            string annpension = annualpension.ToString("#,##0.00");

            

            try
            {
                if (pensionscale == null)
                {
                    var NewPensionscale = new tblPensionAmount();
                    NewPensionscale.StaffID = staffid;
                    NewPensionscale.SalaryGroup = slygrp;
                    NewPensionscale.StaffType  = sttype;
                    NewPensionscale.GradeLevel  = gl;
                    NewPensionscale.Step = steps;
                    NewPensionscale.IndividualPenAmt = newpens;
                    NewPensionscale.EmpPercent = perc;
                    NewPensionscale.TotalPenAmt = totpension;
                    NewPensionscale.AnnualPensionAmt = annpension;
                    NewPensionscale.CompanyID = comid;
                    NewPensionscale.StaffCode = staffcode;
                    NewPensionscale.EmpPensionValue = emppensioncalc.ToString("#,##0.00");

                    Db.tblPensionAmount.Add(NewPensionscale);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    LoadSalaryGroup();
                    LoadStaffTypes();
                    LoadGradeLevel();
                    LoadSteps();
                    LoadPensionValues();
                    LoadNHFValues();
                    LoadNHISValues();
                    LoadNSITFValues();

                    txtstaffcode.Value = "";
                    txtemployeepension.Value = "";
                    txtemployerpercent.Value = "";
                    pensionformid.Value = "0";
                    companyid.Value = "0";



                }
                else
                {
                    pensionscale.StaffID = staffid;
                    pensionscale.SalaryGroup = slygrp;
                    pensionscale.StaffType = sttype;
                    pensionscale.GradeLevel = gl;
                    pensionscale.Step = steps;
                    pensionscale.IndividualPenAmt = newpens;
                    pensionscale.EmpPercent = perc;
                    pensionscale.TotalPenAmt = totpension;
                    pensionscale.AnnualPensionAmt = annpension;
                    pensionscale.CompanyID = comid;
                    pensionscale.StaffCode = staffcode;
                    pensionscale.EmpPensionValue = emppensioncalc.ToString("#,##0.00");

                    Db.Entry(pensionscale).State = EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    LoadSalaryGroup();
                    LoadStaffTypes();
                    LoadGradeLevel();
                    LoadSteps();
                    LoadPensionValues();
                    LoadNHFValues();
                    LoadNHISValues();
                    LoadNSITFValues();

                    txtstaffcode.Value = "";
                    txtemployeepension.Value = "";
                    txtemployerpercent.Value = "";
                    pensionformid.Value = "0";
                    companyid.Value = "0";


                }
                taball = "0";
                selected_tab.Value = taball;


            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }






        }

        protected void ddlpensionoption_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlnhf_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlnhis_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlnsitf_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("Pension_and_TaxRelief.aspx");
            }


            int taxfrmid = 0;

            if (!string.IsNullOrEmpty(taxformid.Value))
            {
                taxfrmid = int.Parse(taxformid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }

            var paymenttype = Db.tblTaxRelief.Where(x => x.CompanyID == comid).FirstOrDefault();

            var check = Db.tblTaxRelief.Where(x => x.CompanyID == comid);
            int noofvalue = check.Count();

            


            var taxrelief = Db.tblTaxRelief.Where(x => x.TaxReliefID == taxfrmid && x.CompanyID == comid).FirstOrDefault();

            try
            {
                if (taxrelief == null && noofvalue == 0)
                {
                    var Newsalaryscale = new tblTaxRelief();
                    Newsalaryscale.Pension = ddlpensionoption.SelectedItem.Text;
                    Newsalaryscale.NHF = ddlnhf.SelectedItem.Text;
                    Newsalaryscale.NHIS = ddlnhis.SelectedItem.Text;
                    Newsalaryscale.NSITF = ddlnsitf.SelectedItem.Text; 
                    Newsalaryscale.CompanyID = comid;


                    Db.tblTaxRelief.Add(Newsalaryscale);
                    Db.SaveChanges();
                    ShowMessage("Successful");



                    taxformid.Value = "0";
                    companyid.Value = "0";
                    LoadPensionValues();
                    LoadNHFValues();
                    LoadNHISValues();
                    LoadNSITFValues();

                    taball = "1";
                    selected_tab.Value = taball;

                }
                else if (taxrelief != null && noofvalue == 1)
                {
                    taxrelief.Pension = ddlpensionoption.SelectedItem.Text;
                    taxrelief.NHF = ddlnhf.SelectedItem.Text;
                    taxrelief.NHIS = ddlnhis.SelectedItem.Text;
                    taxrelief.NSITF = ddlnsitf.SelectedItem.Text;
                    taxrelief.CompanyID = comid;
                    
                    Db.Entry(taxrelief).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    taxformid.Value = "0";
                    companyid.Value = "0";
                    LoadPensionValues();
                    LoadNHFValues();
                    LoadNHISValues();
                    LoadNSITFValues();

                    taball = "1";
                    selected_tab.Value = taball;


                }

                else if(taxrelief == null && noofvalue == 1)
                {
                    ShowMessage("You can't save more than one value Goto Edit");

                    LoadPensionValues();
                    LoadNHFValues();
                    LoadNHISValues();
                    LoadNSITFValues();
                    taball = "1";
                    selected_tab.Value = taball;
                    return;
                   


                }

                else
                {

                }



                taball = "1";
                selected_tab.Value = taball;

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }






        }
    }
}