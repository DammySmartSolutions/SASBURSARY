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
    public partial class BudgetCategory : System.Web.UI.Page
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

                Response.Redirect("BudgetCategory.aspx");
            }

            int BudgetCatID = 0;
            if (!string.IsNullOrEmpty(BudgetCategoryID.Value))
            {
                BudgetCatID = int.Parse(BudgetCategoryID.Value);
            }


         


            var BudgetCate = Db.tblBudgetCategory.Where(x => x.BudgetCatID == BudgetCatID && x.CompanyID == comid).FirstOrDefault();
            try
            {
                if (BudgetCate == null)
                {

                    var NewChartHead = new tblBudgetCategory();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.BudgetCategory = txtbudgetcategory.Value;
                   
                    Db.tblBudgetCategory.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");


                    txtbudgetcategory.Value = "";
                    
                    BudgetCategoryID.Value = "0";
                    companyid.Value = "0";


                }
                else
                {

                    BudgetCate.CompanyID = comid;
                    BudgetCate.BudgetCategory = txtbudgetcategory.Value;

                    Db.Entry(BudgetCate).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtbudgetcategory.Value = "";

                    BudgetCategoryID.Value = "0";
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