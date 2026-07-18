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
    public partial class Deduction : System.Web.UI.Page
    {

        int comid;
        Models.PayrollEntities Db = new Models.PayrollEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            comid = int.Parse(Session["Companyid"].ToString());
            if (!IsPostBack)
            {
                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());
                
            }

            string target = Request.Form["Action"];
            if (target == "Save")
            {
                Save();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }





        private void Save()
        {


            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("Deduction.aspx");
            }



            int DeductID = 0;

            if (!string.IsNullOrEmpty(deductionid.Value))
            {
                DeductID = int.Parse(deductionid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }

            var Deductquery = Db.tblDeduction.Where(x => x.DeductionID == DeductID && x.CompanyID == Instid).FirstOrDefault();
            try
            {
                if (Deductquery == null)
                {
                    var NewDeduct = new tblDeduction();
                    NewDeduct.DeductionName = txtdeduction.Value;
                    NewDeduct.CompanyID = comid;
                    Db.tblDeduction.Add(NewDeduct);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtdeduction.Value = "";
                    deductionid.Value = "0";
                    companyid.Value = "0";

                }
                else
                {
                    Deductquery.DeductionName = txtdeduction.Value;
                    Deductquery.CompanyID = Instid;
                    Db.Entry(Deductquery).State = EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtdeduction.Value = "";
                    deductionid.Value = "0";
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