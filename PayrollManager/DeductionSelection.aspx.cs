using PayrollManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PayrollManager
{
    public partial class DeductionSelection : System.Web.UI.Page
    {
        Models.PayrollEntities Db = new Models.PayrollEntities();
        int comid;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Companyid"] == null)
            {
                Response.Redirect("LoginPage.aspx");

            }

            else
            {

                try
                {

                    comid = int.Parse(Session["Companyid"].ToString());

                    var getpaytype = (from t in Db.tblPaymentType.Where(x => x.CompanyID == comid)
                                      select new PaymentTypeName
                                      {
                                          PaymentType = t.PaymentType,

                                      }).ToArray();

                    string paytype = getpaytype[0].PaymentType;

                    string name = "Percentage";


                    if (paytype == name)
                    {
                        Response.Redirect("DeductionScale.aspx");
                    }

                    else
                    {
                        Response.Redirect("DeductionScaleFlat.aspx");
                    }

                }

                catch (Exception ex)
                {

                    ShowMessage(ex.Message + " :" + " Goto Payment Type menu under Payroll Setup to, Setup the Payment Type!!!");
                }

            }

            }

        private void ShowMessage(string Message)
        {

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

        }



    }
}