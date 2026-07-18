using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PayrollManager.Models;

namespace PayrollManager
{
    public partial class Unit : System.Web.UI.Page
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
                    LoadFaculty();
                    LoadDept();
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



        private void LoadDept()
        {
            var category = (from t in Db.tblDept.Where(x=>x.CompanyID== comid)
                            select new { t.DeptName, t.DeptID }).ToList();



            ddlDept.DataTextField = "DeptName";
            ddlDept.DataValueField = "DeptID";
            ddlDept.DataSource = category;
            ddlDept.DataBind();
            ddlDept.Items.Insert(0, "Select Department");


        }

        private void LoadDepartment( string Faculty)
        {
            var category = (from t in Db.tblDept.Where(x=> x.FacultyName == Faculty&& x.CompanyID==comid)
                            select new { t.DeptName, t.DeptID }).ToList();



            ddlDept.DataTextField = "DeptName";
            ddlDept.DataValueField = "DeptID";
            ddlDept.DataSource = category;
            ddlDept.DataBind();
            ddlDept.Items.Insert(0, "Select Department");

        }

        private void LoadFaculty()
        {
            var category = (from t in Db.tblFaculty.Where(X=>X.CompanyId == comid)
                            select new { t.FacultyName, t.FacultyID }).ToList();



            ddlfaculty.DataTextField = "FacultyName";
            ddlfaculty.DataValueField = "FacultyID";
            ddlfaculty.DataSource = category;
            ddlfaculty.DataBind();
            ddlfaculty.Items.Insert(0, "Select Faculty");

        }

        private void Save()
        {
            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("Unit.aspx");
            }




            int unitid = 0;
            if (!string.IsNullOrEmpty(Unitid.Value))
            {
                unitid = int.Parse(Unitid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }


            string facname = ddlfaculty.SelectedItem.Text;
            string depname = ddlDept.SelectedItem.Text;


            var getfacid = (from g in Db.tblFaculty.Where(x => x.FacultyName == facname)
                            select new facultylist
                            {
                                FacultyID = g.FacultyID,

                            }).ToArray();


            int facid = getfacid[0].FacultyID;



            var getdepid = (from g in Db.tblDept.Where(x => x.DeptName == depname)
                            select new Dept
                            {
                                DeptID = g.DeptID,

                            }).ToArray();


            int depid = getdepid[0].DeptID;


            var Units = Db.tblUnits.Where(x => x.UnitID == unitid && x.CompanyID == Instid).FirstOrDefault();

            try
            {
                if (Units == null)
                {
                    int comid = int.Parse(Session["Companyid"].ToString());
                    var NewUnit = new tblUnits();
                    NewUnit.UnitName = txtUnit.Value;
                    NewUnit.DeptName = ddlDept.SelectedItem.Text; 
                    NewUnit.FacultyName = ddlfaculty.SelectedItem.Text;
                    NewUnit.CompanyID = comid;
                    NewUnit.DeptID = depid;
                    NewUnit.FacultyID = facid;
                    Db.tblUnits.Add(NewUnit);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtUnit.Value = "";
                    Unitid.Value = "0";
                    companyid.Value = "";
                    LoadFaculty();
                    LoadDept();



                }
                else
                {

                    Units.DeptName = ddlDept.SelectedItem.Text;
                    Units.FacultyName = ddlfaculty.SelectedItem.Text;
                    Units.UnitName = txtUnit.Value;
                    Units.CompanyID = Instid;
                    Units.DeptID = depid;
                    Units.FacultyID = facid;
                    Db.Entry(Units).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtUnit.Value = "";
                    Unitid.Value = "0";
                    companyid.Value = "";
                    LoadFaculty();
                    LoadDept();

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

        protected void ddlfaculty_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("Unit.aspx");
            }

            string facultyname = ddlfaculty.SelectedItem.Text;

            LoadDepartment(facultyname);
        }
    }
}