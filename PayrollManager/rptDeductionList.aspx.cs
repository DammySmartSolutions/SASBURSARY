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
    public partial class rptDeductionList : System.Web.UI.Page
    {
        int comid;
        string year;
        string month;
        string deduct;
        private string Connectionstring;
        private string ReportName;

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


                       LoadDeductionName();

                //    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());
                
                }


            }

        }

        ////protected void Page_PreRender(object sender, EventArgs e)
        ////{
        ////    ViewState["CheckRefresh"] = Session["CheckRefresh"];
        ////}

        private void LoadDeductionName()
        {
            var allow = (from s in Db.tblDeduction.Where(x => x.CompanyID == comid)
                         select new { s.DeductionName, s.DeductionID }).ToList();


            ddldeduct.DataTextField = "DeductionName";
            ddldeduct.DataValueField = "DeductionID";
            ddldeduct.DataSource = allow;
            ddldeduct.DataBind();
            ddldeduct.Items.Insert(0, "Select Deduction Name");
        }

        protected void btnPreview_ServerClick(object sender, EventArgs e)
        {

            string getmonthandyear = txtmonth.Value;
            string[] monthyear = getmonthandyear.Split('-');
            year = monthyear[0];
            month = monthyear[1];
            if (month == "01")
            { month = "January"; }
            else if (month == "02")
            { month = "February"; }

            else if (month == "03")
            { month = "March"; }

            else if (month == "04")
            { month = "April"; }

            else if (month == "05")
            { month = "May"; }

            else if (month == "06")
            { month = "June"; }

            else if (month == "07")
            { month = "July"; }

            else if (month == "08")
            { month = "August"; }

            else if (month == "09")
            { month = "September"; }

            else if (month == "10")
            { month = "October"; }

            else if (month == "11")
            { month = "November"; }

            else if (month == "12")
            { month = "December"; }

            else { }

            deduct = ddldeduct.SelectedItem.Text;
            LoadReport(month, year, deduct);

        }

        private void LoadReport(string month, string year, string deduct)
        {
            try
            {


                ReportName = "DeductionList";
                StiReport Report = new StiReport();
                Connectionstring = ConfigurationManager.ConnectionStrings["ReportConnection"].ConnectionString;
                string AppDirectory = HttpContext.Current.Server.MapPath(string.Empty);
                string Path = AppDirectory + "\\Report\\" + ReportName + ".mrt";
                Report.Load(Path);
               //// Report.Dictionary.Databases.Add(new Stimulsoft.Report.Dictionary.StiSqlDatabase("PayrollManager", "PayrollManager", Connectionstring, false));


                Report["@CompanyID"] = comid;
                Report["@DeductionNames"] = deduct;
                Report["@Month"] = month;
                Report["@Year"] = year;
               
              
              


                Report.Compile();
                Report.Render();

                StiWebViewer1.Report = Report;
            }
            catch (Exception Ex)
            {

                ShowMessage(Ex.Message);
            }
        }

        private void ShowMessage(string Message)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

        }
    }
}