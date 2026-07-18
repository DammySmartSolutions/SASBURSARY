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
    public partial class ChartofAccountHeading : System.Web.UI.Page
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

                Response.Redirect("ChartofAccountHeading.aspx");
            }

            int ChartHeadID = 0;
            if (!string.IsNullOrEmpty(chartheadingID.Value))
            {
                ChartHeadID = int.Parse(chartheadingID.Value);
            }





            var ChartHeading = Db.tblChartofAccountHeading.Where(x => x.HeadingID == ChartHeadID && x.CompanyID == comid).FirstOrDefault();
            try
            {
                if (ChartHeading == null)
                {

                    var NewChartHead = new tblChartofAccountHeading();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.Heading = txtchartheading.Value;
                  
                    Db.tblChartofAccountHeading.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtchartheading.Value = "";

                    chartheadingID.Value = "0";
                    companyid.Value = "0";


                }
                else
                {
                    ChartHeading.CompanyID = comid;
                    ChartHeading.Heading = txtchartheading.Value;

                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtchartheading.Value = "";

                    chartheadingID.Value = "0";
                    companyid.Value = "0";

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