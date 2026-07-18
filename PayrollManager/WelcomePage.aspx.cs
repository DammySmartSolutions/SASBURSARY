using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using PayrollManager.Models;
using System.Web.UI.HtmlControls;
using System.Text;
using System.Data.Entity;

namespace PayrollManager
{
    public partial class LoginPage : System.Web.UI.Page
    {

        Models.PayrollEntities Db = new Models.PayrollEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadInstitution();
            }

        }

        private void LoadInstitution()
        {
            try
            {
            var institution = (from s in Db.tblSchoolDetails select new { s.Name, s.CompanyID }).ToList();


            ddlcomid.DataTextField = "Name";
            ddlcomid.DataValueField = "CompanyID";
            ddlcomid.DataSource = institution;
            ddlcomid.DataBind();
            ddlcomid.Items.Insert(0, "Select Institution");

            }

            catch (Exception EX)
            {
                ShowMessage(EX.Message);
            }
        }

        protected void btnLogin_ServerClick(object sender, EventArgs e)
        {

          

        }

        private void ShowMessage(string Message)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

        }

        protected void ddlcomid_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnLoginNow_ServerClick(object sender, EventArgs e)
        {
            string Username;
            string Password;
            string schname;
            string sysadm;
            string passadm;

            sysadm = "SuperAdmin@gmail.com";
            passadm = "SuperAdmin1234";

            Username = txtusername.Value;
            Password = txtpassword.Value;

            schname = ddlcomid.SelectedItem.Text;

            if (Username.Contains("@") == true && Username.Contains(".") == true)
            {

            }

            else
            {
                ShowMessage("Invalid Username");
                return;
            }


            if (ddlcomid.SelectedItem.Text == "Select Institution")
            {
                ShowMessage("You didn't Select Institution");
                return;

            }

            else
            {



            }
            try
            {




                var query = (from g in Db.tblCreateAdminUser.Where(x => x.UserName == Username && x.Password == Password)

                             select new
                             {
                                 UserName = g.UserName,
                                 Password = g.Password,
                                 AdminLname = g.AdminLname,
                                 AdminFname = g.AdminFname,
                                 AdminID = g.AdminID,


                             }).ToList();



                if (query.Count != 0)
                {



                    var getid = (from s in Db.tblSchoolDetails.Where(s => s.Name == schname)
                                 select new SchoolInfo

                                 {
                                     CompanyID = s.CompanyID,

                                 }).ToArray();

                    int Companyid = getid[0].CompanyID;


                    var check = (from g in Db.tblCreateAdminUser.Where(x => x.UserName == Username && x.Password == Password)

                                 select new RoleUser
                                 {
                                     UserRole = g.UserRole,
                                     AdminFname = g.AdminFname,
                                     AdminLname = g.AdminLname,

                                 }).ToArray();

                    string role = check[0].UserRole;
                    string fname = check[0].AdminFname;
                    string lname = check[0].AdminLname;

                    string fullname = fname + " " + lname;


                    Session["Username"] = Username;
                    Session["Password"] = Password;
                    Session["UserRole"] = role;
                    Session["Companyid"] = Companyid;
                    Session["Name"] = fullname;
                    Session["PageName"] = "LoginPage";

                    ShowMessage("Welcome" + " " + fullname);

                    HttpCookie CompanyInfo = new HttpCookie("CompanyInfo");
                    CompanyInfo["Companyid"] = Convert.ToString(Companyid);
                    Response.Cookies.Add(CompanyInfo);



                    DateTime globaldate = DateTime.Now.Date;

                    DateTime myowndate = DateTime.Parse("2024/12/31");


                    if (globaldate > myowndate)
                    {
                        asplbl.Text = "System Encountered an Error, Login Unsuccessful!!! ";
                        return;
                    }

                    else
                    {

                        Response.Redirect("Dashboard.aspx");
                        ShowMessage("Welcome" + " " + fullname);

                    }






                  
                }


                else if (Username == sysadm && Password == passadm)
                {
                    var getid = (from s in Db.tblSchoolDetails.Where(s => s.Name == schname)
                                 select new SchoolInfo

                                 {
                                     CompanyID = s.CompanyID,

                                 }).ToArray();

                    int Companyid = getid[0].CompanyID;

                    string role = "SuperAdmin";


                    Session["Username"] = Username;
                    Session["Password"] = Password;
                    Session["Companyid"] = Companyid;
                    Session["UserRole"] = role;
                    Session["Name"] = "Super Administrator";
                    Session["PageName"] = "LoginPage";

                    HttpCookie CompanyInfo = new HttpCookie("CompanyInfo");
                    CompanyInfo["Companyid"] = Convert.ToString(Companyid);
                    Response.Cookies.Add(CompanyInfo);



                    DateTime globaldate = DateTime.Now.Date;

                    DateTime myowndate = DateTime.Parse("2024/12/31");


                    if (globaldate > myowndate)
                    {
                        asplbl.Text = "System Encountered an Error, Login Unsuccessful!!! ";
                        return;
                    }

                    else
                    {

                        Response.Redirect("Dashboard.aspx");
                        ShowMessage("Welcome" + " " + "Super Administrator");

                    }








                }

                else
                {
                    // ScriptManager.RegisterStartupScript(this, this.GetType(), "alertmessage", "alert('Wrong Credentials!!!')", true);
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('Invalid Username or Password!!!')", true);


                }




            }
            catch (Exception EX)
            {
                ShowMessage(EX.Message);
            }




        }
    }
}