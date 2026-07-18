using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PayrollManager.Models;
using System.Data.Entity;
using Stimulsoft.Report;
using Stimulsoft.Report.Web;
using System.Configuration;

namespace PayrollManager
{
    public partial class BudgetDetailsExpenditure : System.Web.UI.Page
    {
        int comid;
        PayrollEntities Db = new PayrollEntities();
        private string Connectionstring;
        private string ReportName;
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

                    LoadBudgetYear();
                    LoadFaculty();

                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                }

            }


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

        private void LoadBudgetYear()
        {

            var BankName = (from s in Db.tblBudgetYear.Where(x => x.CompanyID == comid)
                            select new { s.Year, }).ToList();


            ddlbudgetyear.DataTextField = "Year";
            ddlbudgetyear.DataValueField = "Year";
            ddlbudgetyear.DataSource = BankName;
            ddlbudgetyear.DataBind();
            ddlbudgetyear.Items.Insert(0, "Select Year");

        }



        protected void ddlfaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            string faculty = ddlfaculty.SelectedItem.Text;

            var BankName = (from s in Db.tblDept.Where(x => x.CompanyID == comid && x.FacultyName == faculty)
                            select new { s.DeptID, s.DeptName }).ToList();


            ddlDept.DataTextField = "DeptName";
            ddlDept.DataValueField = "DeptID";
            ddlDept.DataSource = BankName;
            ddlDept.DataBind();
            ddlDept.Items.Insert(0, "Select Dept");



        }

        protected void btnPreview_Click(object sender, EventArgs e)
        {

        }
    }
}