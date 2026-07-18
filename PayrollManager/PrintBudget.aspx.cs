using System;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PayrollManager.Models;
using System.Data.Entity;
using System.Configuration;
using Stimulsoft.Report;


namespace PayrollManager
{
    public partial class PrintBudget : System.Web.UI.Page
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
                    LoadYear();

                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                }
            }
        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }

        private void LoadYear()
        {
            var Year = (from s in Db.tblBudgetYear
                        select new { s.BudgetYearID, s.Year }).ToList();


            ddlYear.DataTextField = "Year";
            ddlYear.DataValueField = "BudgetYearID";
            ddlYear.DataSource = Year;
            ddlYear.DataBind();
            ddlYear.Items.Insert(0, "Select Year");


        }

        protected void btnPreview_ServerClick(object sender, EventArgs e)
        {
            string  year = ddlYear.SelectedItem.Text;
            LoadReport(year);
        }

        private void LoadReport(string year)
        {
            try
            {


                ReportName = "Budget";
     
                StiReport Report = new StiReport();
                Connectionstring = ConfigurationManager.ConnectionStrings["ReportConnection"].ConnectionString;
                string AppDirectory = HttpContext.Current.Server.MapPath(string.Empty);
                string Path = AppDirectory + "\\Report\\" + ReportName + ".mrt";
                Report.Load(Path);
         //       Report.Dictionary.Databases.Add(new Stimulsoft.Report.Dictionary.StiSqlDatabase("PayrollManager", "PayrollManager", Connectionstring, false));



                Report["@CompanyID"] = comid;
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