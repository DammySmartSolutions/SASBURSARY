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
    public partial class Faculty : System.Web.UI.Page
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
                    loadfacultytype();
                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());
                }


            }

          
            string target = Request.Form["Action"];
            if (target == "Save")
            {
                Save();
            }
        }

        private void loadfacultytype()
        {
            var allow = (from s in Db.tblStaffTypes.Where(s=>s.CompanyID == comid)
                         select new { s.StaffTypeID, s.StaffTypeName }).ToList();


            ddlfaculty.DataTextField = "StaffTypeName";
            ddlfaculty.DataValueField = "StaffTypeID";
            ddlfaculty.DataSource = allow;
            ddlfaculty.DataBind();
            ddlfaculty.Items.Insert(0, "--Select Faculty Type--");
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }


        private void ShowMessage(string Message)
        {

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('"+ Message + "')", true);

        }
        private void Save()
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("Faculty.aspx");
            }







            int facid = 0;
            if (!string.IsNullOrEmpty(facultyid.Value)) {
                 facid = int.Parse(facultyid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }



            var faculty = Db.tblFaculty.Where(x => x.FacultyID == facid && x.CompanyId == comid ).FirstOrDefault();
            try
            {
                if (faculty == null)
                {
                   
                    var NewFaculty = new tblFaculty();
                    NewFaculty.FacultyName = txtfacultyname.Value;
                    NewFaculty.FacultyType = ddlfaculty.SelectedItem.Text;
                    NewFaculty.CompanyId = comid;
                    Db.tblFaculty.Add(NewFaculty);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtfacultyname.Value = "";
                    companyid.Value = "";
                    facultyid.Value = "";
                    loadfacultytype();

                }
                else
                {
                    faculty.FacultyName = txtfacultyname.Value;
                    faculty.FacultyType = ddlfaculty.SelectedItem.Text;
                    faculty.CompanyId = comid;
                    Db.Entry(faculty).State = EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtfacultyname.Value = "";
                    companyid.Value = "";
                    facultyid.Value = "";
                    loadfacultytype();
                }

            }
            catch (Exception ex)
            {
                ShowMessage(ex. Message);

            }
            
           
         
        }
    }
}