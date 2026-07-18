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
    public partial class CreditorPaymentProcessing : System.Web.UI.Page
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
                    LoadGridview1();
                    LoadGridview2();

                }

            }
        }

        private void LoadGridview2()
        {
            try
            {

                var category = (from t in Db.tblCreditorPaymentProcessing.Where(d => d.CompanyID == comid)
                                select new 
                                {
                                    t.ReferenceNo,
                                    t.PayeeName,
                                    t.Description,
                                    t.AmountPayable,
                                    t.Balance,
                                    t.PayeeBankName,
                                    t.PayeeAccountNo,
                                    t.PayeeSortCode,
                                    t.Amount,
                                    t.PaymentMode,
                                   

                                }).ToList();


                GridView2.DataSource = category;
                GridView2.DataBind();


            }
            catch (Exception e)
            {
                throw;
            }



        }

        private void LoadGridview1()
        {

            try
            {

                var category = (from t in Db.tblCreditorPaymentProcessing.Where(d => d.CompanyID == comid)
                                select new
                                {
                                    t.ReferenceNo,
                                    t.PayeeName,
                                    t.Description,
                                    t.AmountPayable,
                                    t.Balance,
                                    t.PayeeBankName,
                                    t.PayeeAccountNo,
                                    t.PayeeSortCode,
                                    t.Amount,
                                    t.PaymentMode,


                                }).ToList();


                GridView1.DataSource = category;
                GridView1.DataBind();


            }
            catch (Exception e)
            {
                throw;
            }

        }

        protected void ddlreference_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlbankname_SelectedIndexChanged(object sender, EventArgs e)
        {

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

        protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GridView2_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GridView2_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

        }
    }
}