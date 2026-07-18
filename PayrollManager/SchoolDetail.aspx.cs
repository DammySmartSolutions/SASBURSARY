using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Drawing;
using System.IO;
using PayrollManager.Models;
using System.Data.Entity;



namespace PayrollManager
{
    public partial class SchoolDetail : System.Web.UI.Page
    {


        Models.PayrollEntities Db = new Models.PayrollEntities();

        string LogoAddress;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Companyid"] == null)
            {
                Response.Redirect("LoginPage.aspx");

            }
            else
            { 

            if (!IsPostBack)
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());
            }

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

        protected void btnupload_Click(object sender, EventArgs e)
        {


            if (Session["CheckRefresh"] .ToString() == ViewState["CheckRefresh"].ToString ())
            {
                label1.Text = "Hello";
               Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());
               
            }

            else
            {
             label1.Text =   "Page Refreshed";
                Response.Redirect("SchoolDetail.aspx");
            }


            string strFileName;
            string strFilePath;
            string strFolder;
            strFolder = Server.MapPath("./img/");
            strFileName = myfile.PostedFile.FileName;
            strFileName = Path.GetFileName(strFileName);

            if (myfile.Value != "")
            {
                if (!Directory.Exists(strFolder))
                {
                    Directory.CreateDirectory(strFolder);
                }

                strFilePath = strFolder + strFileName;

                if (File.Exists(strFilePath))
                {
                    ShowMessage("Already Exists on the Server!");

                    //    ImgSchlogo.ImageUrl = strFilePath;

                    SchoolLogo.Src = "img/" + strFileName;
                }
               
                else
                {

                    myfile.PostedFile.SaveAs(strFilePath);
                    ShowMessage("Uploaded Successfully!");

                    SchoolLogo.Src = "img/" + strFileName;
                }
            }

            else
            {
                ShowMessage("Click to select the file to Upload"); 
            }

            schlogo.Value = "img/" + strFileName;
            LogoAddress = schlogo.Value;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {
               // label1.Text = "Hello";
                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {
            //    label1.Text = "Page Refreshed";
                Response.Redirect("SchoolDetail.aspx");
            }

            int schdetailid = 0;
            if (!string.IsNullOrEmpty(schid.Value))
            {
                schdetailid = int.Parse(schid.Value);
            }

            int instid = 0;

            if (!string.IsNullOrEmpty(companyid.Value))
            {
                instid = int.Parse(companyid.Value);
            }


            var getcomid = Db.tblCompanyid.ToArray();
            int comid = getcomid[0].CompanyID;
            int nwcompid = comid + 1;




            var saveschdetail = Db.tblSchoolDetails.Where(x => x.SchoolID == schdetailid && x.CompanyID== instid).FirstOrDefault();
            try
            {
                if (saveschdetail == null)
                {

                    if (Db.Database.Connection.State == System.Data.ConnectionState.Closed)
                    {


                        Db.Database.Connection.Open();

                    }
                    var newcomid = Db.tblCompanyid.Where(x=>x.CompanyID == comid).FirstOrDefault();
                    newcomid.CompanyID = nwcompid;
                    Db.Entry(newcomid).State = EntityState.Modified;
                    Db.SaveChanges();

                    if (Db.Database.Connection.State == System.Data.ConnectionState.Closed)
                    {


                        Db.Database.Connection.Open();
                    }

                    var NewSchdetail = new tblSchoolDetails();
                    NewSchdetail.Name = txtname.Value;
                    NewSchdetail.Address = txtaddress.Value;
                    NewSchdetail.Phone = txtphone.Value;
                    NewSchdetail.Email = txtemail.Value;
                    NewSchdetail.Logo = schlogo.Value;
                    NewSchdetail.CompanyID = nwcompid;

                    Db.tblSchoolDetails.Add(NewSchdetail);
                    Db.SaveChanges();
                    
                    

                    ShowMessage("Successful");
                    txtname.Value = "";
                    txtaddress.Value = "";
                    txtphone.Value = "";
                    txtemail.Value = "";
                    SchoolLogo.Src = "";
                    companyid.Value = "";
                }
                else
                {

                    if (Db.Database.Connection.State == System.Data.ConnectionState.Closed)
                    {


                        Db.Database.Connection.Open();
                    }


                    string schimg = schlogo.Value;
                    saveschdetail.Name = txtname.Value;
                    saveschdetail.Address = txtaddress.Value;
                    saveschdetail.Phone = txtphone.Value;
                    saveschdetail.Email = txtemail.Value;
                    saveschdetail.Logo = schimg;
                    saveschdetail.CompanyID = instid;

                    Db.Entry(saveschdetail).State = EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtname.Value = "";
                    txtaddress.Value = "";
                    txtphone.Value = "";
                    txtemail.Value = "";
                    SchoolLogo.Src = "";
                    companyid.Value = "";
                }

            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }




        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            var getlogo = (from t in Db.tblSchoolDetails
                           select new SchoolInfo
                           {
                               Logo = t.Logo,

                           }).ToArray();
           
          string logoaddress = getlogo[0].Logo;
           // SchoolLogo.Src = logoaddress;

        }
    }
}