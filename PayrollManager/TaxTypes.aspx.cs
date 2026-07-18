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
    public partial class TaxTypes : System.Web.UI.Page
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

                Response.Redirect("TaxTypes.aspx");
            }

            int TaxTypesid = 0;
            if (!string.IsNullOrEmpty(taxtypeid.Value))
            {
                TaxTypesid = int.Parse(taxtypeid.Value);
            }





            var Taxtypes = Db.tblTaxTypes.Where(x => x.TaxTypesID == TaxTypesid && x.CompanyID == comid).FirstOrDefault();
            try
            {
                if (Taxtypes == null)
                {

                    var NewTaxType = new tblTaxTypes();
                    NewTaxType.CompanyID = comid;
                    NewTaxType.TaxTypes = txttaxtype.Value;
                    NewTaxType.TaxPercent = float.Parse(txttaxpercent.Value);

                    Db.tblTaxTypes.Add(NewTaxType);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txttaxtype.Value ="";
                    txttaxpercent.Value = "";
                    taxtypeid.Value = "0";
                    companyid.Value = "0";
                   

                }
                else
                {
                    Taxtypes.CompanyID = comid;
                    Taxtypes.TaxTypes = txttaxtype.Value;
                    Taxtypes.TaxPercent = float.Parse(txttaxpercent.Value);
                  
                    Db.Entry(Taxtypes).State = EntityState.Modified;
                   
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txttaxtype.Value = "";
                    txttaxpercent.Value = "";
                    taxtypeid.Value = "0";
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