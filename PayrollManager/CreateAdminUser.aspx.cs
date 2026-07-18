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
    public partial class CreateAdminUser : System.Web.UI.Page
    {
        Models.PayrollEntities Db = new Models.PayrollEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Companyid"] == null)
            {
                Response.Redirect("LoginPage.aspx");

            }

            else
            {
              ///  comid = int.Parse(Session["Companyid"].ToString());

                if (!IsPostBack)
                {


                    LoadRoles();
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



        private void LoadRoles()
        {

            var allow = (from s in Db.tblRoleofUser select new { s.UserRole }).ToList();


            ddluser.DataTextField = "UserRole";
            ddluser.DataValueField = "UserRole";
            ddluser.DataSource = allow;
            ddluser.DataBind();
            ddluser.Items.Insert(0, "Select User Role");



        }

        private void Save()

        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("CreateAdminUser.aspx");
            }


            string user = txtusername.Value;

            if (user.Contains("@") == true && user.Contains(".") == true)
            {

            }

            else
            {
                ShowMessage("Invalid Username");
                return;
            }





            int Adminid = 0;

            if (!string.IsNullOrEmpty(adminid.Value))
            {
                Adminid = int.Parse(adminid.Value);
            }

           


            if (Adminid == 0)
            {

                var chkemail = Db.tblCreateAdminUser.Where(x => x.UserName == user).FirstOrDefault();
                if (chkemail == null)
                {

                }
                else
                {
                    ShowMessage("Email Address/User Name Already Exist!, Kindly Use another Email Address/User Name!!!");

                    return;


                }
            }


          


            var CreateUser = Db.tblCreateAdminUser.Where(x => x.AdminID == Adminid).FirstOrDefault();


            try
            {
                if (CreateUser == null)
                {
                    var NewUser = new tblCreateAdminUser();
                    NewUser.AdminFname = txtfirstname.Value;
                    NewUser.AdminLname = txtlastname.Value;
                    NewUser.UserName = txtusername.Value;
                    NewUser.Password = txtpassword.Value;
                    NewUser.UserRole = ddluser.SelectedItem.Text;
                    
                    Db.tblCreateAdminUser.Add(NewUser);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtfirstname.Value = "";
                    txtlastname.Value = "";
                    txtusername.Value = "";
                    txtpassword.Value = "";
                    LoadRoles();
                    adminid.Value = "0";
                    
                }
                else
                {

                    CreateUser.UserName = txtusername.Value;
                    CreateUser.AdminFname = txtfirstname.Value;
                    CreateUser.AdminLname = txtlastname.Value;
                    CreateUser.Password = txtpassword.Value;
                    CreateUser.UserRole = ddluser.SelectedItem.Text;
                   
                    Db.Entry(CreateUser).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtfirstname.Value = "";
                    txtlastname.Value = "";
                    txtusername.Value = "";
                    txtpassword.Value = "";
                    adminid.Value = "0";
                
                    LoadRoles();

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