using PayrollManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Entity;

namespace PayrollManager
{
    public partial class AccountingYear : System.Web.UI.Page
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

                Response.Redirect("AccountingYear.aspx");
            }





            int accountingID = 0;
            if (!string.IsNullOrEmpty(accountingyearid.Value))
            {
                accountingID = int.Parse(accountingyearid.Value);
            }

          



            var acctquery = Db.tblAccountingYear.Where(x => x.AccountingYearID == accountingID && x.CompanyID == comid).FirstOrDefault();
            try
            {
                if (acctquery == null)
                {
                  
                    var NewEmpClass = new tblAccountingYear();
                    NewEmpClass.StartDate = DateTime.Parse(txtstartdate.Value);
                    NewEmpClass.EndDate  = DateTime.Parse(txtenddate.Value);
                    NewEmpClass.CompanyID = comid;
                    Db.tblAccountingYear.Add(NewEmpClass);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtstartdate.Value = "";
                    txtenddate.Value = "";
                    accountingyearid.Value = "0";
                    companyid.Value = "0";

                }
                else
                {
                    acctquery.StartDate = DateTime.Parse(txtstartdate.Value);
                    acctquery.EndDate = DateTime.Parse(txtenddate.Value);
                    acctquery.CompanyID = comid;
                    Db.Entry(acctquery).State = EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtstartdate.Value = "";
                    txtenddate.Value = "";
                    accountingyearid.Value = "0";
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