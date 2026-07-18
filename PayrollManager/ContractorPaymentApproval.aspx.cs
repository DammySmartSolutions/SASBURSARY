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
    public partial class ContractorPaymentApproval : System.Web.UI.Page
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
                PayrollEntities SqlDb = new PayrollEntities();


                ////  string cate = "select distinct A.CPPNumber,A.Date, A.SupplierName, B.Description from tblContractorProcessingDetails A " +
                ////          "      inner join tblContractorPayFinalAcct B " +
                ////            "     on A.CPPNumber = B.CPPNumber " +
                ////             "    where A.CompanyID = " + comid + " and B.CompanyID = " + comid + " ";


                ////var category =  SqlDb.Database.ExecuteSqlCommand(cate);


                var category = (from t in Db.tblContractorProcessingDetails.Where(d => d.CompanyID == comid)
                                select new
                                {
                                    t.CPPNumber,
                                    t.Date,
                                    t.SupplierName,

                                }).ToList();


                GridView1.DataSource = category;
                GridView1.DataBind();


            }
            catch (Exception e)
            {
                throw;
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

        protected void Chkcheckall_CheckedChanged(object sender, EventArgs e)
        {
            bool p = Chkcheckall.Checked;
            foreach (GridViewRow row in GridView1.Rows)
            {
                CheckBox Chkcheckall = (CheckBox)row.FindControl("chkboxAll");
                Chkcheckall.Checked = p;

            }
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            LoadGridview1();
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {

        }
    }
}