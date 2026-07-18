using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PayrollManager.Models;
using System.Data.Entity;
using System.Text.RegularExpressions;

namespace PayrollManager
{
    public partial class VendorRegistration : System.Web.UI.Page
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
                    LoadBanks();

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

        private void GetValue()
        {
            var getvendorcode = (from t in Db.tblVendorAutoTable.Where(x => x.CompanyID == comid)
                              select new VendorAutoTableList
                              {
                                  VendorCode = t.VendorCode,

                              }).ToArray();

            txtvendorcode.Value =Convert.ToString(getvendorcode[0].VendorCode);

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }


        private void LoadBanks()
        {

            var BankName = (from s in Db.tblBankName
                           select new { s.BankName  }).ToList();


            ddlbankname.DataTextField = "BankName";
            ddlbankname.DataValueField = "BankName";
            ddlbankname.DataSource = BankName;
            ddlbankname.DataBind();
            ddlbankname.Items.Insert(0, "Select Bank Name");


        }
        protected void btnVendorRegister_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("VendorRegistration.aspx");
            }

            int Vendorid = 0;
            if (!string.IsNullOrEmpty(VendorID.Value))
            {
                Vendorid = int.Parse(VendorID.Value);
            }

            try
            {


                long Vendorcode = long.Parse(txtvendorcode.Value);


                 decimal newVendorcode = Vendorcode + 1;

                

                string email = txtemail.Value;
                string correctemail;
                Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
                Match match = regex.Match(email);
                if (match.Success)
                {
                    correctemail = email;
                }

                else
                {
                    ShowMessage("Invalid Email Address");
                    return;
                }
                   



                var ChartHeading = Db.tblVendorDetail.Where(x => x.VendorID == Vendorid && x.CompanyID == comid && x.VendorCode == Vendorcode).FirstOrDefault();
           
                if (ChartHeading == null)
                {

                    var Checkifitexist = Db.tblVendorDetail.Where(x => x.VendorCode == Vendorcode && x.CompanyID == comid).FirstOrDefault();

                    if (Checkifitexist == null)
                    {
                        var AutoVendorCode = Db.tblVendorAutoTable.Where(x => x.VendorCode == Vendorcode && x.CompanyID == comid).FirstOrDefault();

                        AutoVendorCode.VendorCode = newVendorcode;
                        AutoVendorCode.CompanyID = comid;

                        Db.Entry(AutoVendorCode).State = EntityState.Modified;

                        Db.SaveChanges();
                    }

                    else
                    {
                        GetValue();

                    }


                    var NewChartHead = new tblVendorDetail();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.VendorCode = decimal.Parse(txtvendorcode.Value);
                    NewChartHead.CompanyName = txtcompanyname.Value;
                    NewChartHead.Address = txtaddress.Value;
                    NewChartHead.Phone = long.Parse(txtphone.Value);
                    NewChartHead.EmailAddress = correctemail;


                    Db.tblVendorDetail.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtbankvendorcode.Value =Convert.ToString(Vendorcode);
                    txtcompanyname.Value = "";
                    txtaddress.Value = "";
                    txtphone.Value = "";
                    txtemail.Value = "";
                    VendorID.Value = "0";
                    companyid.Value = "0";
                    GetValue();

                    btnVendorRegister.Enabled = false;


                }
                else
                {

                   
                    ChartHeading.CompanyID = comid;
                    ChartHeading.VendorCode = decimal.Parse(txtvendorcode.Value);
                    ChartHeading.CompanyName = txtcompanyname.Value;
                    ChartHeading.Address = txtaddress.Value;
                    ChartHeading.Phone = long.Parse(txtphone.Value);
                    ChartHeading.EmailAddress = correctemail;


                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtbankvendorcode.Value = Convert.ToString(Vendorcode);
                    txtcompanyname.Value = "";
                    txtaddress.Value = "";
                    txtphone.Value = "";
                    txtemail.Value = "";
                    VendorID.Value = "0";
                    companyid.Value = "0";
                    GetValue();



                }


                taball = "0";
                selected_tab.Value = taball;

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }




        }

        protected void btnSaveBank_Click(object sender, EventArgs e)
        {


            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("VendorRegistration.aspx");
            }

            int BankVendorid = 0;
            if (!string.IsNullOrEmpty(BankID.Value))
            {
                BankVendorid = int.Parse(BankID.Value);
            }

            try
            {


                if (txtsortcode.Value == "")
                {
                    txtsortcode.Value = "000000000000";

                }
              
                var ChartHeading = Db.tblVendorBankDetails.Where(x => x.BankID == BankVendorid && x.CompanyID == comid).FirstOrDefault();

                if (ChartHeading == null)
                {

                    var NewChartHead = new tblVendorBankDetails();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.VendorCode = decimal.Parse(txtbankvendorcode.Value);
                    NewChartHead.BankName = ddlbankname.SelectedItem.Text;
                    NewChartHead.AccountName = txtaccountname.Value;
                    NewChartHead.AccountNo = long.Parse(txtaccountno.Value);
                    NewChartHead.SortCode = long.Parse(txtsortcode.Value);


                    Db.tblVendorBankDetails.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtbankvendorcode.Value = "";
                    LoadBanks();
                    txtaccountname.Value = "";
                    txtaccountno.Value = "";
                    txtsortcode.Value = "";

                    BankID.Value = "0";
                    companyid.Value = "0";
                    GetValue();
                    btnVendorRegister.Enabled = true;



                }
                else
                {

                    ChartHeading.CompanyID = comid;
                    ChartHeading.VendorCode = decimal.Parse(txtbankvendorcode.Value);
                    ChartHeading.BankName = ddlbankname.SelectedItem.Text;
                    ChartHeading.AccountName = txtaccountname.Value;
                    ChartHeading.AccountNo = long.Parse(txtaccountno.Value);
                    ChartHeading.SortCode = long.Parse(txtsortcode.Value);



                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtbankvendorcode.Value = "";
                    LoadBanks();
                    txtaccountname.Value = "";
                    txtaccountno.Value = "";
                    txtsortcode.Value = "";

                    BankID.Value = "0";
                    companyid.Value = "0";
                    GetValue();


                }


                taball = "1";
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


    }
}