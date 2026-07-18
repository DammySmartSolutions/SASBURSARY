using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PayrollManager.Models;
using System.Data.Entity;
using System.IO;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Configuration;

namespace PayrollManager
{
    public partial class InvoiceCoding : System.Web.UI.Page
    {

        int comid;
        string loginname;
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
                loginname = Session["Name"].ToString();

                if (!IsPostBack)
                {
                    LoadLPO();
                    LoadAccountingPoint();
                    LoadDebitedAccount();
                    LoadCodeNum();
                    LoadDeductionType();
                    LoadFaculty();
                    LoadDept();
                    LoadGridview();
                    LoadInvoiceGridView();
                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                }

            }
        }

        private void LoadInvoiceGridView()
        {

            try
            {





                var category = (from t in Db.tblInvoiceCoding.Where(d => d.CompanyID == comid).OrderByDescending(d => d.InvoiceCodingID)
                                select new
                                {
                                    t.Amount,
                                    t.CompanyID,
                                    t.AccountCode,
                                    t.AccountingPoint,
                                    t.ApprovedBy,
                                    t.CodeDate,
                                    t.Date,
                                    t.DebitedAccount,
                                    t.Dept,
                                    t.Description,
                                    t.DescriptionReadonly,
                                    t.Faculty,
                                    t.InvoiceAmount,
                                    t.InvoiceCodeNumber,
                                    t.InvoiceCodingID,
                                    t.InvoiceDate,
                                    t.InvoiceNumber,
                                    t.LPOAmt,
                                    t.LPOnum,
                                    t.LPOnum2,
                                    t.NetPay,
                                    t.SupplierName,
                             


                                }).ToList();


                GridView2.DataSource = category;
                GridView2.DataBind();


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

        private void LoadCodeNum()
        {

            var getvendorcode = (from t in Db.tblInvoiceCodingAutoTable.Where(x => x.CompanyID == comid)
                                 select new InvoiceCodingAutoTable
                                 {
                                     InvoiceCodingVariable = t.InvoiceCodingVariable,
                                     InvoiceNO = t.InvoiceNO,
                                     CompanyID = t.CompanyID,
                                     InvoiceCodingID = t.InvoiceCodingID,
                                     
                                 }).ToArray();


            string lpo = getvendorcode[0].InvoiceCodingVariable;
            decimal num = getvendorcode[0].InvoiceNO;

            decimal lponum = num + 1;
            string Curr = DateTime.Today.ToString("dd-MM-yyyy");
            string[] getdate = Curr.Split('-');

            string date = (getdate[0]);
            string month = (getdate[1]);
            string year = (getdate[2]);

            string lponumber = lpo + "/" + date + "/" + month + "/" + year + "/" + lponum;
            Codeno.Value = lponumber;

            UpdateDatabase(num, lponum);
        }


        private void UpdateDatabase(decimal num, decimal lponum)
        {




            var AutoVendorCode = Db.tblInvoiceCodingAutoTable.Where(x => x.InvoiceNO == num && x.CompanyID == comid).FirstOrDefault();

            AutoVendorCode.InvoiceNO = lponum;
            AutoVendorCode.CompanyID = comid;

            Db.Entry(AutoVendorCode).State = EntityState.Modified;

            Db.SaveChanges();



        }




        private void LoadFaculty()
        {

            var BankName = (from s in Db.tblFaculty.Where(x => x.CompanyId == comid)
                            select new { s.FacultyName, s.FacultyID }).ToList();


            ddlfaculty.DataTextField = "FacultyName";
            ddlfaculty.DataValueField = "FacultyID";
            ddlfaculty.DataSource = BankName;
            ddlfaculty.DataBind();
            ddlfaculty.Items.Insert(0, "Select Faculty");
        }



        private void LoadDept()
        {

            var BankName = (from s in Db.tblDept.Where(x => x.CompanyID == comid)
                            select new { s.DeptName, s.DeptID }).ToList();


            ddldept.DataTextField = "DeptName";
            ddldept.DataValueField = "DeptID";
            ddldept.DataSource = BankName;
            ddldept.DataBind();
            ddldept.Items.Insert(0, "Select Dept");
        }

        private void LoadDeductionType()
        {

            var BankName = (from s in Db.tblTaxTypes.Where(x => x.CompanyID == comid)
                            select new { s.TaxTypes, s.TaxTypesID }).ToList();


            ddldeducttype.DataTextField = "TaxTypes";
            ddldeducttype.DataValueField = "TaxTypesID";
            ddldeducttype.DataSource = BankName;
            ddldeducttype.DataBind();
            ddldeducttype.Items.Insert(0, "Select Deduction Type");

        }

        private void LoadDebitedAccount()
        {
            var BankName = (from s in Db.tblChartofAccountRealTable.Where(x => x.COMPANYID == comid)
                            select new { s.ACCOUNTNAME, s.ACCOUNTNO }).ToList();


            ddldebitedaccount.DataTextField = "ACCOUNTNAME";
            ddldebitedaccount.DataValueField = "ACCOUNTNO";
            ddldebitedaccount.DataSource = BankName;
            ddldebitedaccount.DataBind();
            ddldebitedaccount.Items.Insert(0, "Select Account to Debit");
        }

        private void LoadAccountingPoint()
        {
            var BankName = (from s in Db.tblAccountingPoint.Where(x => x.CompanyID == comid)
                            select new { s.AccountingPoint, s.AccountingPointID }).ToList();


            ddlaccountingpoint.DataTextField = "AccountingPoint";
            ddlaccountingpoint.DataValueField = "AccountingPointID";
            ddlaccountingpoint.DataSource = BankName;
            ddlaccountingpoint.DataBind();
            ddlaccountingpoint.Items.Insert(0, "Select Accounting Point");
        }

        private void LoadLPO()
        {

            var BankName = (from s in Db.tblInvoiceRegistration.Where(x=>x.CompanyID == comid).OrderByDescending(x=>x.InvoiceRegistrationID)
                            select new { s.LPO, s.InvoiceRegistrationID }).ToList();


            ddlLpo.DataTextField = "LPO";
            ddlLpo.DataValueField = "InvoiceRegistrationID";
            ddlLpo.DataSource = BankName;
            ddlLpo.DataBind();
            ddlLpo.Items.Insert(0, "Select LPO Number");


        }

        protected void ddlLpo_SelectedIndexChanged(object sender, EventArgs e)
        {

            var lpodetails = (from t in Db.tblInvoiceRegistration.Where(x => x.LPO == ddlLpo.SelectedItem.Text && x.CompanyID == comid)
                            select new InvoiceRegistrationList
                            {
                                Description = t.Description,
                               OriginalAmount = t.OriginalAmount,
                               SupplierName = t.SupplierName,
                              // InvoiceAmount = t.InvoiceAmount,
                              InvoiceDate =  t.InvoiceDate,
                              PurchaseInvoiceNo = t.PurchaseInvoiceNo,
                              LPO = t.LPO,

                              }).ToArray();


           txtdescription.Value = lpodetails[0].Description;
            txtdescription2.Value = txtdescription.Value;
            txtamount.Value = Convert.ToString(lpodetails[0].OriginalAmount);
            txtsuppliername.Value = lpodetails[0].SupplierName;
            txtinvoiceamt.Value = Convert.ToString(lpodetails[0].OriginalAmount);
            txtinvoicedate.Value = Convert.ToDateTime(lpodetails[0].InvoiceDate).ToString("yyyy-MM-dd");
            txtinvoiceno.Value = lpodetails[0].PurchaseInvoiceNo;
            txtlpo.Value = lpodetails[0].LPO;
            txtnetpay.Value = Convert.ToString(lpodetails[0].OriginalAmount);

            LoadGridview();


        }

      

        protected void ddldeducttype_SelectedIndexChanged(object sender, EventArgs e)
        {
            var lpodetails = (from t in Db.tblTaxTypes.Where(x => x.TaxTypes == ddldeducttype.SelectedItem.Text && x.CompanyID == comid)
                              select new TaxTypeList
                              {
                                  TaxTypes = t.TaxTypes,
                                  TaxPercent = t.TaxPercent,
                                
                              }).ToArray();


            txtdeduct.Value = Convert.ToString(lpodetails[0].TaxPercent);
        }

        protected void btnDeduction_ServerClick(object sender, EventArgs e)
        {

            decimal deduction = decimal.Parse(txtdeduct.Value);
            decimal invoiceamt = decimal.Parse(txtnetpay.Value);

            try
            {

                decimal deduct = (deduction * invoiceamt) / 100;
                decimal netpay = invoiceamt - deduct;
                txtnetpay.Value = Convert.ToString(netpay);

                var allowscale = Db.tblInvoiceCodingDeduction.Where(x => x.CompanyID == comid && x.LPONum == ddlLpo.SelectedItem.Text && x.DeductionType == ddldeducttype.SelectedItem.Text).FirstOrDefault();

                if (allowscale == null)
                {
                    var Newsalaryscale = new tblInvoiceCodingDeduction();


                    Newsalaryscale.Amount = deduct;
                    Newsalaryscale.CompanyID = comid;
                    Newsalaryscale.Deduction = Double.Parse(txtdeduct.Value);
                    Newsalaryscale.DeductionType = ddldeducttype.SelectedItem.Text;
                    Newsalaryscale.LPONum = ddlLpo.SelectedItem.Text;

                    Db.tblInvoiceCodingDeduction.Add(Newsalaryscale);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                }



                else
                {

                    allowscale.Amount = deduct;
                    allowscale.CompanyID = comid;
                    allowscale.Deduction = Double.Parse(txtdeduct.Value);
                    allowscale.DeductionType = ddldeducttype.SelectedItem.Text;
                    allowscale.LPONum = ddlLpo.SelectedItem.Text;

                    Db.Entry(allowscale).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    
                }


                LoadGridview();

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }

        }

        private void LoadGridview()
        {

            try
            {





                var category = (from t in Db.tblInvoiceCodingDeduction.Where(d => d.CompanyID == comid  && d.LPONum == ddlLpo.SelectedItem.Text)
                                select new
                                {
                                    t.Amount,
                                    t.CompanyID,
                                    t.Deduction,
                                    t.DeductionType,
                                    t.LPONum,
                                    t.ID,


                                }).ToList();


                GridView1.DataSource = category;
                GridView1.DataBind();


            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }


        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                foreach (Button button in e.Row.Cells[4].Controls.OfType<Button>())
                {
                    if (button.CommandName == "Delete")
                    {
                        button.Attributes["onclick"] = "if(!confirm('Do you want to delete this row?')){ return false; };";
                    }
                }
            }

        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            { 
         //   int id = int.Parse(GridView1.SelectedRow.Cells[3].Text);


             
                int id = int.Parse(GridView1.Rows[e.RowIndex].Cells[3].Text);
                decimal amt = decimal.Parse(GridView1.Rows[e.RowIndex].Cells[2].Text);

                Db.Database.ExecuteSqlCommand("Delete from tblInvoiceCodingDeduction where CompanyID = " + comid + " and ID= " + id + " ");
                 Db.SaveChanges();

                decimal netpay = decimal.Parse(txtnetpay.Value);

                decimal total = amt + netpay;

                txtnetpay.Value = Convert.ToString(total);

                ShowMessage("Deduction Deleted!!!");

                LoadGridview();
            }

            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }



        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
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

                Response.Redirect("InvoiceCoding.aspx");
            }




            var allowscale = Db.tblInvoiceCoding.Where(x => x.CompanyID == comid &&  x.LPOnum == ddlLpo.SelectedItem.Text).FirstOrDefault();



            try
            {
                if (allowscale == null)
                {
                    var Newsalaryscale = new tblInvoiceCoding();


                    Newsalaryscale.LPOnum = ddlLpo.SelectedItem.Text;
                    Newsalaryscale.AccountingPoint = ddlaccountingpoint.SelectedItem.Text;
                    Newsalaryscale.Description = txtdescription.Value;
                    Newsalaryscale.Date = DateTime.Parse(txtdate.Value);
                    Newsalaryscale.Amount = decimal.Parse(txtamount.Value);
                    Newsalaryscale.DebitedAccount= ddldebitedaccount.SelectedItem.Text;
                    Newsalaryscale.AccountCode = ddldebitedaccount.SelectedItem.Value; 
                    Newsalaryscale.SupplierName = txtsuppliername.Value;
                    Newsalaryscale.DescriptionReadonly = txtdescription2.Value;
                    Newsalaryscale.InvoiceAmount = decimal.Parse(txtinvoiceamt.Value);
                    Newsalaryscale.InvoiceDate = DateTime.Parse(txtinvoicedate.Value);
                    Newsalaryscale.CodeDate = DateTime.Parse(txtdatecode.Value);

                    Newsalaryscale.InvoiceNumber = txtinvoiceno.Value;
                    Newsalaryscale.LPOnum2 = txtlpo.Value;
                    Newsalaryscale.Faculty = ddlfaculty.SelectedItem.Text;
                    Newsalaryscale.Dept = ddldept.SelectedItem.Text;
                    Newsalaryscale.ApprovedBy = loginname;
                    Newsalaryscale.CompanyID = comid;
                    Newsalaryscale.InvoiceCodeNumber = Codeno.Value;
                    Newsalaryscale.NetPay = decimal.Parse(txtnetpay.Value);
                    Newsalaryscale.Status = "Not Yet Posted";

                    Db.tblInvoiceCoding.Add(Newsalaryscale);
                    Db.SaveChanges();
                    ShowMessage("Successful");


                    LoadLPO();
                    LoadAccountingPoint();
                    LoadDebitedAccount();
                    LoadCodeNum();
                    LoadDeductionType();
                    LoadFaculty();
                    LoadDept();
                    LoadGridview();
                    LoadInvoiceGridView();

                }
                else
                {


                    allowscale.LPOnum = ddlLpo.SelectedItem.Text;
                    allowscale.AccountingPoint = ddlaccountingpoint.SelectedItem.Text;
                    allowscale.Description = txtdescription.Value;
                    allowscale.Date = DateTime.Parse(txtdate.Value);
                    allowscale.Amount = decimal.Parse(txtamount.Value);
                    allowscale.DebitedAccount = ddldebitedaccount.SelectedItem.Text;
                    allowscale.AccountCode = ddldebitedaccount.SelectedItem.Value;
                    allowscale.SupplierName = txtsuppliername.Value;
                    allowscale.DescriptionReadonly = txtdescription2.Value;
                    allowscale.InvoiceAmount = decimal.Parse(txtinvoiceamt.Value);
                    allowscale.InvoiceDate = DateTime.Parse(txtinvoicedate.Value);
                    allowscale.CodeDate = DateTime.Parse(txtdatecode.Value);

                    allowscale.InvoiceNumber = txtinvoiceno.Value;

                    allowscale.Faculty = ddlfaculty.SelectedItem.Text;
                    allowscale.Dept = ddldept.SelectedItem.Text;
                    allowscale.ApprovedBy = loginname;
                    allowscale.CompanyID = comid;
                    allowscale.InvoiceCodeNumber = Codeno.Value;
                    allowscale.LPOnum2 = txtlpo.Value;
                    allowscale.NetPay = decimal.Parse(txtnetpay.Value);
                    allowscale.Status = "Not Yet Posted";
                    Db.Entry(allowscale).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                   ShowMessage("Successful");

                    LoadLPO();
                    LoadAccountingPoint();
                    LoadDebitedAccount();
                    LoadCodeNum();
                    LoadDeductionType();
                    LoadFaculty();
                    LoadDept();
                    LoadGridview();
                    LoadInvoiceGridView();


                }
           

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }

        }

        protected void ddlfaculty_SelectedIndexChanged(object sender, EventArgs e)
        {


            var BankName = (from s in Db.tblDept.Where(x => x.CompanyID == comid && x.FacultyName == ddlfaculty.SelectedItem.Text)
                            select new { s.DeptName, s.DeptID }).ToList();


            ddldept.DataTextField = "DeptName";
            ddldept.DataValueField = "DeptID";
            ddldept.DataSource = BankName;
            ddldept.DataBind();
            ddldept.Items.Insert(0, "Select Dept");
        }


        private void ShowMessage(string Message)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

        }

        protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
        {
         
            string lpo = GridView2.SelectedRow.Cells[2].Text;
            LoadControlValues(lpo);



        }

        private void LoadControlValues(string lpo)
        {
            try
            {





                var category = (from t in Db.tblInvoiceCoding.Where(d => d.CompanyID == comid && d.LPOnum == lpo)
                                select new
                                {
                                    t.Amount,
                                    t.CompanyID,
                                    t.AccountCode,
                                    t.AccountingPoint,
                                    t.ApprovedBy,
                                    t.CodeDate,
                                    t.Date,
                                    t.DebitedAccount,
                                    t.Dept,
                                    t.Description,
                                    t.DescriptionReadonly,
                                    t.Faculty,
                                    t.InvoiceAmount,
                                    t.InvoiceCodeNumber,
                                    t.InvoiceCodingID,
                                    t.InvoiceDate,
                                    t.InvoiceNumber,
                                    t.LPOAmt,
                                    t.LPOnum,
                                    t.LPOnum2,
                                    t.NetPay,
                                    t.SupplierName,
                                    t.Status,



                                }).ToArray();

                ddlLpo.SelectedItem.Text = (category[0].LPOnum);
                ddlaccountingpoint.SelectedItem.Text = (category[0].AccountingPoint);
                txtdescription2.Value= (category[0].Description);
                txtdate.Value = Convert.ToDateTime(category[0].Date).ToString("yyyy-MM-dd");
                txtamount.Value = Convert.ToString (category[0].Amount);
                ddldebitedaccount.SelectedItem.Text = category[0].DebitedAccount;
                ddlfaculty.SelectedItem.Text = category[0].Faculty;
                txtsuppliername.Value = category[0].SupplierName;
                txtdescription.Value = (category[0].DescriptionReadonly);
                txtinvoiceamt.Value = Convert.ToString(category[0].InvoiceAmount);
                txtinvoicedate.Value = Convert.ToDateTime(category[0].InvoiceDate).ToString("yyyy-MM-dd");
                txtdatecode.Value = Convert.ToDateTime(category[0].CodeDate).ToString("yyyy-MM-dd");
                txtinvoiceno.Value = (category[0].InvoiceNumber);
                txtlpo.Value = (category[0].LPOnum2);
                    ddldept.SelectedItem.Text = (category[0].Dept);
                txtnetpay.Value = Convert.ToString(category[0].NetPay);

                string lponum = (category[0].LPOnum);
                LoadDeductionCharges(lponum);
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }
        }

        private void LoadDeductionCharges(string lponum)
        {
            try
            {





                var category = (from t in Db.tblInvoiceCodingDeduction.Where(d => d.CompanyID == comid && d.LPONum == lponum)
                                select new
                                {
                                    t.Amount,
                                    t.CompanyID,
                                    t.Deduction,
                                    t.DeductionType,
                                    t.LPONum,
                                    t.ID,


                                }).ToList();


                GridView1.DataSource = category;
                GridView1.DataBind();


            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }
        }

        protected void GridView2_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GridView2_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void GridView2_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView2.PageIndex = e.NewPageIndex;
            LoadInvoiceGridView();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string lponum = txtsearchlpo.Value.Trim();


            var category = (from t in Db.tblInvoiceCoding.Where(d => d.CompanyID == comid && d.LPOnum == lponum)
                            select new
                            {
                                t.Amount,
                                t.CompanyID,
                                t.AccountCode,
                                t.AccountingPoint,
                                t.ApprovedBy,
                                t.CodeDate,
                                t.Date,
                                t.DebitedAccount,
                                t.Dept,
                                t.Description,
                                t.DescriptionReadonly,
                                t.Faculty,
                                t.InvoiceAmount,
                                t.InvoiceCodeNumber,
                                t.InvoiceCodingID,
                                t.InvoiceDate,
                                t.InvoiceNumber,
                                t.LPOAmt,
                                t.LPOnum,
                                t.LPOnum2,
                                t.NetPay,
                                t.SupplierName,
                                t.Status,
                            }).ToList();


            GridView2.DataSource = category;
            GridView2.DataBind();
        }
    }
}