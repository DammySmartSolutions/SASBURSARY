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
    public partial class RequisitionType : System.Web.UI.Page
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

                Response.Redirect("RequisitionType.aspx");
            }

            int PaymentMode = 0;
            if (!string.IsNullOrEmpty(RequisitionTypeID.Value))
            {
                PaymentMode = int.Parse(RequisitionTypeID.Value);
            }

            try
            {




                var ChartHeading = Db.tblRequistionTypes.Where(x => x.RequistionTypeID == PaymentMode && x.CompanyID == comid).FirstOrDefault();

                if (ChartHeading == null)
                {


                    var NewChartHead = new tblRequistionTypes();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.RequisitionType = txtrequisitiontype.Value;


                    Db.tblRequistionTypes.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");


                    txtrequisitiontype.Value = "";

                    companyid.Value = "0";
                    RequisitionTypeID.Value = "0";




                }
                else
                {



                 
                    ChartHeading.CompanyID = comid;
                    ChartHeading.RequisitionType = txtrequisitiontype.Value;



                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");


                    txtrequisitiontype.Value = "";

                    companyid.Value = "0";
                    RequisitionTypeID.Value = "0";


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