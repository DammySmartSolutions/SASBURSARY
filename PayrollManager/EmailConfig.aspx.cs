using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PayrollManager.Models;
using System.Data.Entity;
using System.Net;
using System.Net.Mail;
using System.Configuration;
using System.Net.Configuration;
using System.Text;


namespace PayrollManager
{
    public partial class EmailConfig : System.Web.UI.Page
    {
        int comid;
        Models.PayrollEntities Db = new Models.PayrollEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Companyid"] != null)
            {
                comid = int.Parse(Session["Companyid"].ToString());
                if (!IsPostBack)
                {


                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());
                }

            }
            else
            {

                Response.Redirect("LoginPage.aspx");
            }



        }
        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }

        private void ShowMessage(string Message)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

        }




        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("EmailConfig.aspx");
            }



            try
            {
                if (txtemail.Value == "")
                {

                    ShowMessage("Please Enter the Email Address");
                    txtemail.Focus();
                    return;
                }

                if (txtpassword.Value == "")
                {

                    ShowMessage("Please Enter the Email Password");
                    txtpassword.Focus();
                    return;
                }

                if (txtemailhost.Value == "")
                {

                    ShowMessage("Please Enter the Email Host");
                    txtemailhost.Focus();
                    return;
                }


                if (txtport.Value == "")
                {

                    ShowMessage("Please Enter the Email Port");
                    txtport.Focus();
                    return;
                }



                int facid = 0;
                if (!string.IsNullOrEmpty(configid.Value))
                {
                    facid = int.Parse(configid.Value);
                }


                var facultydetail = Db.tblConfig.Where(x => x.ConfigID == facid && x.CompanyID == comid).FirstOrDefault();


                if (facultydetail == null)
                {





                    var NewFacultydetail = new tblConfig();

                    NewFacultydetail.Email = txtemail.Value;
                    NewFacultydetail.Password = txtpassword.Value;
                    NewFacultydetail.EmailHost = txtemailhost.Value;

                    NewFacultydetail.Port = int.Parse(txtport.Value);

                    NewFacultydetail.EnableSSL = chkboxssl.Checked;

                    NewFacultydetail.BodyHtml = chkboxhtml.Checked;

                    NewFacultydetail.CompanyID = comid;

                    Db.tblConfig.Add(NewFacultydetail);
                    Db.SaveChanges();



                    ShowMessage("Successful");

                  

                    txtemail.Value = "";
                    txtemailhost.Value = "";

                    txtpassword.Value = "";
                    txtport.Value = "";

                    configid.Value = "";


                }
                else
                {




                    facultydetail.Email = txtemail.Value;
                    facultydetail.Password = txtpassword.Value;
                    facultydetail.EmailHost = txtemailhost.Value;

                    facultydetail.Port = int.Parse(txtport.Value);

                    facultydetail.EnableSSL = chkboxssl.Checked;

                    facultydetail.BodyHtml = chkboxhtml.Checked;

                    facultydetail.CompanyID = comid;


                    Db.Entry(facultydetail).State = EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

              


                    txtemail.Value = "";
                    txtemailhost.Value = "";

                    txtpassword.Value = "";
                    txtport.Value = "";

                    configid.Value = "";
                }

            }


            catch (Exception ex)
            {
                asplbl.Text = ex.Message;
                ShowMessage(asplbl.Text);

            }

        }
    }
}