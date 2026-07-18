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
    public partial class AccountingPoint : System.Web.UI.Page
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

                Response.Redirect("AccountingPoint.aspx");
            }

            int ChartHeadID = 0;
            if (!string.IsNullOrEmpty(AccountingPointID.Value))
            {
                ChartHeadID = int.Parse(AccountingPointID.Value);
            }





            var ChartHeading = Db.tblAccountingPoint.Where(x => x.AccountingPointID == ChartHeadID && x.CompanyID == comid).FirstOrDefault();
            try
            {
                if (ChartHeading == null)
                {

                    var NewChartHead = new tblAccountingPoint();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.AccountingPoint = txtaccountingpoint.Value.ToUpper();

                    Db.tblAccountingPoint.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtaccountingpoint.Value = "";

                    AccountingPointID.Value = "0";
                    companyid.Value = "0";


                }
                else
                {
                   
                    ChartHeading.CompanyID = comid;
                    ChartHeading.AccountingPoint = txtaccountingpoint.Value.ToUpper(); 

                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtaccountingpoint.Value = "";

                    AccountingPointID.Value = "0";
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