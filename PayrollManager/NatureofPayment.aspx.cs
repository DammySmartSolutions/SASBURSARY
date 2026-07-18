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
    public partial class NatureofPayment : System.Web.UI.Page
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

                Response.Redirect("NatureofPayment.aspx");
            }

            int PaymentMode = 0;
            if (!string.IsNullOrEmpty(PaymentNatureID.Value))
            {
                PaymentMode = int.Parse(PaymentNatureID.Value);
            }

            try
            {




                var ChartHeading = Db.tblNatureofPayment.Where(x => x.PaymentNatureID == PaymentMode && x.CompanyID == comid).FirstOrDefault();

                if (ChartHeading == null)
                {


                    var NewChartHead = new tblNatureofPayment();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.PaymentNature = txtpaymentnature.Value;


                    Db.tblNatureofPayment.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");


                    txtpaymentnature.Value = "";

                    companyid.Value = "0";
                    PaymentNatureID.Value = "0";




                }
                else
                {



                    ChartHeading.CompanyID = comid;
                    ChartHeading.PaymentNature = txtpaymentnature.Value;



                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtpaymentnature.Value = "";

                    companyid.Value = "0";
                    PaymentNatureID.Value = "0";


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