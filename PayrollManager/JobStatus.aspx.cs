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
    public partial class JobStatus : System.Web.UI.Page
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
                
                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                }


            }

        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("JobStatus.aspx");
            }

            int JobStatid = 0;
            if (!string.IsNullOrEmpty(jobstatusid.Value))
            {
                JobStatid = int.Parse(jobstatusid.Value);
            }

            try
            {




                var ChartHeading = Db.tblJobStatus.Where(x => x.JobstatusID == JobStatid && x.CompanyID == comid).FirstOrDefault();

                if (ChartHeading == null)
                {


                    var NewChartHead = new tblJobStatus();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.JobStatus = txtjobstatus.Value;
                    NewChartHead.Duration = int.Parse(txtduration.Value);


                    Db.tblJobStatus.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");


                    txtjobstatus.Value = "";

                    companyid.Value = "0";
                    jobstatusid.Value = "0";




                }
                else
                {

                                       
                    ChartHeading.CompanyID = comid;
                    ChartHeading.JobStatus = txtjobstatus.Value;
                    ChartHeading.Duration = int.Parse(txtduration.Value);



                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtjobstatus.Value = "";

                    companyid.Value = "0";
                    jobstatusid.Value = "0";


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