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

    public partial class InvoiceClearance : System.Web.UI.Page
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
                  
                    LoadDeductions();
                    LoadDetails();
                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                }

            }
        }

        private void LoadDetails()
        {
            try
            {





                var category = (from t in Db.tblAuditInvoices.Where(d => d.CompanyID == comid).OrderByDescending(x => x.AuditInvoiceCodingID)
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
                                    t.AuditInvoiceCodingID,
                                    t.InvoiceDate,
                                    t.InvoiceNumber,
                                    t.LPOAmt,
                                    t.LPOnum,
                                    t.LPOnum2,
                                    t.NetPay,
                                    t.SupplierName,
                                    t.AuditedBy,
                                    t.Status,



                                }).ToList();


                GridView1.DataSource = category;
                GridView1.DataBind();


            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }



        }

        private void LoadDeductions()
        {



            try
            {


                string lpo = "none";


                var category = (from t in Db.tblInvoiceCodingDeduction.Where(d => d.CompanyID == comid && d.LPONum == lpo)
                                select new
                                {
                                    t.Amount,
                                    t.CompanyID,
                                    t.Deduction,
                                    t.DeductionType,
                                    t.LPONum,
                                    t.ID,


                                }).ToList();


                GridView2.DataSource = category;
                GridView2.DataBind();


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

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }

        protected void btnProcess_Click(object sender, EventArgs e)
        {
            if (rdnApprove.Checked == true && rdnReject.Checked == true)
            {
                ShowMessage("You Can't Select both Approve and DisApprove!");
                return;

            }

            else if (rdnApprove.Checked == false && rdnReject.Checked == false)
            {
                ShowMessage("Select one of the options, either Approve or DisApprove!");
                return;
            }


            else { }
            try
            {
                string lponum;
                string status = "Cleared";



                int checkedRowCount = 0;
                foreach (GridViewRow row in GridView1.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        CheckBox chkSelect = (CheckBox)row.FindControl("chkSelect");
                        if (chkSelect.Checked)
                        {
                            checkedRowCount++;
                        }
                    }
                }


                if (checkedRowCount == 0)
                {

                    ShowMessage("Row not Selected!");
                    return;

                }


                else
                {

                    foreach (GridViewRow row in GridView1.Rows)
                    {

                        if (row.RowType == DataControlRowType.DataRow)
                        {
                            CheckBox chkRow = (row.Cells[0].FindControl("chkSelect") as CheckBox);



                            if (chkRow.Checked == true)

                            {

                                if (rdnApprove.Checked == true)
                                {

                                    lponum = row.Cells[2].Text;

                                    var AutoVendorCode = Db.tblAuditInvoices.Where(x => x.LPOnum == lponum && x.CompanyID == comid).FirstOrDefault();

                                    AutoVendorCode.AuditedBy = loginname;
                                    AutoVendorCode.Status = status;

                                    Db.Entry(AutoVendorCode).State = EntityState.Modified;

                                    Db.SaveChanges();

                                    ShowMessage("Invoice Cleared");
                                    rdnApprove.Checked = false;
                                    LoadDeductions();
                                    LoadDetails();

                                }

                                else
                                {
                                    string insert;
                                    string Status = "Rejected";

                                    lponum = row.Cells[2].Text;

                                    insert = "INSERT INTO tblInvoiceCoding (" +

                    "AccountingPoint,Description,Date,Amount,DebitedAccount,SupplierName,DescriptionReadonly,InvoiceAmount,InvoiceDate,CodeDate,InvoiceNumber,LPOnum,LPOnum2,  " +
                    "LPOAmt,Dept,NetPay,CompanyID,InvoiceCodeNumber,AccountCode,ApprovedBy,Faculty,Status)  " +

                    "select AccountingPoint,Description,Date,Amount,DebitedAccount,SupplierName,DescriptionReadonly,InvoiceAmount,InvoiceDate,CodeDate,InvoiceNumber,LPOnum,LPOnum2,  " +
                    "LPOAmt,Dept,NetPay,CompanyID,InvoiceCodeNumber,AccountCode,ApprovedBy,Faculty,Status = '" + Status + "' from tblAuditInvoices where CompanyID =  " + comid + " and LPOnum = '" + lponum + "' ";


                                    string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                                    SqlConnection con = new SqlConnection(consString);
                                    SqlCommand cmd = new SqlCommand(insert, con);
                                    con.Open();
                                    cmd.CommandTimeout = 0;
                                    cmd.ExecuteNonQuery();
                                    con.Close();


                                    Db.Database.ExecuteSqlCommand("Delete from tblAuditInvoices where CompanyID = " + comid + " and LPOnum = '" + lponum + "' ");
                                    Db.SaveChanges();

                                    ShowMessage("Invoice Rejected");
                                    rdnReject.Checked = false;
                                    LoadDeductions();
                                    LoadDetails();

                                }


                            }
                        }




                    }

                }

            }

            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }

        }
        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {

            try {
                string lponum;
                foreach (GridViewRow row in GridView1.Rows)
                {

                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        CheckBox chkRow = (row.Cells[0].FindControl("chkSelect") as CheckBox);


                        if (chkRow.Checked == true)
                        {
                            lponum = row.Cells[2].Text;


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


                            GridView2.DataSource = category;
                            GridView2.DataBind();



                        }
                       
                    }

                }

            }

            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }

        }
        protected void GridView2_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {

        }

        protected void GridView2_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GridView2_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            LoadDetails();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}