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
    public partial class InvoiceCodingFinalApproval : System.Web.UI.Page
    {

        int comid;
        string name;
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
                name = Session["Name"].ToString();

                if (!IsPostBack)
                {
                    LoadGridview1();

                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());



                }


            }


        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }


        private void LoadGridview1()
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

        protected void Chkcheckall_CheckedChanged(object sender, EventArgs e)
        {
            bool p = Chkcheckall.Checked;
            foreach (GridViewRow row in GridView1.Rows)
            {
                CheckBox Chkcheckall = (CheckBox)row.FindControl("chkboxAll");
                Chkcheckall.Checked = p;

            }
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

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {

            GridView1.PageIndex = e.NewPageIndex;
            LoadGridview1();
        }

        protected void btnpost_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("InvoiceCodingFinalApproval.aspx");
            }

            try
            {

                string codeno;


                int checkedRowCount = 0;
                foreach (GridViewRow row in GridView1.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        CheckBox chkSelect = (CheckBox)row.FindControl("chkboxAll");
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
                    CheckBox Chkcheckall = (CheckBox)row.FindControl("chkboxAll");


                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        CheckBox chkRow = (row.Cells[0].FindControl("chkboxAll") as CheckBox);


                        if (chkRow.Checked == true)
                        {
                             codeno = row.Cells[1].Text;


                            string insert;
                            string Clearedby = "none";

                            insert = "INSERT INTO tblAuditInvoices(   " +

            "AccountingPoint,Description,Date,Amount,DebitedAccount,SupplierName,DescriptionReadonly,InvoiceAmount,InvoiceDate,CodeDate,InvoiceNumber,LPOnum,LPOnum2,  " +
            "LPOAmt,Dept,NetPay,CompanyID,InvoiceCodeNumber,AccountCode,ApprovedBy,Faculty,Status, AuditedBy)  " +

            "select AccountingPoint,Description,Date,Amount,DebitedAccount,SupplierName,DescriptionReadonly,InvoiceAmount,InvoiceDate,CodeDate,InvoiceNumber,LPOnum,LPOnum2,  " +
            "LPOAmt,Dept,NetPay,CompanyID,InvoiceCodeNumber,AccountCode,ApprovedBy,Faculty,Status,AuditedBy = '" + Clearedby + "' from tblInvoiceCoding where CompanyID =  " + comid + " and InvoiceCodeNumber = '" + codeno + "' ";


                            string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                            SqlConnection con = new SqlConnection(consString);
                            SqlCommand cmd = new SqlCommand(insert, con);
                            con.Open();
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                            con.Close();


                            Db.Database.ExecuteSqlCommand("Delete from tblInvoiceCoding where CompanyID = " + comid + " and InvoiceCodeNumber = '" + codeno + "' ");
                            Db.SaveChanges();

                       
                        }
                            else { }
                       
                    }
                }

                }
                ShowMessage("Invoice Posted Successfully!");
                LoadGridview1();



            }

            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }


        }

        protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GridView2_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GridView2_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void GridView2_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {

        }

        protected void btndisplay_Click(object sender, EventArgs e)
        {

        }


        private void ShowMessage(string Message)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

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


            GridView1.DataSource = category;
            GridView1.DataBind();
        }
    }
}