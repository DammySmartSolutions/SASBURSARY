using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PayrollManager.Models;
using System.Data.Entity;
using System.Configuration;
using System.Data.SqlClient;

namespace PayrollManager
{
    public partial class BankAccountDetails : System.Web.UI.Page
    {
        int comid;
        PayrollEntities Db = new PayrollEntities();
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
                    LoadAccountType();

                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                }


               
            }

        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }

        private void LoadAccountType()
        {

            var AccountType = (from s in Db.tblAccountType
                            select new { s.AccountType }).ToList();


            ddlaccounttype.DataTextField = "AccountType";
            ddlaccounttype.DataValueField = "AccountType";
            ddlaccounttype.DataSource = AccountType;
            ddlaccounttype.DataBind();
            ddlaccounttype.Items.Insert(0, "Select Account Type");
        }

        private void LoadBanks()
        {

            var BankName = (from s in Db.tblBankName
                            select new { s.BankName }).ToList();


            ddlbankname.DataTextField = "BankName";
            ddlbankname.DataValueField = "BankName";
            ddlbankname.DataSource = BankName;
            ddlbankname.DataBind();
            ddlbankname.Items.Insert(0, "Select Bank Name");
        }

        private void GetValue()
        {
            try {
            decimal code;

            var getvendorcode = (from t in Db.tblCompanyBankAutoTable.Where(x => x.CompanyID == comid)
                                 select new CompanyBankAutoCodeList
                                 {
                                     BankCode = t.BankCode,

                                 }).ToArray();

             code = getvendorcode[0].BankCode ;


            //string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
            //using (SqlConnection con = new SqlConnection(consString))
            //{

            //    con.Open();
            //    string query = "select * from tblCompanyBankDetails where BankCode = (select Max(BankCode) from tblCompanyBankDetails) and CompanyID =" + comid + " ";
            //    using (SqlCommand cmd = new SqlCommand(query, con))
            //    {
            //        SqlDataReader data = cmd.ExecuteReader();
            //        if (data.Read ())
            //        {

            //             bankcode = decimal.Parse(data.GetValue(0).ToString());
            //        }

                    

            //    }

            //    con.Close();
            //}



            //if(code > bankcode)
            //{


            //}

                decimal newcode = code + 1;

            txtbankcode.Value = Convert.ToString(newcode);

            UpdateDatabase(code, newcode);
            }

            catch(Exception Ex)
            {

                ShowMessage(Ex.Message);
            }


        }

        private void UpdateDatabase(decimal code, decimal newcode)

            
        {
            try { 


            var Checkifitexist = Db.tblCompanyBankDetails.Where(x => x.BankCode == newcode && x.CompanyID == comid).FirstOrDefault();

            if (Checkifitexist == null)
            {
              // // decimal updatedcode = newcode + 1;

            var AutoVendorCode = Db.tblCompanyBankAutoTable.Where(x => x.BankCode == code && x.CompanyID == comid).FirstOrDefault();

            AutoVendorCode.BankCode = newcode;
            AutoVendorCode.CompanyID = comid;

            Db.Entry(AutoVendorCode).State = EntityState.Modified;

            Db.SaveChanges();

            }

            else
            {
                GetValue();
                return;
            }
        }

            catch (Exception Ex)
            {

                ShowMessage(Ex.Message);
            }


        }

        protected void btnsave_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("BankAccountDetails.aspx");
            }

            int BankVendorid = 0;
            if (!string.IsNullOrEmpty(BankID.Value))
            {
                BankVendorid = int.Parse(BankID.Value);
            }

            string acctno = txtaccountno.Value;
            string acctname = txtaccountname.Value;

            string fullacctdetail = acctno + "-" + acctname;
            try
            {



                var ChartHeading = Db.tblCompanyBankDetails.Where(x => x.BankID == BankVendorid && x.CompanyID == comid).FirstOrDefault();

                if (ChartHeading == null)
                {

                    var NewChartHead = new tblCompanyBankDetails();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.BankCode = decimal.Parse(txtbankcode.Value);
                    NewChartHead.BankName = ddlbankname.SelectedItem.Text;
                    NewChartHead.AccountName = txtaccountname.Value;
                    NewChartHead.AccountNo = long.Parse(txtaccountno.Value);
                    NewChartHead.SortCode = long.Parse(txtsortcode.Value);
                    NewChartHead.AccountType = ddlaccounttype.SelectedItem.Text;
                    NewChartHead.FullAccountDetail = fullacctdetail;
                    
                    Db.tblCompanyBankDetails.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtbankcode.Value = "";
                    LoadBanks();
                    LoadAccountType();
                    txtaccountname.Value = "";
                    txtaccountno.Value = "";
                    txtsortcode.Value = "";

                    BankID.Value = "0";
                    companyid.Value = "0";
                    GetValue();
                   



                }
                else
                {

                  
                    ChartHeading.CompanyID = comid;
                    ChartHeading.BankCode = decimal.Parse(txtbankcode.Value);
                    ChartHeading.BankName = ddlbankname.SelectedItem.Text;
                    ChartHeading.AccountName = txtaccountname.Value;
                    ChartHeading.AccountNo = long.Parse(txtaccountno.Value);
                    ChartHeading.SortCode = long.Parse(txtsortcode.Value);
                    ChartHeading.AccountType = ddlaccounttype.SelectedItem.Text;
                    ChartHeading.FullAccountDetail = fullacctdetail;


                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtbankcode.Value = "";
                    LoadBanks();
                    LoadAccountType();
                    txtaccountname.Value = "";
                    txtaccountno.Value = "";
                    txtsortcode.Value = "";

                    BankID.Value = "0";
                    companyid.Value = "0";
                    GetValue();


                }


               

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