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
    public partial class SalaryScale : System.Web.UI.Page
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


                    LoadSalaryGroup();
                    LoadStaffType();
                    LoadLevel();
                    LoadStep();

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



        private void LoadStep()
        {

            var step = (from s in Db.tblGradeStep select new { s.Step }).ToList();


            ddlstep.DataTextField = "Step";
            ddlstep.DataValueField = "Step";
            ddlstep.DataSource = step;
            ddlstep.DataBind();
            ddlstep.Items.Insert(0, "Select Step");

        }

        private void LoadLevel()
        {

            var grade = (from s in Db.tblGradeStep
                         select new { s.GradeLevel }).ToList();


            ddlGradeLevel.DataTextField = "GradeLevel";
            ddlGradeLevel.DataValueField = "GradeLevel";
            ddlGradeLevel.DataSource = grade;
            ddlGradeLevel.DataBind();
            ddlGradeLevel.Items.Insert(0, "Select Grade Level");

        }

        private void LoadSalaryGroup()
        {

            var salarygroup = (from s in Db.tblSalaryGroup.Where(x=>x.CompanyID == comid)
                               select new { s.SalaryGroup, s.SalaryGroupID }).ToList();


            ddlsalarygroup.DataTextField = "SalaryGroup";
            ddlsalarygroup.DataValueField = "SalaryGroupID";
            ddlsalarygroup.DataSource = salarygroup;
            ddlsalarygroup.DataBind();
            ddlsalarygroup.Items.Insert(0, "Select Salary Group");

        }

        private void LoadStaffType()
        {

            var stafftype = (from s in Db.tblStaffTypes.Where(x=>x.CompanyID == comid)
                             select new { s.StaffTypeID, s.StaffTypeName }).ToList();


            ddlstafftype.DataTextField = "StaffTypeName";
            ddlstafftype.DataValueField = "StaffTypeID";
            ddlstafftype.DataSource = stafftype;
            ddlstafftype.DataBind();
            ddlstafftype.Items.Insert(0, "Select Staff Type");
                       
        }

        private void Save()
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {
                
                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {
               
                Response.Redirect("SalaryScale.aspx");
            }








            int salaryid = 0;
         
            if (!string.IsNullOrEmpty(salaryscaleid.Value))
            {
                salaryid = int.Parse(salaryscaleid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }


            int GL = int.Parse(ddlGradeLevel.SelectedItem.Text);
            int step = int.Parse(ddlstep.SelectedItem.Text);
            string slrygrp = ddlsalarygroup.SelectedItem.Text;
            string stfftype = ddlstafftype.SelectedItem.Text;


            


          

            var salaryscale = Db.tblSalaryScale.Where(x => x.SalaryScaleID == salaryid && x.GradeLevel == GL && x.Step== step && x.SalaryGroup == slrygrp && x.StaffType == stfftype && x.CompanyID == Instid).FirstOrDefault();

            
           
            decimal con = Decimal.Parse(txtannualbasic.Value);

            string newcon = con.ToString("#,##0.00");

            try
            {
                if (salaryscale == null)
                {
                    var Newsalaryscale = new tblSalaryScale();
                    Newsalaryscale.SalaryGroup = ddlsalarygroup.SelectedItem.Text;
                    Newsalaryscale.StaffType = ddlstafftype.SelectedItem.Text;
                    Newsalaryscale.GradeLevel = GL;
                    Newsalaryscale.Step = step;
                    decimal Annpay = (con / 12);
                    string monthpay = Annpay.ToString("#,##0.00");
                    Newsalaryscale.BasicPay = monthpay;
                   
                    
                    Newsalaryscale.AnnualBasicPay = newcon;
                    Newsalaryscale.CompanyID = comid;
                    Db.tblSalaryScale.Add(Newsalaryscale);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    LoadSalaryGroup();
                    LoadStaffType();
                    LoadLevel();
                    LoadStep();
                    txtannualbasic.Value = "";
                    txtconsol.Value = "";
                     salaryscaleid.Value = "0";
                    companyid.Value = "0";




                }
                else
                {
                    string stafftypes = ddlstafftype.SelectedItem.Text;

                    salaryscale.SalaryGroup = ddlsalarygroup.SelectedItem.Text;
                    salaryscale.StaffType = ddlstafftype.SelectedItem.Text;
                    salaryscale.GradeLevel = GL;
                    salaryscale.Step = step;
                    decimal Annpay = (con / 12);
                    string monthpay = Annpay.ToString("#,##0.00");
                    salaryscale.BasicPay = monthpay;

                  
                    salaryscale.AnnualBasicPay = newcon;

                    salaryscale.CompanyID = Instid;
                    Db.Entry(salaryscale).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    LoadSalaryGroup();
                    LoadStaffType();
                    LoadLevel();
                    LoadStep();
                    txtannualbasic.Value = "";
                    txtconsol.Value = "";
                    
                    salaryscaleid.Value = "0";
                    companyid.Value = "0";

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