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
    public partial class DeptBudgetCode : System.Web.UI.Page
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

            var Faculty = (from s in Db.tblFaculty.Where(x=>x.CompanyId == comid)
                           select new { s.FacultyID, s.FacultyName }).ToList();


            ddlfaculty.DataTextField = "FacultyName";
            ddlfaculty.DataValueField = "FacultyID";
            ddlfaculty.DataSource = Faculty;
            ddlfaculty.DataBind();
            ddlfaculty.Items.Insert(0, "Select Faculty");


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
            var dept = (from s in Db.tblDept.Where(x=>x.FacultyName == facultyname && x.CompanyID==comid)
                           select new { s.DeptID, s.DeptName }).ToList();


            ddlDept.DataTextField = "DeptName";
            ddlDept.DataValueField = "DeptID";
            ddlDept.DataSource = dept;
            ddlDept.DataBind();
            ddlDept.Items.Insert(0, "Select Department");

        }

        protected void btnsave_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("DeptBudgetCode.aspx");
            }

            int DeptBudgetCode = 0;
            if (!string.IsNullOrEmpty(DeptBudgetcodeID.Value))
            {
                DeptBudgetCode = int.Parse(DeptBudgetcodeID.Value);
            }





            var ChartHeading = Db.tblDeptBudgetCode.Where(x => x.DeptBudgetCodeID == DeptBudgetCode && x.CompanyID == comid).FirstOrDefault();
            try
            {
                if (ChartHeading == null)
                {

                    var NewChartHead = new tblDeptBudgetCode();
                    NewChartHead.CompanyID = comid;
                    NewChartHead.Faculty = ddlfaculty.SelectedItem.Text;
                    NewChartHead.FacultyBudgetCode = txtfacultybudgetcode.Value;
                    NewChartHead.Dept = ddlDept.SelectedItem.Text;
                    NewChartHead.DeptBudgetCode = txtdeptbudgetcode.Value;

                    Db.tblDeptBudgetCode.Add(NewChartHead);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    LoadFaculty();
                    txtfacultybudgetcode.Value = "";
                    txtdeptbudgetcode.Value = "";
                    DeptBudgetcodeID.Value = "0";
                    companyid.Value = "0";


                }
                else
                {

                    ChartHeading.CompanyID = comid;
                    ChartHeading.Faculty = ddlfaculty.SelectedItem.Text;
                    ChartHeading.FacultyBudgetCode =(txtfacultybudgetcode.Value);
                //  //  ChartHeading.Dept = ddlDept.SelectedItem.Text;
                    ChartHeading.Dept = EditDept.Value;
                    ChartHeading.DeptBudgetCode = (txtdeptbudgetcode.Value);


                    Db.Entry(ChartHeading).State = EntityState.Modified;

                    Db.SaveChanges();
                    ShowMessage("Successful");
                    LoadFaculty();
                    txtfacultybudgetcode.Value = "";
                    txtdeptbudgetcode.Value = "";
                    DeptBudgetcodeID.Value = "0";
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