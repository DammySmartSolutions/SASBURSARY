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
    public partial class BudgetSetup : System.Web.UI.Page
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
                    LoadFaculty();
                    LoadStartMonth();
                    LoadEndMonth();
                    LoadYear();
                    LoadCategory();


                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                }
            }


        }

        private void LoadCategory()
        {
            var Category = (from s in Db.tblBudgetCategory
                        select new { s.BudgetCatID, s.BudgetCategory }).ToList();


            ddlcategory.DataTextField = "BudgetCategory";
            ddlcategory.DataValueField = "BudgetCatID";
            ddlcategory.DataSource = Category;
            ddlcategory.DataBind();
            ddlcategory.Items.Insert(0, "Select Budget Category");
        }

        private void LoadYear()
        {
            var Year = (from s in Db.tblBudgetYear
                         select new { s.BudgetYearID, s.Year }).ToList();


            ddlyear.DataTextField = "Year";
            ddlyear.DataValueField = "BudgetYearID";
            ddlyear.DataSource = Year;
            ddlyear.DataBind();
            ddlyear.Items.Insert(0, "Select Year");


        }

        private void LoadEndMonth()
        {

            var Month = (from s in Db.tblmonth
                         select new { s.ID, s.Month }).ToList();


            ddlendmonth.DataTextField = "Month";
            ddlendmonth.DataValueField = "ID";
            ddlendmonth.DataSource = Month;
            ddlendmonth.DataBind();
            ddlendmonth.Items.Insert(0, "Select Month");

        }

        private void LoadStartMonth()
        {
            var Month = (from s in Db.tblmonth
                           select new { s.ID, s.Month }).ToList();


            ddlstartmonth.DataTextField = "Month";
            ddlstartmonth.DataValueField = "ID";
            ddlstartmonth.DataSource = Month;
            ddlstartmonth.DataBind();
            ddlstartmonth.Items.Insert(0, "Select Month");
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

                Response.Redirect("BudgetSetup.aspx");
            }

            int BudgetSetup = 0;
            if (!string.IsNullOrEmpty(BudgetsetupID.Value))
            {
                BudgetSetup = int.Parse(BudgetsetupID.Value);
            }





            var ChartHeading = Db.tblFinancialBudget.Where(x => x.BudgetID == BudgetSetup && x.CompanyID == comid).FirstOrDefault();
            try
            {
                if (ChartHeading == null)
                {

                    var NewChartHead = new tblFinancialBudget();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.StartMonth = ddlstartmonth.SelectedItem.Text;
                    NewChartHead.EndMonth = ddlendmonth.SelectedItem.Text;
                    NewChartHead.Year = ddlyear.SelectedItem.Text;
                    NewChartHead.Category = ddlcategory.SelectedItem.Text;
                    NewChartHead.Faculty = ddlfaculty.SelectedItem.Text;
                    NewChartHead.FacultyBudgetCode = (txtfacultybudgetcode.Value);
                    NewChartHead.Dept = ddlDept.SelectedItem.Text;
                    NewChartHead.DeptBudgetCode = (txtdeptbudgetcode.Value);
                    NewChartHead.ItemDescription = txtitem.Value;
                    NewChartHead.TotalAmount =Decimal.Parse( txtamount.Value);

                    Db.tblFinancialBudget.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    LoadFaculty();
                    LoadStartMonth();
                    LoadEndMonth();
                    LoadYear();
                    LoadCategory();

                    txtfacultybudgetcode.Value = "";
                    txtdeptbudgetcode.Value = "";
                    txtamount.Value = "";
                    txtitem.Value = "";
                    BudgetsetupID.Value = "0";
                    companyid.Value = "0";


                }
                else
                {

                    ChartHeading.CompanyID = comid;
                    ChartHeading.StartMonth = ddlstartmonth.SelectedItem.Text;
                    ChartHeading.EndMonth = ddlendmonth.SelectedItem.Text;
                    ChartHeading.Year = ddlyear.SelectedItem.Text;
                    ChartHeading.Category = ddlcategory.SelectedItem.Text;
                    ChartHeading.Faculty = ddlfaculty.SelectedItem.Text;
                    ChartHeading.FacultyBudgetCode = (txtfacultybudgetcode.Value);
                    ChartHeading.Dept = EditDept.Value;
                    ChartHeading.DeptBudgetCode =(txtdeptbudgetcode.Value);
                    ChartHeading.ItemDescription = txtitem.Value;
                    ChartHeading.TotalAmount = Decimal.Parse(txtamount.Value);
                 
                 


                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                    LoadFaculty();
                    LoadStartMonth();
                    LoadEndMonth();
                    LoadYear();
                    LoadCategory();

                    txtfacultybudgetcode.Value = "";
                    txtdeptbudgetcode.Value = "";
                    txtamount.Value = "";
                    txtitem.Value = "";
                    BudgetsetupID.Value = "0";
                    companyid.Value = "0";


                }

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }



        }

        protected void ddlfaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            string facultyname = ddlfaculty.SelectedItem.Text;
            GetBudgetCode(facultyname);

        }

        private void GetBudgetCode(string facultyname)
        {



            var getvalues = (from t in Db.tblFacultyBudgetCode.Where(x => x.CompanyID == comid && x.Faculty == facultyname)
                             select new FacultyBudgetCodeList
                             {
                                 BudgetCode = t.BudgetCode,


                             }).ToArray();

            txtfacultybudgetcode.Value = Convert.ToString(getvalues[0].BudgetCode);

            LoadDept(facultyname);
        }

        private void LoadDept(string facultyname)
        {
            var dept = (from s in Db.tblDept.Where(x => x.FacultyName == facultyname && x.CompanyID == comid)
                        select new { s.DeptID, s.DeptName }).ToList();


            ddlDept.DataTextField = "DeptName";
            ddlDept.DataValueField = "DeptID";
            ddlDept.DataSource = dept;
            ddlDept.DataBind();
            ddlDept.Items.Insert(0, "Select Department");

        }


        protected void ddlDept_SelectedIndexChanged(object sender, EventArgs e)
        {
            string deptname = ddlDept.SelectedItem.Text;
            GetDeptBudgetCode(deptname);

        }

        private void GetDeptBudgetCode(string deptname)
        {
            var getvalues = (from t in Db.tblDeptBudgetCode.Where(x => x.CompanyID == comid && x.Dept == deptname)
                             select new DeptBudgetCodeList
                             {
                                 DeptBudgetCode = t.DeptBudgetCode,


                             }).ToArray();

            txtdeptbudgetcode.Value = Convert.ToString(getvalues[0].DeptBudgetCode);
        }

        private void ShowMessage(string Message)
        {

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);


        }

    }
}