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
    public partial class PensionFundAdmin : System.Web.UI.Page
    {
        PayrollEntities Db = new PayrollEntities();
        int comid;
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
        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("PensionFundAdmin.aspx");
            }






            int banknameid = 0;
            if (!string.IsNullOrEmpty(bankid.Value))
            {
                banknameid = int.Parse(bankid.Value);
            }


            string pfa = txtpfa.Value.ToUpper();


            var Pfaname = Db.tblPensionFundAdministrator.Where(x => x.PFAID == banknameid).FirstOrDefault();

            try
            {
                if (Pfaname == null)
                {


                    var newbank = new tblPensionFundAdministrator();
                    newbank.PFA = pfa;
                    newbank.CompanyID = comid;

                    Db.tblPensionFundAdministrator.Add(newbank);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtpfa.Value = "";
                    bankid.Value = "0";



                }
                else
                {
                    Pfaname.PFA = pfa;
                    Pfaname.CompanyID = comid;
                    Db.Entry(Pfaname).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtpfa.Value = "";
                    bankid.Value = "0";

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