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
    public partial class BankName : System.Web.UI.Page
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

                Response.Redirect("BankName.aspx");
            }






            int banknameid = 0;
            if (!string.IsNullOrEmpty(bankid.Value))
            {
                banknameid = int.Parse(bankid.Value);
            }


            string bank = txtbankname.Value.ToUpper();


            var bankname = Db.tblBankName.Where(x => x.BankNameID == banknameid).FirstOrDefault();

            try
            {
                if (bankname == null)
                {

                    
                    var newbank = new tblBankName();
                    newbank.BankName = bank;
                   
                    Db.tblBankName.Add(newbank);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtbankname.Value = "";
                    bankid.Value = "0";
                    


                }
                else
                {
                    bankname.BankName = bank;
                    Db.Entry(bankname).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtbankname.Value = "";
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