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
    public partial class SendEmail : System.Web.UI.Page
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
        protected void btnsendmail_Click(object sender, EventArgs e)
        {
            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("SendEmail.aspx");
            }

            try { 

            var checks = Db.tblEmployees.Where(x => x.StaffStatus== "ACTIVE" || x.StaffStatus=="LEAVE" && x.CompanyID == comid);

            int noofvalue = checks.Count();


            for (int i = 0; i < noofvalue; i++)
            {

                var getvalues = (from t in Db.tblEmployees.Where(x => x.CompanyID == comid && x.StaffStatus == "ACTIVE" || x.StaffStatus == "LEAVE")
                                 select new EmployeeData
                                 {
                                     EmailAddress = t.EmailAddress,
                                   StaffID = t.StaffID,
                                   BursaryID = t.BursaryID,

                                 }).ToArray();

                string emailaddress = getvalues[i].EmailAddress;
                    int staffcode = getvalues[i].BursaryID;
                string staffid = getvalues[i].StaffID;
                string currentMonth = DateTime.Now.ToString("MMMM");
                  string currentYear = DateTime.Now.Year.ToString();

                    var getdetails = (from t in Db.tblCreatePayroll.Where(x => x.CompanyID == comid && x.StaffStatus == "ACTIVE" || x.StaffStatus=="LEAVE" && x.Month == currentMonth && x.Year == currentYear && x.StaffID== staffid || x.StaffCode==staffcode)
                                     select new CreatePayrollList
                                     {
                                         Staff_Names = t.Staff_Names,
                                       BasicPay   = t.BasicPay,
                                         Pension = t.Pension,
                                         Tax = t.Tax,
                                         GrossPay = t.GrossPay,
                                         Netpay = t.Netpay,

                                     }).ToArray();

                    string name = getdetails[0].Staff_Names;
                    string basic = getdetails[0].BasicPay;
                    string pens = getdetails[0].Pension;
                    string tax = getdetails[0].Tax;
                    string gross = getdetails[0].GrossPay;
                    string Net = getdetails[0].Netpay;

                    string newemailaddress = emailaddress.Trim();

                   
                   string title = "Dear " + name + ",\n\n\n\n";

                    string body = "These are the details of your PaySlip:\n\n\n "+
                       
                        "Basic Pay:\t " + basic + " \n\n" +
                        "Pension:\t   " + pens + " \n\n" +
                         "Tax:\t\t\t   " + tax + " \n\n" +
                        "Gross Pay:\t   " + gross + "\n\n " +
                         "Net Pay:\t   " + Net + "\n\n\n\n "+
                    "Thanks.\n\n\n "+
                    
                    "OOU BURSARY";

                    string newbody = body.ToUpper();
                    
                    string bodymessage = title + newbody;


                    //    SmtpSection smtpSection = (SmtpSection)ConfigurationManager.GetSection("system.net/mailSettings/smtp");


                    //using (MailMessage mm = new MailMessage(smtpSection.From, newemailaddress))
                    //{
                    //    mm.Subject = txtsubject.Value.Trim();
                    //    mm.Body = bodymessage;
                    //    mm.IsBodyHtml = false;
                    //    SmtpClient smtp = new SmtpClient();
                    //    smtp.Host = smtpSection.Network.Host;
                    //    smtp.EnableSsl = smtpSection.Network.EnableSsl;
                    //    NetworkCredential networkCred = new NetworkCredential(smtpSection.Network.UserName, smtpSection.Network.Password);
                    //    smtp.UseDefaultCredentials = smtpSection.Network.DefaultCredentials;
                    //    smtp.Credentials = networkCred;
                    //    smtp.Port = smtpSection.Network.Port;
                    //    smtp.Send(mm);
                    //    //  ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Email sent.');", true);
                    //    ShowMessage("Email Sent Successfully");
                    //}

                    var config = (from s in Db.tblConfig.Where(x=>x.CompanyID == comid)
                                  select new 
                                  {

                                      Email = s.Email,

                                      Password = s.Password,


                                      EmailHost = s.EmailHost,
                                      Port = s.Port,
                                      EnableSSL = s.EnableSSL,
                                      BodyHtml = s.BodyHtml,



                                  }).ToArray();


                    string Senderemail = config[0].Email;

                    string password = config[0].Password;

                    string host = config[0].EmailHost;

                    int port = config[0].Port;

                    bool ssl = config[0].EnableSSL;

                    bool bodyhtml = config[0].BodyHtml;

                    string subject = txtsubject.Value.Trim();



                    MailMessage message = new System.Net.Mail.MailMessage(Senderemail, newemailaddress.Trim(), ""+ subject+"", bodymessage.ToString());

                    SmtpClient smtp = new SmtpClient();

                    smtp.Host = host;


                    smtp.Port = port;

                    smtp.Credentials = new System.Net.NetworkCredential(Senderemail, password);

                    smtp.EnableSsl = ssl;


                    message.IsBodyHtml = bodyhtml;

                    smtp.Send(message);




                }

                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Email sent.');", true);
                ShowMessage("Email Sent Successfully");


            }





            catch (SmtpException ex)
            {


                string msg = "Mail cannot be sent because of the network/server problem:";
                msg += ex.Message;
                ShowMessage("msg"); 
                //throw new Exception(msg);

            }

        }

    }
}