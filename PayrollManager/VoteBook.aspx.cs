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
    public partial class VoteBook : System.Web.UI.Page
    {

        int comid;
        PayrollEntities Db = new PayrollEntities();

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

                Response.Redirect("VoteBook.aspx");
            }

            int DeptBudgetCode = 0;
            if (!string.IsNullOrEmpty(VotebookID.Value))
            {
                DeptBudgetCode = int.Parse(VotebookID.Value);
            }





            var ChartHeading = Db.tblVoteBook.Where(x => x.VoteBookID == DeptBudgetCode && x.CompanyID == comid).FirstOrDefault();
            try
            {
                if (ChartHeading == null)
                {

                    var NewChartHead = new tblVoteBook();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.Date =  Convert.ToDateTime(txtdate.Value);
                    NewChartHead.PaymentVoucherNo = txtpaymentvoucher.Value;
                    NewChartHead.Particular = txtparticular.Value;
                    NewChartHead.Payment = Decimal.Parse(txtpayment.Value);
                    NewChartHead.CommittedPayment = Decimal.Parse(txtcommitedpay.Value);
                    NewChartHead.Balance = Decimal.Parse(txtbalance.Value);
                    NewChartHead.UncommittedBalance = Decimal.Parse(txtuncommitedbalance.Value);
                    NewChartHead.Remarks =txtremark.Value;
                    NewChartHead.LiabilitiesReference =txtLiabilityref.Value;
                    NewChartHead.LiabilitiesIncured = Decimal.Parse(txtLiabilityinc.Value);
                    NewChartHead.OutstandingLiabilities = Decimal.Parse(txtoutstliability.Value);

                  

                    Db.tblVoteBook.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");


                    txtdate.Value = "";
                    txtpaymentvoucher.Value = "";
                    txtparticular.Value = "";
                    txtpayment.Value = "";
                    txtcommitedpay.Value = "";
                    txtbalance.Value = "";
                    txtuncommitedbalance.Value = "";
                    txtremark.Value = "";
                    txtLiabilityref.Value = "";
                    txtLiabilityinc.Value = "";
                    txtoutstliability.Value = "";



                    VotebookID.Value = "0";
                    companyid.Value = "0";


                }
                else
                {

                    ChartHeading.CompanyID = comid;
                    ChartHeading.Date = Convert.ToDateTime(txtdate.Value);
                    ChartHeading.PaymentVoucherNo = txtpaymentvoucher.Value;
                    ChartHeading.Particular = txtparticular.Value;
                    ChartHeading.Payment = Decimal.Parse(txtpayment.Value);
                    ChartHeading.CommittedPayment = Decimal.Parse(txtcommitedpay.Value);
                    ChartHeading.Balance = Decimal.Parse(txtbalance.Value);
                    ChartHeading.UncommittedBalance = Decimal.Parse(txtuncommitedbalance.Value);
                    ChartHeading.Remarks = txtremark.Value;
                    ChartHeading.LiabilitiesReference =txtLiabilityref.Value;
                    ChartHeading.LiabilitiesIncured = Decimal.Parse(txtLiabilityinc.Value);
                    ChartHeading.OutstandingLiabilities = Decimal.Parse(txtoutstliability.Value);



                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtdate.Value = "";
                    txtpaymentvoucher.Value = "";
                    txtparticular.Value = "";
                    txtpayment.Value = "";
                    txtcommitedpay.Value = "";
                    txtbalance.Value = "";
                    txtuncommitedbalance.Value = "";
                    txtremark.Value = "";
                    txtLiabilityref.Value = "";
                    txtLiabilityinc.Value = "";
                    txtoutstliability.Value = "";



                    VotebookID.Value = "0";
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