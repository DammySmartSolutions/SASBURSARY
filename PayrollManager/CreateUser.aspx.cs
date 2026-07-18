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
    public partial class CreateUser : System.Web.UI.Page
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


                    LoadRoles();
                    LoadAccountingPoint();
                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());
                }



            }

                  

            string target = Request.Form["Action"];
                if (target == "Save")
                {
                    Save();
                }

         

        }

        private void LoadAccountingPoint()
        {
            var getaccpt = (from s in Db.tblAccountingPoint.Where(s => s.CompanyID == comid)
                            select new
                            {

                                s.AccountingPointID,
                                s.AccountingPoint,

                            }).ToList();

            ddlaccountingpt.DataTextField = "AccountingPoint";
            ddlaccountingpt.DataValueField = "AccountingPointID";
            ddlaccountingpt.DataSource = getaccpt;
            ddlaccountingpt.DataBind();
            ddlaccountingpt.Items.Insert(0, "--Select Accounting Point--");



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
            ddluser.Items.Insert(0, "--Select User Role--");



        }

        private void Save()

        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("CreateUser.aspx");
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

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }



            if (Adminid == 0)
            {

                var chkemail = Db.tblCreateAdmin.Where(x => x.UserName == user).FirstOrDefault();
                if (chkemail == null)
                {

                }
                else
                {
                    ShowMessage("Email Address/User Name Already Exist!, Kindly Use another Email Address/User Name!!!");

                    return;


                }
            }
            

            var getid = (from s in Db.tblSchoolDetails.Where(s => s.CompanyID == comid)
                         select new SchoolInfo

                         {
                          
                             Name = s.Name,

                         }).ToArray();

            string Schname = getid[0].Name;


            var CreateUser = Db.tblCreateAdmin.Where(x => x.AdminID == Adminid && x.CompanyID == Instid).FirstOrDefault();



            if(ddlaccountingpt.SelectedItem.Text == "--Select Accounting Point--")
            {

                ddlaccountingpt.Focus();
                ShowMessage("Kindly Select an Accounting Point!!!");
                return;

            }


            if (ddluser.SelectedItem.Text == "--Select User Role--")
            {

                ddluser.Focus();
                ShowMessage("Kindly Select User Role!!!");
                return;

            }

            try
            {
                if (CreateUser == null)
                {
                    var NewUser = new tblCreateAdmin();
                    NewUser.AdminFname = txtfirstname.Value.ToUpper(); 
                    NewUser.AdminLname = txtlastname.Value.ToUpper();
                    NewUser.UserName = txtusername.Value;
                    NewUser.Password = txtpassword.Value;
                    NewUser.UserRole = ddluser.SelectedItem.Text;
                    NewUser.CompanyID = comid;
                    NewUser.InstitutionName = Schname;
                    NewUser.AccountingPoint = ddlaccountingpt.SelectedItem.Text;
                    Db.tblCreateAdmin.Add(NewUser);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtfirstname.Value ="";
                    txtlastname.Value = "";
                    txtusername.Value = "";
                    txtpassword.Value = "";
                    LoadRoles();
                    adminid.Value = "0";
                    companyid.Value = "0";
                }
                else
                {
                    var getname= (from s in Db.tblSchoolDetails.Where(s => s.CompanyID == Instid)
                                 select new SchoolInfo

                                 {

                                     Name = s.Name,

                                 }).ToArray();

                    string EditSchname = getname[0].Name;

                    CreateUser.UserName = txtusername.Value;
                    CreateUser.AdminFname = txtfirstname.Value.ToUpper();
                    CreateUser.AdminLname = txtlastname.Value.ToUpper();
                    CreateUser.Password = txtpassword.Value;
                    CreateUser.UserRole = ddluser.SelectedItem.Text;
                    CreateUser.CompanyID = Instid;
                    CreateUser.InstitutionName = EditSchname;
                    CreateUser.AccountingPoint = ddlaccountingpt.SelectedItem.Text;

                    Db.Entry(CreateUser).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtfirstname.Value = "";
                    txtlastname.Value = "";
                    txtusername.Value = "";
                    txtpassword.Value = "";
                    adminid.Value = "0";
                    companyid.Value = "0";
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