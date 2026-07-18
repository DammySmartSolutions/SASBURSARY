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
    public partial class ContractRegistrationDetails : System.Web.UI.Page
    {
        int comid;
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
                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                  
                    LoadSupplierName1();
                    
                    LoadContractName();
                }


            }



        }

        private void LoadContractName()
        {
            try
            {

                var acct = (from s in Db.tblInvoiceRegistration.Where(s => s.CompanyID == comid)
                            select new { s.ContractName, s.InvoiceRegistrationID }).ToList();


                ddlcontractnames.DataTextField = "ContractName";
                ddlcontractnames.DataValueField = "InvoiceRegistrationID";
                ddlcontractnames.DataSource = acct;
                ddlcontractnames.DataBind();
                ddlcontractnames.Items.Insert(0, "Select Contract Name");


            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }



        private void LoadSupplierName1()
        {

            try
            {

                var acct = (from s in Db.tblVendorDetail.Where(s => s.CompanyID == comid)
                            select new { s.CompanyName, s.VendorCode }).ToList();


                ddlsuppliername2.DataTextField = "CompanyName";
                ddlsuppliername2.DataValueField = "VendorCode";
                ddlsuppliername2.DataSource = acct;
                ddlsuppliername2.DataBind();
                ddlsuppliername2.Items.Insert(0, "Select Supplier Name");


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

        protected void ddlcontractnames_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var category = (from t in Db.tblInvoiceRegistration.Where(d => d.ContractName == ddlcontractnames.SelectedItem.Text && d.CompanyID == comid)
                                select new { t.Description,
                                             t.PurchaseInvoiceNo,
                                             t.ContractSum,
                                             t.ContractBalance,
                                             t.AmountAward,
                                }).ToArray();

                txtdetails.Value = category[0].Description;
                txtcode.Value = category[0].PurchaseInvoiceNo;
                txtcontractsums.Value = Convert.ToString(category[0].ContractSum);
                txtbalanceonP.Value = Convert.ToString(category[0].ContractBalance);
               txtamtawarded.Value = Convert.ToString(category[0].AmountAward);

               

            }


            catch (Exception ex)
            {

                ShowMessage(ex.Message);
            }
        }

        protected void ddlsuppliername2_SelectedIndexChanged(object sender, EventArgs e)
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

                Response.Redirect("ContractRegistrationDetails.aspx");
            }






            var Invoicereg = Db.tblContractRegistration.Where(x => x.Code == txtcode.Value && x.CompanyID == comid).FirstOrDefault();
            try
            {
                if (Invoicereg == null)
                {

                    var NewInvoiceReg = new tblContractRegistration();
                    NewInvoiceReg.ContractName = ddlcontractnames.SelectedItem.Text;
                    NewInvoiceReg.ContractName2 = txtdetails.Value;
                    NewInvoiceReg.Code = txtcode.Value;
                    NewInvoiceReg.ContractSum = decimal.Parse(txtcontractsums.Value);
                    NewInvoiceReg.BalanceonP = decimal.Parse(txtbalanceonP.Value);
                    NewInvoiceReg.SupplierName = ddlsuppliername2.SelectedItem.Text;
                    NewInvoiceReg.SubContract = txtsubcontract.Value;
                    NewInvoiceReg.AmtAwarded = decimal.Parse(txtamtawarded.Value);
                    NewInvoiceReg.Property =    txtproperty.Value;
                    NewInvoiceReg.RegDate = DateTime.Parse(txtregdate.Value);
                    NewInvoiceReg.CompanyID = comid;

                    Db.tblContractRegistration.Add(NewInvoiceReg);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    LoadSupplierName1();
                     LoadContractName();


                    txtdetails.Value = "";
                    txtcode.Value = "";
                    txtcontractsums.Value = "";
                    txtbalanceonP.Value = "";
                    txtsubcontract.Value = "";
                    txtamtawarded.Value = "";
                    txtregdate.Value = "";
                    txtproperty.Value ="";

                    companyid.Value = "0";
                   


                }
                else
                {

                  
                    Invoicereg.ContractName = ddlcontractnames.SelectedItem.Text;
                    Invoicereg.ContractName2 = txtdetails.Value;
                    Invoicereg.Code = txtcode.Value;
                    Invoicereg.ContractSum = decimal.Parse(txtcontractsums.Value);
                    Invoicereg.BalanceonP = decimal.Parse(txtbalanceonP.Value);
                    Invoicereg.SupplierName = ddlsuppliername2.SelectedItem.Text;
                    Invoicereg.SubContract = txtsubcontract.Value;
                    Invoicereg.AmtAwarded = decimal.Parse(txtamtawarded.Value);
                    Invoicereg.Property = txtproperty.Value;
                    Invoicereg.RegDate = DateTime.Parse(txtregdate.Value);
                    Invoicereg.CompanyID = comid;
                    Db.Entry(Invoicereg).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                    LoadSupplierName1();
                    LoadContractName();


                    txtdetails.Value = "";
                    txtcode.Value = "";
                    txtcontractsums.Value = "";
                    txtbalanceonP.Value = "";
                    txtsubcontract.Value = "";
                    txtamtawarded.Value = "";
                    txtregdate.Value = "";
                    txtproperty.Value = "";
                    companyid.Value = "0";


                }

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }






        }
    }
}