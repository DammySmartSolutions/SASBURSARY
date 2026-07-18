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
    public partial class InvoiceRegistration : System.Web.UI.Page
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
                  
                    LoadPurchaseInvoiceNo();
                   // LoadSupplierName1();
                 //   LoadSupplierName2();
                    LoadLPO();
                }


            }   
        }

        private void LoadLPO()
        {
            try
            {

                var acct = (from s in Db.tblLPODetails.Where(s => s.CompanyID == comid).OrderByDescending(s=>s.LPOID)
                            select new { s.LPONum, s.LPOID }).ToList();


                ddllpo.DataTextField = "LPONum";
                ddllpo.DataValueField = "LPOID";
                ddllpo.DataSource = acct;
                ddllpo.DataBind();
                ddllpo.Items.Insert(0, "Select LPO");


            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }

        }

        private void LoadSupplierName2()
        {

            //try
            //{

            //    var acct = (from s in Db.tblVendorDetail.Where(s => s.CompanyID == comid)
            //                select new { s.CompanyName, s.VendorCode }).ToList();


            //    ddlsuppliername2.DataTextField = "CompanyName";
            //    ddlsuppliername2.DataValueField = "VendorCode";
            //    ddlsuppliername2.DataSource = acct;
            //    ddlsuppliername2.DataBind();
            //    ddlsuppliername2.Items.Insert(0, "Select Supplier Name");


            //}
            //catch (Exception ex)
            //{
            //    throw;
            //}


        }

        private void LoadSupplierName1()
        {

            try
            {

                var acct = (from s in Db.tblVendorDetail.Where(s=>s.CompanyID == comid)
                            select new { s.CompanyName, s.VendorCode }).ToList();


                //ddlsuppliername.DataTextField = "CompanyName";
                //ddlsuppliername.DataValueField = "VendorCode";
                //ddlsuppliername.DataSource = acct;
                //ddlsuppliername.DataBind();
                //ddlsuppliername.Items.Insert(0, "Select Supplier Name");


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


        private void LoadPurchaseInvoiceNo()
        {


         



            try
            { 
            var category = (from t in Db.tblPurchaseInvoiceNo.Where(d => d.CompanyID == comid )
                            select new { t.PurchaseInvoiceNumber, }).ToArray();

                double purInvoiceNo = category[0].PurchaseInvoiceNumber;

                double lponum = purInvoiceNo + 1;
                string Curr = DateTime.Today.ToString("dd-MM-yyyy");
                string[] getdate = Curr.Split('-');

                string date = (getdate[0]);
                string month = (getdate[1]);
                string year = (getdate[2]);

                string lponumber = "INV" + "/" + date + "/" + month + "/" + year + "/" + lponum;
                txtpurchaseinvoiceno.Value = lponumber;

               

                var AutoVendorCode = Db.tblPurchaseInvoiceNo.Where(x => x.PurchaseInvoiceNumber == purInvoiceNo && x.CompanyID == comid).FirstOrDefault();

                AutoVendorCode.PurchaseInvoiceNumber = lponum;
                AutoVendorCode.CompanyID = comid;

                Db.Entry(AutoVendorCode).State = EntityState.Modified;

                Db.SaveChanges();


            }


            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }
        }

        private void LoadGridview1()
        {
           // try
            //{
                
            //    var category = (from t in Db.tblCompositePayment.Where(d => d.CompanyID == comid)
            //                    select new
            //                    {
            //                        t.SupplierName,
            //                        t.OriginalAmount,
                                    
            //                    }).ToList();


            //    GridView1.DataSource = category;
            //    GridView1.DataBind();


            //}
            //catch (Exception ex)
            //{
            //    ShowMessage(ex.Message);
            //}

        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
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

                Response.Redirect("InvoiceRegistration.aspx");
            }


            string contractname = "noname";
            decimal contractsum = 0;

            string contractDeduction = "nodecduction";


            decimal AmountAward = 0; ;
            decimal txtcontractbalance = 0;

          


            var Invoicereg = Db.tblInvoiceRegistration.Where(x => x.PurchaseInvoiceNo == txtpurchaseinvoiceno.Value  && x.CompanyID == comid).FirstOrDefault();
            try
            {
                if (Invoicereg == null)
                {

                    var NewInvoiceReg = new tblInvoiceRegistration();
                    NewInvoiceReg.SupplierName =txtsuppliername.Value;
                    NewInvoiceReg.LPO = ddllpo.SelectedItem.Text;
                    NewInvoiceReg.OriginalAmount = decimal.Parse(txtoriginalamt.Value);
                    NewInvoiceReg.Balance = decimal.Parse(txtbalance.Value);
                    NewInvoiceReg.PurchaseInvoiceNo = txtpurchaseinvoiceno.Value;
                    NewInvoiceReg.InvoiceAmount = decimal.Parse(txtinvoiceamt1.Value);
                    NewInvoiceReg.Description = txtdescription.Value;
                    NewInvoiceReg.InvoiceDate =DateTime.Parse(txtinvoicedate.Value);
                    NewInvoiceReg.RegisteredDate = DateTime.Parse(txtregistered.Value);
                    NewInvoiceReg.ChkboxPrepayment = chkprepayment.Checked;
                    NewInvoiceReg.ChkboxSendforCoding = ChkSendforCoding.Checked;
                    NewInvoiceReg.ContractName = contractname;
                    NewInvoiceReg.ContractSum = contractsum;
                    NewInvoiceReg.ContractDeduction = contractDeduction;
                    NewInvoiceReg.AmountAward = AmountAward;
                    NewInvoiceReg.Balance = txtcontractbalance;
                    NewInvoiceReg.CompanyID = comid;

                    Db.tblInvoiceRegistration.Add(NewInvoiceReg);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                  //  LoadSupplierName1();
                //    LoadSupplierName2();
                    LoadLPO();
                    LoadPurchaseInvoiceNo();

                    txtoriginalamt.Value = "";
                    txtbalance.Value = "";
                    txtinvoiceamt1.Value = "";
                    txtdescription.Value = "";
                    txtinvoicedate.Value = "";
                    txtregistered.Value = "";
                    chkprepayment.Checked = true;
                    ChkSendforCoding.Checked = true;
                    LoadContractName();
                    txtcontractsum.Value = "";
                    LoadContractDeduction();
                    txtamtaward.Value = "";
                    companyid.Value = "0";
                 //   txtcontractbalance = "";


                }
                else
                {

                    Invoicereg.SupplierName = txtsuppliername.Value;
                    Invoicereg.LPO = editLPO.Value;
                    Invoicereg.OriginalAmount = decimal.Parse(txtoriginalamt.Value);
                    Invoicereg.Balance = decimal.Parse(txtbalance.Value);
                    Invoicereg.PurchaseInvoiceNo = txtpurchaseinvoiceno.Value;
                    Invoicereg.InvoiceAmount = decimal.Parse(txtinvoiceamt1.Value);
                    Invoicereg.Description = txtdescription.Value;
                    Invoicereg.InvoiceDate = DateTime.Parse(txtinvoicedate.Value);
                    Invoicereg.RegisteredDate = DateTime.Parse(txtregistered.Value);
                    Invoicereg.ChkboxPrepayment = chkprepayment.Checked;
                    Invoicereg.ChkboxSendforCoding = ChkSendforCoding.Checked;
                    Invoicereg.ContractName = contractname;
                    Invoicereg.ContractSum = contractsum;
                    Invoicereg.ContractDeduction = contractDeduction;
                    Invoicereg.AmountAward = AmountAward;
                    Invoicereg.Balance = txtcontractbalance;
                    Invoicereg.CompanyID = comid;
                    Db.Entry(Invoicereg).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                  //  LoadSupplierName1();
                  //  LoadSupplierName2();
                    LoadLPO();
                    LoadPurchaseInvoiceNo();

                    txtoriginalamt.Value = "";
                    txtbalance.Value = "";
                    txtinvoiceamt1.Value = "";
                    txtdescription.Value = "";
                    txtinvoicedate.Value = "";
                    txtregistered.Value = "";
                    chkprepayment.Checked = false;
                    ChkSendforCoding.Checked = false;
                    LoadContractName();
                    txtcontractsum.Value = "";
                    LoadContractDeduction();
                    txtamtaward.Value = "";
                    companyid.Value = "0";
                  //  txtcontractbalance.Value = "";


                }

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }





        }

        protected void ddllpo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
            var category = (from t in Db.tblLPODetails.Where(d => d.LPONum == ddllpo.SelectedItem.Text && d.CompanyID == comid)
                            select new { t.TotalAmount, t.VendorName,


                                            }).ToArray();

       

                txtoriginalamt.Value = Convert.ToString(category[0].TotalAmount);

                txtbalance.Value = Convert.ToString(category[0].TotalAmount);

                txtsuppliername.Value = category[0].VendorName;


                // LoadContractName();
                // LoadContractDeduction();aamt.ToString("#,##0.00");

            }


            catch (Exception ex)
            {

                ShowMessage(ex.Message);
            }
        }

        private void LoadContractDeduction()
        {

            //try
            //{

            //    var acct = (from s in Db.tblLPODetails.Where(s => s.CompanyID == comid && s.LPONum == ddllpo.SelectedItem.Text)
            //                select new { s.TaxType, s.LPOID }).ToList();


            //    ddlcontractdeduction.DataTextField = "TaxType";
            //    ddlcontractdeduction.DataValueField = "LPOID";
            //    ddlcontractdeduction.DataSource = acct;
            //    ddlcontractdeduction.DataBind();
            //    ddlcontractdeduction.Items.Insert(0, "Select Contract Deduction");


            //}
            //catch (Exception ex)
            //{
            //    ShowMessage(ex.Message);
            //}

        }

        private void LoadContractName()
        {
            //try
            //{

            //    var acct = (from s in Db.tblLPOItems.Where(s => s.CompanyID == comid && s.LPONum == ddllpo.SelectedItem.Text)
            //                select new { s.Description, s.LPOItemID }).ToList();


            //    ddlcontractname.DataTextField = "Description";
            //    ddlcontractname.DataValueField = "LPOItemID";
            //    ddlcontractname.DataSource = acct;
            //    ddlcontractname.DataBind();
            //    ddlcontractname.Items.Insert(0, "Select Contract Name");


            //}
            //catch (Exception ex)
            //{
            //    ShowMessage(ex.Message);
            //}
        }

        private void ShowMessage(string Message)
        {

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

        }

        protected void ddlcontractname_SelectedIndexChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    var category = (from t in Db.tblLPODetails.Where(d => d.LPONum == ddllpo.SelectedItem.Text && d.CompanyID == comid)
            //                    select new { t.TotalAmount, }).ToArray();

            //    txtcontractsum.Value = Convert.ToString(category[0].TotalAmount);
              


               

            //}


            //catch (Exception ex)
            //{

            //    ShowMessage(ex.Message);
            //}
        }

        protected void ddlcontractdeduction_SelectedIndexChanged(object sender, EventArgs e)
        {

            //try
            //{
            //    var category = (from t in Db.tblLPODetails.Where(d => d.LPONum == ddllpo.SelectedItem.Text && d.CompanyID == comid)
            //                    select new { t.TotalAmount, t.NewAmount, }).ToArray();

            //    txtamtaward.Value = Convert.ToString(category[0].TotalAmount);
            //    txtcontractbalance.Value = Convert.ToString(category[0].NewAmount);




            //}


            //catch (Exception ex)
            //{

            //    ShowMessage(ex.Message);
            //}


        }

        protected void btnAddtoList_ServerClick(object sender, EventArgs e)
        {
            LoadGridview1();

        }

     
        protected void btnSendBack_ServerClick(object sender, EventArgs e)
        {

        }
    }
}