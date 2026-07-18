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
    public partial class ChartofAccount : System.Web.UI.Page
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
                    LoadAccountCategory();

                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                }
            }
        }

        private void LoadAccountCategory()
        {
            var acct = (from s in Db.tblChartofAccountHeading
                         select new { s.HeadingID, s.Heading }).ToList();


            ddlacctCategory.DataTextField = "Heading";
            ddlacctCategory.DataValueField = "HeadingID";
            ddlacctCategory.DataSource = acct;
            ddlacctCategory.DataBind();
            ddlacctCategory.Items.Insert(0, "Select Account Category");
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

                Response.Redirect("ChartofAccount.aspx");
            }
            
            int ChartAcctID = 0;
            if (!string.IsNullOrEmpty(chartaccountID.Value))
            {
                ChartAcctID = int.Parse(chartaccountID.Value);
            }


      


            var ChartHeading = Db.tblChartofAccountRealTable.Where(x => x.CHARTID == ChartAcctID && x.COMPANYID == comid).FirstOrDefault();
            try
            {
                if (ChartHeading == null)
                {

                    var NewChartHead = new tblChartofAccountRealTable();
                    NewChartHead.COMPANYID = comid;
                    NewChartHead.ACCOUNTCATEGORY = ddlacctCategory.SelectedItem.Text;
                    NewChartHead.ACCOUNTHEADINGNO = double.Parse(txtcodeno.Value);
                    NewChartHead.ACCOUNTHEADINGNAME = txtcodename.Value;
                    NewChartHead.ACCOUNTNO = double.Parse(txtacctno.Value); 
                    NewChartHead.ACCOUNTNAME = txtacctname.Value;
                    Db.tblChartofAccountRealTable.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    LoadAccountCategory();
                    txtacctname.Value = "";
                    txtcodeno.Value = "";
                    txtcodename.Value = "";
                    txtacctno.Value = "";
                    txtacctname.Value = "";
                    chartaccountID.Value = "0";
                    companyid.Value = "0";


                }
                else
                {
                    
                   
                    ChartHeading.COMPANYID = comid;
                    ChartHeading.ACCOUNTCATEGORY = ddlacctCategory.SelectedItem.Text;
                    ChartHeading.ACCOUNTHEADINGNO = double.Parse(txtcodeno.Value);
                    ChartHeading.ACCOUNTHEADINGNAME = txtcodename.Value;
                    ChartHeading.ACCOUNTNO = double.Parse(txtacctno.Value);
                    ChartHeading.ACCOUNTNAME = txtacctname.Value;
                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                    LoadAccountCategory();
                    txtacctname.Value = "";
                    txtcodeno.Value = "";
                    txtcodename.Value = "";
                    txtacctno.Value = "";
                    txtacctname.Value = "";
                    chartaccountID.Value = "0";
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