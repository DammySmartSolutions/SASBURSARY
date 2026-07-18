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
    public partial class FacultyBudgetCode : System.Web.UI.Page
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
                    LoadFaculty();

                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                }
            }

        }



        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }


        private void LoadFaculty()
        {

            var Faculty = (from s in Db.tblFaculty.Where(x => x.CompanyId == comid)
                           select new { s.FacultyID, s.FacultyName }).ToList();


            ddlfaculty.DataTextField = "FacultyName";
            ddlfaculty.DataValueField = "FacultyID";
            ddlfaculty.DataSource = Faculty;
            ddlfaculty.DataBind();
            ddlfaculty.Items.Insert(0, "Select Faculty");


        }

        protected void btnsave_Click(object sender, EventArgs e)
        {
            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("FacultyBudgetCode.aspx");
            }

            int FacultyBudgetCode = 0;
            if (!string.IsNullOrEmpty(FacultyBudgetcodeID.Value))
            {
                FacultyBudgetCode = int.Parse(FacultyBudgetcodeID.Value);
            }


           


            var ChartHeading = Db.tblFacultyBudgetCode.Where(x => x.BudgetCodeID == FacultyBudgetCode && x.CompanyID == comid).FirstOrDefault();
            try
            {
                if (ChartHeading == null)
                {

                    var NewChartHead = new tblFacultyBudgetCode();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.Faculty = ddlfaculty.SelectedItem.Text;
                    NewChartHead.BudgetCode = txtbudgetcode.Value;
                 
                    Db.tblFacultyBudgetCode.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    LoadFaculty();
                    txtbudgetcode.Value = "";
                    FacultyBudgetcodeID.Value = "0";
                    companyid.Value = "0";


                }
                else
                {

                    ChartHeading.CompanyID = comid;
                    ChartHeading.Faculty = ddlfaculty.SelectedItem.Text;
                    ChartHeading.BudgetCode = txtbudgetcode.Value;


                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                    LoadFaculty();
                    txtbudgetcode.Value = "";
                    FacultyBudgetcodeID.Value = "0";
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