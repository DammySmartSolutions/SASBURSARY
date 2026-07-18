using PayrollManager.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PayrollManager
{
    public partial class BudgetYear : System.Web.UI.Page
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
                    loadstartmonth();
                    loadendmonth();

                }


                string target = Request.Form["Action"];
                if (target == "Save")
                {
                    Save();
                }


            }



        }

        private void loadendmonth()
        {
            var allow = (from s in Db.tblmonth
                         select new { s.ID , s.Month }).ToList();


            ddlend.DataTextField = "Month";
            ddlend.DataValueField = "ID";
            ddlend.DataSource = allow;
            ddlend.DataBind();
            ddlend.Items.Insert(0, "--Select Month--");
        }

        private void loadstartmonth()
        {
            var allow = (from s in Db.tblmonth
                         select new { s.ID, s.Month }).ToList();


            ddlstart.DataTextField = "Month";
            ddlstart.DataValueField = "ID";
            ddlstart.DataSource = allow;
            ddlstart.DataBind();
            ddlstart.Items.Insert(0, "--Select Month--");
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }




        private void Save()
        {


            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("BudgetYear.aspx");
            }





            int accountingID = 0;
            if (!string.IsNullOrEmpty(budgetid.Value))
            {
                accountingID = int.Parse(budgetid.Value);
            }





            var acctquery = Db.tblBudgetYear.Where(x => x.BudgetYearID == accountingID && x.CompanyID == comid).FirstOrDefault();
            try
            {
                if (acctquery == null)
                {

                    var NewEmpClass = new tblBudgetYear();
                    NewEmpClass.StartMonth = ddlstart.SelectedItem.Text;
                    NewEmpClass.EndMonth = ddlend.SelectedItem.Text;
                    NewEmpClass.Year = datepicker2.Value;
                    NewEmpClass.CompanyID = comid;
                    Db.tblBudgetYear.Add(NewEmpClass);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    loadstartmonth();
                    loadendmonth();
                    budgetid .Value = "0";
                    companyid.Value = "0";
                    datepicker2.Value = "";

                }
                else
                {
                    acctquery.StartMonth = ddlstart.SelectedItem.Text;
                    acctquery.EndMonth = ddlend.SelectedItem.Text;
                    acctquery.Year = datepicker2.Value;
                    acctquery.CompanyID = comid;
                    Db.Entry(acctquery).State = EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    loadstartmonth();
                    loadendmonth();
                    budgetid.Value = "0";
                    companyid.Value = "0";
                    datepicker2.Value = "";


                }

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

    }
}