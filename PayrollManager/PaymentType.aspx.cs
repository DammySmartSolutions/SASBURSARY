using PayrollManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PayrollManager
{
    public partial class PaymentType : System.Web.UI.Page
    {

        Models.PayrollEntities Db = new Models.PayrollEntities();
        int comid;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Companyid"] == null)
            {
                Response.Redirect("LoginPage.aspx");

            }


            else { 

            comid = int.Parse(Session["Companyid"].ToString());

            if (!IsPostBack)
            {

                LoadPaymentTypes();
                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());
            }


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
              
                Response.Redirect("PaymentType.aspx");
            }





            int paytypeid = 0;
            if (!string.IsNullOrEmpty(paymenttypeid.Value))
            {
                paytypeid = int.Parse(paymenttypeid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }


            var paymenttype = Db.tblPaymentType.Where(x => x.PaymentTypeID == paytypeid && x.CompanyID == comid).FirstOrDefault();

            var check = Db.tblPaymentType.Where(x=>x.CompanyID == comid);
            int noofvalue = check.Count();

            




            try
            {
                if (paymenttype == null && noofvalue == 0)
                {
                    var Newstaffdesgn = new tblPaymentType();
                    Newstaffdesgn.PaymentType = ddlpaymenttype.SelectedItem.Text;
                    Newstaffdesgn.CompanyID = comid;
                    Db.tblPaymentType.Add(Newstaffdesgn);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    companyid.Value = "0";
                    paymenttypeid.Value = "0";
                    LoadPaymentTypes();




                }
                else if (paymenttype!= null && noofvalue == 1)
                {
                    paymenttype.PaymentType = ddlpaymenttype.SelectedItem.Text;
                    paymenttype.CompanyID = comid;


                    Db.Entry(paymenttype).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    paymenttypeid.Value = "0";
                    LoadPaymentTypes();
                    companyid.Value = "0";




                }

                else if (paymenttype == null && noofvalue == 1)
                {
                   

                    
                    ShowMessage("You can't save more than one value Goto Edit");
                    LoadPaymentTypes();
                    return;






                }

                else
                {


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


        private void LoadPaymentTypes()
        {

            var category = (from t in Db.tblPaymentValue
                            select new { t.PaymentClassName }).ToList();

            

            ddlpaymenttype.DataTextField = "PaymentClassName";
            ddlpaymenttype.DataValueField = "PaymentClassName";
            ddlpaymenttype.DataSource = category;
            ddlpaymenttype.DataBind();
            ddlpaymenttype.Items.Insert(0, "Select Payment Type");

        }
    }
}