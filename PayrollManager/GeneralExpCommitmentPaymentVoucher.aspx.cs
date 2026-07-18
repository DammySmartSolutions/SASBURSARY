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
    public partial class GeneralExpCommitment_PaymentVoucher : System.Web.UI.Page
    {
        int comid;
        PayrollEntities Db = new PayrollEntities();
        string taball;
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
                    GetValue();
                    LoadPaymentNature();
                    LoadStaffApplying();
                    LoadFaculty();
                    LoadDebitedAccount();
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

        private void LoadDebitedAccount()
        {
            var BankName = (from s in Db.tblCompanyBankDetails.Where(x=> x.CompanyID == comid)
                            select new { s.BankID, s.FullAccountDetail }).ToList();


            ddldebitedacct.DataTextField = "FullAccountDetail";
            ddldebitedacct.DataValueField = "BankID";
            ddldebitedacct.DataSource = BankName;
            ddldebitedacct.DataBind();
            ddldebitedacct.Items.Insert(0, "Select Account to be Debited");
        }

        private void LoadFaculty()
        {

            var BankName = (from s in Db.tblFaculty.Where(x => x.CompanyId == comid)
                            select new { s.FacultyID, s.FacultyName }).ToList();


            ddlfaculty.DataTextField = "FacultyName";
            ddlfaculty.DataValueField = "FacultyID";
            ddlfaculty.DataSource = BankName;
            ddlfaculty.DataBind();
            ddlfaculty.Items.Insert(0, "Select Faculty");

        }

        private void LoadStaffApplying()
        {
            var BankName = (from s in Db.tblEmployees.Where(x => x.CompanyID == comid)
                            select new { s.StaffID, s.EmpFullName }).ToList();


            ddlstaffapplying.DataTextField = "EmpFullName";
            ddlstaffapplying.DataValueField = "StaffID";
            ddlstaffapplying.DataSource = BankName;
            ddlstaffapplying.DataBind();
            ddlstaffapplying.Items.Insert(0, "Select Staff");
        }

        private void LoadPaymentNature()
        {

            var BankName = (from s in Db.tblNatureofPayment.Where(x => x.CompanyID == comid)
                            select new { s.PaymentNatureID, s.PaymentNature }).ToList();


            ddlpaymentnature.DataTextField = "PaymentNature";
            ddlpaymentnature.DataValueField = "PaymentNatureID";
            ddlpaymentnature.DataSource = BankName;
            ddlpaymentnature.DataBind();
            ddlpaymentnature.Items.Insert(0, "Select Payment Nature");


        }

        private void GetValue()
        {
            var getvendorcode = (from t in Db.tblGECPVAutoTable.Where(x => x.CompanyID == comid)
                                 select new GecpvAutoTableList
                                 {
                                     GECPVVariable = t.GECPVVariable,
                                     GECPVNumber = t.GECPVNumber,

                                 }).ToArray();


            string lpo = getvendorcode[0].GECPVVariable;
            decimal num = getvendorcode[0].GECPVNumber;

            decimal lponum = num + 1;
            string Curr = DateTime.Today.ToString("dd-MM-yyyy");
            string[] getdate = Curr.Split('-');

            string date = (getdate[0]);
            string month = (getdate[1]);
            string year = (getdate[2]);

            string lponumber = lpo + "/" + date + "/" + month + "/" + year + "/" + lponum;
            txtgecpv.Value = lponumber;

            UpdateDatabase(num, lponum);

        }

        private void UpdateDatabase(decimal num, decimal lponum)
        {




            var AutoVendorCode = Db.tblGECPVAutoTable.Where(x => x.GECPVNumber == num && x.CompanyID == comid).FirstOrDefault();

            AutoVendorCode.GECPVNumber = lponum;
            AutoVendorCode.CompanyID = comid;

            Db.Entry(AutoVendorCode).State = EntityState.Modified;

            Db.SaveChanges();



        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }



        protected void btnAdditems_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("GeneralExpCommitmentPaymentVoucher.aspx");
            }

            int AdditemID = 0;
            if (!string.IsNullOrEmpty(ItemID.Value))
            {
                AdditemID = int.Parse(ItemID.Value);
            }

            try
            {
                decimal Unit = decimal.Parse(txtrate.Value);
                int quantity = int.Parse(txtquantity.Value);

                decimal amt = Unit * quantity;

                var ChartHeading = Db.tblGeneralExpCommit.Where(x => x.ItemID == AdditemID && x.CompanyID == comid).FirstOrDefault();

                if (ChartHeading == null)
                {

                    var NewChartHead = new tblGeneralExpCommit();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.GECPVNO = txtgecpv.Value;
                    NewChartHead.ItemRequest = txtitem.Value;
                    NewChartHead.Description = txtdescription.Value;

                    NewChartHead.Rate = decimal.Parse(txtrate.Value);
                    NewChartHead.Quantity = int.Parse(txtquantity.Value);
                    NewChartHead.Amount = amt;


                    Db.tblGeneralExpCommit.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtgecpvno2.Value = txtgecpv.Value;
                    txtitem.Value = "";
                    txtdescription.Value = "";
                    txtrate.Value = "";
                    txtquantity.Value = "";
                    txtamount.Value = "";
                    ItemID.Value = "0";
                    companyid.Value = "0";

                   LoadFaculty();
                    LoadPaymentNature();
                    LoadDebitedAccount();
                    LoadStaffApplying();




                }
                else
                {


                 
                    ChartHeading.CompanyID = comid;
                    ChartHeading.GECPVNO = txtgecpv.Value;
                    ChartHeading.ItemRequest = txtitem.Value;
                    ChartHeading.Description = txtdescription.Value;

                    ChartHeading.Rate = decimal.Parse(txtrate.Value);
                    ChartHeading.Quantity = int.Parse(txtquantity.Value);
                    ChartHeading.Amount = amt;


                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtgecpvno2.Value = txtgecpv.Value;
                    txtitem.Value = "";
                    txtdescription.Value = "";
                    txtrate.Value = "";
                    txtquantity.Value = "";
                    txtamount.Value = "";
                    ItemID.Value = "0";
                    companyid.Value = "0";

                    LoadFaculty();
                    LoadPaymentNature();
                    LoadDebitedAccount();
                    LoadStaffApplying();


                }


                taball = "0";
                selected_tab.Value = taball;

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }




        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("GeneralExpCommitmentPaymentVoucher.aspx");
            }

            int lPODetailsID = 0;
            if (!string.IsNullOrEmpty(LPOID.Value))
            {
                lPODetailsID = int.Parse(LPOID.Value);
            }

            try
            {
                string lponum = txtgecpvno2.Value;
              


                decimal allamt = 0;



                var checks = Db.tblGeneralExpCommit.Where(x => x.GECPVNO == lponum && x.CompanyID == comid);

                int noofvalue = checks.Count();


                for (int i = 0; i < noofvalue; i++)
                {

                    var getvalues = (from t in Db.tblGeneralExpCommit.Where(x => x.GECPVNO == lponum && x.CompanyID == comid)
                                     select new GECPVITEMLIST
                                     {
                                         Amount = t.Amount,


                                     }).ToArray();

                    decimal basic = getvalues[i].Amount;


                    allamt = allamt + basic;
                }


              

                var ChartHeading = Db.tblGeneralExpenditurePaymentVoucher.Where(x => x.PaymentVoucherExpenditure == lPODetailsID && x.CompanyID == comid).FirstOrDefault();

                if (ChartHeading == null)
                {

                    var NewChartHead = new tblGeneralExpenditurePaymentVoucher();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.GECPVNO = txtgecpvno2.Value;
                    NewChartHead.PaymentNature = ddlpaymentnature.SelectedItem.Text;
                    NewChartHead.StaffApplying = ddlstaffapplying.SelectedItem.Text;
                    NewChartHead.Beneficiary = txtbeneficiary.Value;
                    NewChartHead.Faculty = ddlfaculty.SelectedItem.Text;
                    NewChartHead.Dept = ddlDept.SelectedItem.Text;


                    NewChartHead.Date = Convert.ToDateTime(txtdate.Value);
                    NewChartHead.AccountDebited = ddldebitedacct.SelectedItem.Text;
                    NewChartHead.SendforApproval =chkbox.Checked;
                    NewChartHead.TotalAmount = allamt;


                    Db.tblGeneralExpenditurePaymentVoucher.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtgecpvno2.Value = "";
                    txtbeneficiary.Value = "";
                    
                    LPOID.Value = "0";
                    companyid.Value = "0";

                    LoadFaculty();
                    LoadPaymentNature();
                    LoadDebitedAccount();
                    LoadStaffApplying();





                }
                else
                {



                   
                    ChartHeading.CompanyID = comid;
                    ChartHeading.GECPVNO = txtgecpvno2.Value;
                    ChartHeading.PaymentNature = ddlpaymentnature.SelectedItem.Text;
                    ChartHeading.StaffApplying = ddlstaffapplying.SelectedItem.Text;
                    ChartHeading.Beneficiary = txtbeneficiary.Value;
                    ChartHeading.Faculty = ddlfaculty.SelectedItem.Text;
                    ChartHeading.Dept = ddlDept.SelectedItem.Text;


                    ChartHeading.Date = Convert.ToDateTime(txtdate.Value);
                    ChartHeading.AccountDebited = ddldebitedacct.SelectedItem.Text;
                    ChartHeading.SendforApproval = chkbox.Checked;
                    ChartHeading.TotalAmount = allamt;


                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtgecpvno2.Value = "";
                    txtbeneficiary.Value = "";

                    LPOID.Value = "0";
                    companyid.Value = "0";

                    LoadFaculty();
                    LoadPaymentNature();
                    LoadDebitedAccount();
                    LoadStaffApplying();


                }


                taball = "1";
                selected_tab.Value = taball;

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }







        }

        protected void chkbox_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void ddlfaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            string faculty = ddlfaculty.SelectedItem.Text;


            var BankName = (from s in Db.tblDept.Where(x=>x.FacultyName == faculty && x.CompanyID== comid)
                            select new { s.DeptID, s.DeptName }).ToList();


            ddlDept.DataTextField = "DeptName";
            ddlDept.DataValueField = "DeptID";
            ddlDept.DataSource = BankName;
            ddlDept.DataBind();
            ddlDept.Items.Insert(0, "Select Department");


            taball = "1";
            selected_tab.Value = taball;

        }

        private void ShowMessage(string Message)
        {

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);


        }

    }
}