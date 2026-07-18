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
    public partial class rptEmployeelistbyDate : System.Web.UI.Page
    {

        int comid;
        string startdate;
        string enddate;


        Models.PayrollEntities Db = new Models.PayrollEntities();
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
                    //    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());
                }
            }
        }

        protected void btnPreview_Click(object sender, EventArgs e)
        {

            try
            {

                 startdate = txtstartdate.Value;
                 enddate = txtenddate.Value;

                ReportName = "EmployeeListbyDate";
                StiReport Report = new StiReport();
                Connectionstring = ConfigurationManager.ConnectionStrings["ReportConnection"].ConnectionString;
                string AppDirectory = HttpContext.Current.Server.MapPath(string.Empty);
                string Path = AppDirectory + "\\Report\\" + ReportName + ".mrt";
                Report.Load(Path);
            //    Report.Dictionary.Databases.Add(new Stimulsoft.Report.Dictionary.StiSqlDatabase("PayrollManager", "PayrollManager", Connectionstring, false));



                Report["@AppointmentDate1"] = startdate;
                Report["@AppointmentDate2"] = enddate;
                Report["@CompanyID"] = comid;
              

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