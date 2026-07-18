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
    public partial class Allowance : System.Web.UI.Page
    {
        Models.PayrollEntities Db = new Models.PayrollEntities();
        int comid;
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

                Response.Redirect("Allowance.aspx");
            }




            int AllowID = 0;
            if (!string.IsNullOrEmpty(allowanceid.Value))
            {
                AllowID = int.Parse(allowanceid.Value);

             }


            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }


            var allowquery = Db.tblAllowances.Where(x => x.AllowanceID == AllowID && x.CompanyID == Instid).FirstOrDefault();
            try
            {
                if (allowquery == null)
                {
                    var NewAllow = new tblAllowances();
                    NewAllow.AllowanceName = txtallowance.Value;
                    NewAllow.CompanyID = comid;
                    Db.tblAllowances.Add(NewAllow);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtallowance.Value = "";
                    allowanceid.Value = "0";
                    companyid.Value = "0";

                }
                else
                {
                    allowquery.AllowanceName = txtallowance.Value;
                    allowquery.CompanyID = Instid;
                    Db.Entry(allowquery).State = EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtallowance.Value = "";
                    allowanceid.Value = "0";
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