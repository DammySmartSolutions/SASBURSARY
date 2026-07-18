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
    public partial class LocalPurchaseOrder : System.Web.UI.Page
    {
        int comid;
        PayrollEntities Db = new PayrollEntities();
        string taball;
        string name;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Companyid"] == null)
            {
                Response.Redirect("LoginPage.aspx");

               

            }


            else
            {
                comid = int.Parse(Session["Companyid"].ToString());
                name = Session["Name"].ToString();
                txtapprovedby.Value = name;

                if (!IsPostBack)
                {
                    GetValue();
                   LoadTax();
                    LoadVendorTable();
                    LoadVendorName();
                    LoadPaymentMode();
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

        private void LoadVendorTable()
        {

            try
            {

                Db.Database.ExecuteSqlCommand("Delete from tblLoadVendorTemp where CompanyID = "+comid+"");

                string Insert1 = "  Insert into [tblLoadVendorTemp] (CompanyName,  CompanyID)  Select  CompanyName, companyID from [tblVendorDetail]  where companyID = " + comid + "";

                Db.Database.ExecuteSqlCommand(Insert1);

                string Insert2 = "Insert into [tblLoadVendorTemp] (CompanyName,  CompanyID)  Select  EmpFullName, CompanyID  from tblEmployees  where companyID = " + comid + "";

                Db.Database.ExecuteSqlCommand(Insert2);



            }


            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }

        }

        private void LoadPaymentMode()
        {
            var BankName = (from s in Db.tblModeofPayment.Where(x => x.CompanyID == comid)
                            select new { s.ModePaymentID, s.ModeofPayment }).ToList();


            ddlpaymentmode.DataTextField = "ModeofPayment";
            ddlpaymentmode.DataValueField = "ModePaymentID";
            ddlpaymentmode.DataSource = BankName;
            ddlpaymentmode.DataBind();
            ddlpaymentmode.Items.Insert(0, "Select Payment Mode");
        }

        private void LoadVendorName()
        {

            var BankName = (from s in Db.tblLoadVendorTemp.Where(x => x.CompanyID == comid)
                            select new { s.CompanyName, s.ID }).ToList();


            ddlvendor.DataTextField = "CompanyName";
            ddlvendor.DataValueField = "ID";
            ddlvendor.DataSource = BankName;
            ddlvendor.DataBind();
            ddlvendor.Items.Insert(0, "Select Vendor");


        }

        private void LoadTax()
        {
            var BankName = (from s in Db.tblTaxTypes.Where(x => x.CompanyID == comid)
                            select new { s.TaxTypes, s.TaxTypesID }).ToList();


            ddltax.DataTextField = "TaxTypes";
            ddltax.DataValueField = "TaxTypesID";
            ddltax.DataSource = BankName;
            ddltax.DataBind();
            ddltax.Items.Insert(0, "Select Tax");
        }

        private void GetValue()
        {
            var getvendorcode = (from t in Db.tblLPOAutoTable.Where(x => x.CompanyID == comid)
                                 select new LPOAutoTableList
                                 {
                                     LPOVariable = t.LPOVariable,
                                     LPONumber = t.LPONumber,

                                 }).ToArray();


            string lpo = getvendorcode[0].LPOVariable;
            decimal num = getvendorcode[0].LPONumber;

            decimal lponum = num + 1;
            string Curr = DateTime.Today.ToString("dd-MM-yyyy");
            string[] getdate = Curr.Split('-');

            string date = (getdate[0]);
            string month = (getdate[1]);
            string year = (getdate[2]);

            string lponumber = lpo + "/" + date + "/" + month + "/" + year + "/" + lponum;
            txtlponum.Value = lponumber;

            UpdateDatabase(num, lponum);

        }

        private void UpdateDatabase(decimal num, decimal lponum)
        {
          

          
           
                var AutoVendorCode = Db.tblLPOAutoTable.Where(x => x.LPONumber == num && x.CompanyID == comid).FirstOrDefault();

                AutoVendorCode.LPONumber = lponum;
                AutoVendorCode.CompanyID = comid;

                Db.Entry(AutoVendorCode).State = EntityState.Modified;

                Db.SaveChanges();

          

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }


     

        protected void btnSaveLPO_Click(object sender, EventArgs e)
        {
            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("LocalPurchaseOrder.aspx");
            }

            int lPODetailsID = 0;
            if (!string.IsNullOrEmpty(LPOID.Value))
            {
                lPODetailsID = int.Parse(LPOID.Value);
            }

            try
            {
                string lponum = txtlponotab2.Value;
                string taxtype = ddltax.SelectedItem.Text;

                decimal disc;


                decimal allamt = 0;
               


                var checks = Db.tblLPOItems.Where(x => x.LPONum == lponum && x.CompanyID == comid);

                int noofvalue = checks.Count();


                for (int i = 0; i < noofvalue; i++)
                {

                    var getvalues = (from t in Db.tblLPOItems.Where(x => x.LPONum == lponum && x.CompanyID == comid)
                                     select new LPOItemList
                                     {
                                         Amount = t.Amount,


                                     }).ToArray();

                    decimal basic = getvalues[i].Amount;


                    allamt = allamt + basic;
                }


                    var taxvalue = (from t in Db.tblTaxTypes.Where(x => x.TaxTypes == taxtype && x.CompanyID == comid)
                                     select new TaxTypeList
                                     {
                                       TaxPercent = t.TaxPercent,
                                         

                                     }).ToArray();

                    decimal taxperc = Convert.ToDecimal(taxvalue[0].TaxPercent);

                    decimal taxamt = (allamt * taxperc)/100;

                if (txtdiscount.Value == "")
                {

                    disc = 0;
                }

                else
                {
                    disc = Decimal.Parse(txtdiscount.Value);
                }

                 

                    decimal newamount = allamt - taxamt;
                     decimal newtotalamt = newamount - disc;

                var ChartHeading = Db.tblLPODetails.Where(x => x.LPOID == lPODetailsID && x.CompanyID == comid).FirstOrDefault();

                if (ChartHeading == null)
                {

                    var NewChartHead = new tblLPODetails();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.LPONum = txtlponotab2.Value;
                    NewChartHead.VendorName = ddlvendor.SelectedItem.Text;
                    NewChartHead.Date = Convert.ToDateTime(txtdate.Value);
                    NewChartHead.DeliveryDate = Convert.ToDateTime(txtdate.Value);
                    NewChartHead.TermsofPayment = txttermpayment.Value;
                    NewChartHead.ModeofPayment = ddlpaymentmode.SelectedItem.Text;
                     NewChartHead.Tax = taxamt;
                     NewChartHead.TaxType = ddltax.SelectedItem.Text;
                        NewChartHead.Comment = txtcomment.Value;
                        NewChartHead.ApprovedBy = name;
                        NewChartHead.NewAmount = newtotalamt;
                        NewChartHead.TotalAmount = allamt;
                        Db.tblLPODetails.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtlponotab2.Value ="";
                        txttermpayment.Value = "";
                        txtcomment.Value = "";
                        txtapprovedby.Value = "";
                   
                        LPOID.Value = "0";
                    companyid.Value = "0";

                    LoadTax();
                    LoadVendorName();
                    LoadPaymentMode();





                }
                else
                {


                   
                        ChartHeading.CompanyID = comid;
                        ChartHeading.LPONum = txtlponotab2.Value;
                        ChartHeading.VendorName = ddlvendor.SelectedItem.Text;
                        ChartHeading.Date = Convert.ToDateTime(txtdate.Value);
                        ChartHeading.DeliveryDate = Convert.ToDateTime(txtdate.Value);
                        ChartHeading.TermsofPayment = txttermpayment.Value;
                        ChartHeading.ModeofPayment = ddlpaymentmode.SelectedItem.Text;
                        ChartHeading.Tax = taxamt;
                        ChartHeading.TaxType = ddltax.SelectedItem.Text;
                        ChartHeading.Comment = txtcomment.Value;
                        ChartHeading.ApprovedBy = name;
                        ChartHeading.NewAmount = newtotalamt;
                        ChartHeading.TotalAmount = allamt;


                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                        txtlponotab2.Value = "";
                        txttermpayment.Value = "";
                        txtcomment.Value = "";
                        txtapprovedby.Value = "";

                        LPOID.Value = "0";
                        companyid.Value = "0";

                        LoadTax();
                        LoadVendorName();
                        LoadPaymentMode();

                      


                }


                taball = "1";
                selected_tab.Value = taball;

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }





        }

        protected void btnAdditems_Click(object sender, EventArgs e)
        {
            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("LocalPurchaseOrder.aspx");
            }

            int AdditemID = 0;
            if (!string.IsNullOrEmpty(ItemID.Value))
            {
                AdditemID = int.Parse(ItemID.Value);
            }

            try
            {

                decimal amt = 0;

                if (txtunit.Value =="" || txtquantity.Value =="")

                {

                    txtquantity.Value = "1";
                    amt = decimal.Parse(txtamount.Value);


                    txtunit.Value = txtamount.Value;
                }

                else
                {
                    decimal Unit = decimal.Parse(txtunit.Value);
                    int quantity = int.Parse(txtquantity.Value);

                     amt = Unit * quantity;

                }

             

                var ChartHeading = Db.tblLPOItems.Where(x => x.LPOItemID == AdditemID && x.CompanyID == comid).FirstOrDefault();

                if (ChartHeading == null)
                {

                    var NewChartHead = new tblLPOItems();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.LPONum = txtlponum.Value;
                    NewChartHead.Items = txtitem.Value;
                    NewChartHead.Description = txtdescription.Value;
                    NewChartHead.UnitPrice = decimal.Parse(txtunit.Value);
                    NewChartHead.Quantity = int.Parse(txtquantity.Value);
                    NewChartHead.Amount = amt;


                    Db.tblLPOItems.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtlponotab2.Value = txtlponum.Value;
                    txtitem.Value = "";
                    txtdescription.Value = "";
                    txtunit.Value = "";
                    txtquantity.Value = "";
                    txtamount.Value = "";
                    ItemID.Value = "0";
                    companyid.Value = "0";

                    LoadTax();
                    LoadVendorName();
                    LoadPaymentMode();





                }
                else
                {

                   
                    ChartHeading.CompanyID = comid;
                    ChartHeading.LPONum = txtlponum.Value;
                    ChartHeading.Items = txtitem.Value;
                    ChartHeading.Description = txtdescription.Value;
                    ChartHeading.UnitPrice = decimal.Parse(txtunit.Value);
                    ChartHeading.Quantity = int.Parse(txtquantity.Value);
                    ChartHeading.Amount = amt;


                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtlponotab2.Value = txtlponum.Value;
                    txtitem.Value = "";
                    txtdescription.Value = "";
                    txtunit.Value = "";
                    txtquantity.Value = "";
                    txtamount.Value = "";
                    ItemID.Value = "0";
                    companyid.Value = "0";

                    LoadTax();
                    LoadVendorName();
                    LoadPaymentMode();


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

        protected void ddlpaymentmode_SelectedIndexChanged(object sender, EventArgs e)
        {
            txttermpayment.Value = ddlpaymentmode.SelectedItem.Text;

            taball = "1";
            selected_tab.Value = taball;
        }
    }
}