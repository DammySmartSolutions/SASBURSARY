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
using static Stimulsoft.Base.StiDataLoaderHelper;


namespace PayrollManager
{
    public partial class WelcomePage : System.Web.UI.Page
    {
        Models.PayrollEntities Db = new Models.PayrollEntities();
		
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_ServerClick(object sender, EventArgs e)
        {




        }



        private void ShowMessage(string Message)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

        }

        protected void btnLoginNow_ServerClick(object sender, EventArgs e)
        {

            string Username;
            string Password;


            Username = txtusername.Value;
            Password = txtpassword.Value;

            if (Username.Contains("@") == true && Username.Contains(".") == true)
            {

            }

            else
            {
                ShowMessage("Invalid Username");
                return;
            }


            try
            {


                var query = (from g in Db.tblCreateAdmin.Where(x => x.UserName == Username && x.Password == Password)

                             select new PayrollManager.Models.Login
                             {
                                 UserName = g.UserName,
                                 Password = g.Password,
                                 AdminLname = g.AdminLname,
                                 AdminFname = g.AdminFname,
                                 AdminID = g.AdminID,
                                 CompanyID = g.CompanyID,
                                 InstitutionName = g.InstitutionName,

                             }).ToList();

                if (query.Count != 0)
                {

                    var check = (from g in Db.tblCreateAdmin.Where(x => x.UserName == Username && x.Password == Password)

                                 select new RoleUser
                                 {
                                     UserRole = g.UserRole,
                                     AdminFname = g.AdminFname,
                                     AdminLname = g.AdminLname,
                                     UserName = g.UserName,
                                     Password = g.Password,
                                     AdminID = g.AdminID,
                                     CompanyID = g.CompanyID,
                                     InstitutionName = g.InstitutionName,

                                 }).ToArray();

                    string role = check[0].UserRole;
                    string fname = check[0].AdminFname;
                    string lname = check[0].AdminLname;
                    int Companyid = check[0].CompanyID;

                    string fullname = fname + " " + lname;


                    Session["Username"] = Username;
                    Session["Password"] = Password;
                    Session["UserRole"] = role;
                    Session["Companyid"] = Companyid;
                    Session["Name"] = fullname;
                    Session["PageName"] = "WelcomePage";


                    HttpCookie CompanyInfo = new HttpCookie("CompanyInfo");
                    CompanyInfo["Companyid"] = Convert.ToString(Companyid);
                    Response.Cookies.Add(CompanyInfo);

                    DateTime globaldate = DateTime.Now.Date;

                    DateTime myowndate =  DateTime.Parse("2070/12/31");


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


                else
                {

                    ShowMessage("Invalid Username or Password!!!");
                }




            }

            catch (Exception EX)
            {
                ShowMessage(EX.Message);
            }
        }
    }
}