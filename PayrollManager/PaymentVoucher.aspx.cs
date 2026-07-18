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
using Stimulsoft.Report;
using Stimulsoft.Report.Web;

namespace PayrollManager
{
    public partial class PaymentVoucher : System.Web.UI.Page
    {

        int comid;
        string loginname;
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
                loginname = Session["Name"].ToString();

                if (!IsPostBack)
                {

                    LoadLPO();
                   
                //    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                }

            }
        }

        private void LoadLPO()
        {
            var BankName = (from s in Db.tblInvoiceCoding.Where(x => x.CompanyID == comid).OrderByDescending(x => x.InvoiceCodingID)
                            select new { s.LPOnum, s.InvoiceCodingID }).ToList();


            ddllpo.DataTextField = "LPOnum";
            ddllpo.DataValueField = "InvoiceCodingID";
            ddllpo.DataSource = BankName;
            ddllpo.DataBind();
            ddllpo.Items.Insert(0, "Select LPO Number");
        }

        protected void btnPreview_Click(object sender, EventArgs e)
        {

            try
            {
                

                ReportName = "PVNew";
                StiReport Report = new StiReport();
                Connectionstring = ConfigurationManager.ConnectionStrings["ReportConnection"].ConnectionString;
                string AppDirectory = HttpContext.Current.Server.MapPath(string.Empty);
                string Path = AppDirectory + "\\Report\\" + ReportName + ".mrt";
                Report.Load(Path);
               /// Report.Dictionary.Databases.Add(new Stimulsoft.Report.Dictionary.StiSqlDatabase("PayrollManager", "PayrollManager", Connectionstring, false));



               
               
                Report["@CompanyID"] = comid;
                Report["@LPOnum"] = ddllpo.SelectedItem.Text;


                Report.Compile();
                Report.Render();

                StiWebViewer1.Report = Report;




            }catch (Exception Ex){

                ShowMessage(Ex.Message);
            }

        }


        private void ShowMessage(string Message)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

        }
    }
}