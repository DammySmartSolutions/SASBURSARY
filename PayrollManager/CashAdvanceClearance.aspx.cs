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
    public partial class CashAdvanceClearance : System.Web.UI.Page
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


        protected void btnclearadvance_Click(object sender, EventArgs e)
        {


            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("CashAdvanceClearance.aspx");
            }


            
            int AuditCashAdvClearedID = 0;

            if (!string.IsNullOrEmpty(CashAdvanceClearID.Value))
            {
                AuditCashAdvClearedID = int.Parse(CashAdvanceClearID.Value);
            }


            decimal balance;
            decimal AmtCollect;
            decimal AmtReturn;

            AmtCollect = Decimal.Parse(txtamtcollected.Value);
            AmtReturn = Decimal.Parse(txtamtreturned.Value);
            balance = (AmtCollect - AmtReturn);

          string username =  (Session["Username"].ToString());

            var check = (from g in Db.tblCreateAdmin.Where(x => x.UserName == username && x.CompanyID == comid)

                         select new RoleUser
                         {
                             AdminFname = g.AdminFname,
                             AdminLname = g.AdminLname,

                         }).ToArray();

            string fname = check[0].AdminFname;
            string lname = check[0].AdminLname;

            string name = fname + "" + lname;

            var CashAdvCleared = Db.tblCashAdvanceClearAudit.Where(x => x.CashAdvanceClearedID == AuditCashAdvClearedID && x.CompanyID == comid).FirstOrDefault();


            try
            {
                if (CashAdvCleared == null)
                {
                    var CashCleared = new tblCashAdvanceClearAudit();

                    CashCleared.RefNumber = txtrefnumber.Value;
                    CashCleared.StaffName = txtstaffname.Value;
                    CashCleared.TransactionDate = DateTime.Parse(txttransdate.Value);
                    CashCleared.Purpose = txtpurpose.Value;
                    CashCleared.ExpectedRetireDate = DateTime.Parse(txtexpectdate.Value);
                    CashCleared.AmtCollected = Decimal.Parse(txtamtcollected.Value);
                    CashCleared.AmtReturned = Decimal.Parse(txtamtreturned.Value);
                    CashCleared.DateCleared = DateTime.Parse(txtdatecleared.Value);
                    CashCleared.Comment = txtcomment.Value;
                    CashCleared.CompanyID = comid;
                    CashCleared.Balance = balance;
                    CashCleared.ClearedBy = name;


                    Db.tblCashAdvanceClearAudit.Add(CashCleared);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtrefnumber.Value = "";
                    txtstaffname.Value = "";
                    txttransdate.Value = "";
                    txtpurpose.Value = "";
                    txtexpectdate.Value = "";
                    txtamtcollected.Value = "";
                    txtamtreturned.Value = "";
                    txtdatecleared.Value = "";
                    txtcomment.Value = "";

                                   
                    CashAdvanceClearID.Value = "0";
                    companyid.Value = "0";
                }


                else
                {
                    CashAdvCleared.RefNumber = txtrefnumber.Value;
                    CashAdvCleared.StaffName = txtstaffname.Value;
                    CashAdvCleared.TransactionDate = DateTime.Parse(txttransdate.Value);
                    CashAdvCleared.Purpose = txtpurpose.Value;
                    CashAdvCleared.ExpectedRetireDate = DateTime.Parse(txtexpectdate.Value);
                    CashAdvCleared.AmtCollected = Decimal.Parse(txtamtcollected.Value);
                    CashAdvCleared.AmtReturned = Decimal.Parse(txtamtreturned.Value);
                    CashAdvCleared.DateCleared = DateTime.Parse(txtdatecleared.Value);
                    CashAdvCleared.Comment = txtcomment.Value;
                    CashAdvCleared.CompanyID = comid;
                    CashAdvCleared.Balance = balance;
                    CashAdvCleared.ClearedBy = name;

                    Db.Entry(CashAdvCleared).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtrefnumber.Value = "";
                    txtstaffname.Value = "";
                    txttransdate.Value = "";
                    txtpurpose.Value = "";
                    txtexpectdate.Value = "";
                    txtamtcollected.Value = "";
                    txtamtreturned.Value = "";
                    txtdatecleared.Value = "";
                    txtcomment.Value = "";


                    CashAdvanceClearID.Value = "0";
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