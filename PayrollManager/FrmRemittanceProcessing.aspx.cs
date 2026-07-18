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
    public partial class FrmRemittanceProcessing : System.Web.UI.Page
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

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }

        private void LoadGridview1()
        {

            try
            {

                var category = (from t in Db.tblRemittanceProcessing.Where(d => d.CompanyID == comid)
                                select new
                                {
                                    t.DeductionType,
                                    t.DateBetween,
                                    t.DateAnd,
                                    t.SupplierCategory,
                                    t.AccountingPoint,
                                    t.SupplierName,
                                    t.PayingBank,
                                    t.RemittanceHome,
                                    t.AccountingPoint2,
                                    t.AccountingUnit,
                                    t.RemitAmount,
                                    t.Remarks,

                                }).ToList();


                GridView1.DataSource = category;
                GridView1.DataBind();


            }
            catch (Exception e)
            {
                throw;
            }

        }
        private void LoadGridview2()
        {

            try
            {

                var category = (from t in Db.tblRemittanceProcessing.Where(d => d.CompanyID == comid)
                                select new
                                {
                                    t.DeductionType,
                                    t.DateBetween,
                                    t.DateAnd,
                                    t.SupplierCategory,
                                    t.AccountingPoint,
                                    t.SupplierName,
                                    t.PayingBank,
                                    t.RemittanceHome,
                                    t.AccountingPoint2,
                                    t.AccountingUnit,
                                    t.RemitAmount,
                                    t.Remarks,

                                }).ToList();


                GridView2.DataSource = category;
                GridView2.DataBind();


            }
            catch (Exception e)
            {
                throw;
            }

        }

        protected void ddldeductiontype_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

       
     

        protected void additemtolist_Click(object sender, EventArgs e)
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

        protected void RemoveSelectedItem_Click(object sender, EventArgs e)
        {

        }
    }
}