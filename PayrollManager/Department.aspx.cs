using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PayrollManager.Models;

namespace PayrollManager
{
    public partial class Department : System.Web.UI.Page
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
                   

                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                }
                //string target = Request.Form["Action"];
                //if (target == "Save")
                //{
                //    Save();
                //}
            }

        }

      

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }



        private void Save()
        {

           
        }

        private void LoadFaculty()
        {
            
                var category = (from t in Db.tblFaculty.Where(x=>x.CompanyId == comid)
                                select new { t.FacultyName, t.FacultyID }).ToList();

            

            ddlfaculty.DataTextField = "FacultyName";
            ddlfaculty.DataValueField = "FacultyID";
            ddlfaculty.DataSource = category;
            ddlfaculty.DataBind();
            ddlfaculty.Items.Insert(0, "Select Faculty");





            }




        private void ShowMessage(string Message)
        {

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

        }

        protected void ddlfaculty_SelectedIndexChanged(object sender, EventArgs e)

        {
            //if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            //{

            //    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            //}

            //else
            //{

            //    Response.Redirect("Department.aspx");
            //}

            string faculty = ddlfaculty.SelectedItem.Text;

            var category = (from t in Db.tblFaculty.Where(x => x.CompanyId == comid && x.FacultyName == faculty)
                            select new { t.FacultyType,  }).ToArray();

            txtfacultytype.Value = category[0].FacultyType;

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("Department.aspx");
            }






            int Departmentid = 0;
            if (!string.IsNullOrEmpty(Deptid.Value))
            {
                Departmentid = int.Parse(Deptid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }



            var dept = Db.tblDept.Where(x => x.DeptID == Departmentid && x.CompanyID == Instid).FirstOrDefault();

            try
            {
                if (dept == null)
                {

                    int comid = int.Parse(Session["Companyid"].ToString());
                    var NewDept = new tblDept();
                    NewDept.DeptName = txtDept.Value;
                    NewDept.FacultyName = ddlfaculty.SelectedItem.Text;
                    NewDept.FacultyType = txtfacultytype.Value;
                    NewDept.CompanyID = comid;

                    Db.tblDept.Add(NewDept);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtDept.Value = "";
                    companyid.Value = "";
                    txtfacultytype.Value = "";
                    Deptid.Value = "0";
                    LoadFaculty();


                }
                else
                {
                    dept.DeptName = txtDept.Value;
                    dept.FacultyName = ddlfaculty.SelectedItem.Text;
                    dept.FacultyType = txtfacultytype.Value;
                    dept.CompanyID = comid;
                    Db.Entry(dept).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtDept.Value = "";
                    companyid.Value = "";
                    txtfacultytype.Value = "";
                    Deptid.Value = "0";
                    LoadFaculty();

                }

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }




        }
    }

        }


  
