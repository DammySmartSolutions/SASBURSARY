using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Principal;
using System.Web;
using System.Data.Entity;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.AspNet.Identity;
using PayrollManager.Models;


namespace PayrollManager
{
    public partial class SiteMaster : MasterPage
    {
        private const string AntiXsrfTokenKey = "__AntiXsrfToken";
        private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";
        private string _antiXsrfTokenValue;
        Models.PayrollEntities Db = new Models.PayrollEntities();
        protected void Page_Init(object sender, EventArgs e)
        {
            // The code below helps to protect against XSRF attacks
            var requestCookie = Request.Cookies[AntiXsrfTokenKey];
            Guid requestCookieGuidValue;
            if (requestCookie != null && Guid.TryParse(requestCookie.Value, out requestCookieGuidValue))
            {
                // Use the Anti-XSRF token from the cookie
                _antiXsrfTokenValue = requestCookie.Value;
                Page.ViewStateUserKey = _antiXsrfTokenValue;
            }
            else
            {
                // Generate a new Anti-XSRF token and save to the cookie
                _antiXsrfTokenValue = Guid.NewGuid().ToString("N");
                Page.ViewStateUserKey = _antiXsrfTokenValue;

                var responseCookie = new HttpCookie(AntiXsrfTokenKey)
                {
                    HttpOnly = true,
                    Value = _antiXsrfTokenValue
                };
                if (FormsAuthentication.RequireSSL && Request.IsSecureConnection)
                {
                    responseCookie.Secure = true;
                }
                Response.Cookies.Set(responseCookie);
            }

            Page.PreLoad += master_Page_PreLoad;
        }

        protected void master_Page_PreLoad(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Set Anti-XSRF token
                ViewState[AntiXsrfTokenKey] = Page.ViewStateUserKey;
                ViewState[AntiXsrfUserNameKey] = Context.User.Identity.Name ?? String.Empty;
            }
            else
            {
                // Validate the Anti-XSRF token
                if ((string)ViewState[AntiXsrfTokenKey] != _antiXsrfTokenValue
                    || (string)ViewState[AntiXsrfUserNameKey] != (Context.User.Identity.Name ?? String.Empty))
                {
                    throw new InvalidOperationException("Validation of Anti-XSRF token failed.");
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Companyid"] == null)
            {
                Response.Redirect("LoginPage.aspx");

            }



          else
            {
                string Username = Session["Username"].ToString();
                string Password = Session["Password"].ToString();
                string role = Session["UserRole"].ToString();


                if (!IsPostBack)
                {



                  if (role == "SuperAdmin")

                  {

                        schdetaillistid.Visible = true;
                        CreateUser.Visible = true;
                        CreateAdmin.Visible =true;
                  }



               else if (role == "EmployeeAdmin")
                {
                    //setup.Visible = false;
                    //Salary.Visible = false;
                    //payroll.Visible = false;
                    //report.Visible = false;
                }

                else if (role == "PayrollAdmin")
                {

                    //setup.Visible = false;
                    //Salary.Visible = false;
                    //employeetab.Visible = false;
                }


                else if (role == "User")
                {

                    //setup.Visible = false;
                    //Salary.Visible = false;
                    //payroll.Visible = false;
                }


                    else if (role == "SysAdministrator")
                    {
                     //   schdetaillistid.Visible = false;
                        CreateUser.Visible = true;
                    }



                    string script = "$(document).ready(function(){$('[id*=sidebarCollapse]').click();});";

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "load", script, true);
                }
            }



        }

        protected void Unnamed_LoggingOut(object sender, LoginCancelEventArgs e)
        {
            Context.GetOwinContext().Authentication.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
        }

        protected void sidebarCollapse_ServerClick(object sender, EventArgs e)
        {

        }
    }

}