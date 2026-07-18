using PayrollManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PayrollManager
{
    public partial class AllowanceScaleFlat : System.Web.UI.Page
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
                LoadAllowanceName();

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




        private void Save()
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("AllowanceScaleFlat.aspx");
            }








            int allowscid = 0;

            if (!string.IsNullOrEmpty(allowscaleflatid.Value))
            {
                allowscid = int.Parse(allowscaleflatid.Value);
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







            var allowscale = Db.tblAllowanceScaleFlat.Where(x => x.AllowanceScaleID == allowscid && x.GradeLevel == GL && x.Step == step && x.SalaryGroup == slrygrp && x.StaffType == stfftype && x.CompanyID == comid).FirstOrDefault();



            decimal basic = Decimal.Parse(txtbasicpay.Value);

            string newbasic = basic.ToString("#,##0.00");
          
            decimal annbasic = Decimal.Parse(txtannual.Value);
            string Abasic = annbasic.ToString("#,##0.00");


            try
            {
                if (allowscale == null)
                {
                    var Newsalaryscale = new tblAllowanceScaleFlat();
                    Newsalaryscale.SalaryGroup = ddlsalarygroup.SelectedItem.Text;
                    Newsalaryscale.StaffType = ddlstafftype.SelectedItem.Text;
                    Newsalaryscale.GradeLevel = GL;
                    Newsalaryscale.Step = step;
                    Newsalaryscale.BasicPay = newbasic;
                    Newsalaryscale.AnnualBasicPay = Abasic;
                    Newsalaryscale.Allowance = ddlallow.SelectedItem.Text;
                   

                    decimal amt = Decimal.Parse(txtamount.Value);
                    Newsalaryscale.Amount = amt.ToString("#,##0.00");
                  
                    Newsalaryscale.CompanyID = comid;


                    Db.tblAllowanceScaleFlat.Add(Newsalaryscale);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    LoadSalaryGroup();
                    LoadStaffType();
                    LoadLevel();
                    LoadStep();
                    LoadAllowanceName();
                    txtbasicpay.Value = "";
                    txtannual.Value = "";
                    txtamount.Value = "";
                  
                    allowscaleflatid.Value = "0";
                    companyid.Value = "0";




                }
                else
                {
                    string stafftypes = ddlstafftype.SelectedItem.Text;

                    allowscale.SalaryGroup = ddlsalarygroup.SelectedItem.Text;
                    allowscale.StaffType = ddlstafftype.SelectedItem.Text;
                    allowscale.GradeLevel = GL;
                    allowscale.Step = step;
                    allowscale.BasicPay = newbasic;
                    allowscale.AnnualBasicPay = Abasic;
                    allowscale.Allowance = ddlallow.SelectedItem.Text;


                    decimal amt = Decimal.Parse(txtamount.Value);

                    allowscale.Amount = amt.ToString("#,##0.00");
                    allowscale.CompanyID = comid;


                    Db.Entry(allowscale).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    LoadSalaryGroup();
                    LoadStaffType();
                    LoadLevel();
                    LoadStep();
                    LoadAllowanceName();
                    txtbasicpay.Value = "";
                    txtannual.Value = "";
                    txtamount.Value = "";
                    companyid.Value = "0";
                    allowscaleflatid.Value = "0";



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

        private void LoadAllowanceName()
        {
            var allow = (from s in Db.tblAllowances.Where(x => x.CompanyID == comid)
                         select new { s.AllowanceName, s.AllowanceID }).ToList();


            ddlallow.DataTextField = "AllowanceName";
            ddlallow.DataValueField = "AllowanceID";
            ddlallow.DataSource = allow;
            ddlallow.DataBind();
            ddlallow.Items.Insert(0, "Select Allowance Name");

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


            var grade = (from s in Db.tblGradeStep select new { s.GradeLevel }).ToList();


            ddlGradeLevel.DataTextField = "GradeLevel";
            ddlGradeLevel.DataValueField = "GradeLevel";
            ddlGradeLevel.DataSource = grade;
            ddlGradeLevel.DataBind();
            ddlGradeLevel.Items.Insert(0, "Select Grade Level");

        }

        private void LoadStaffType()
        {


            var stafftype = (from s in Db.tblStaffTypes.Where(x => x.CompanyID == comid)
                             select new { s.StaffTypeID, s.StaffTypeName }).ToList();


            ddlstafftype.DataTextField = "StaffTypeName";
            ddlstafftype.DataValueField = "StaffTypeID";
            ddlstafftype.DataSource = stafftype;
            ddlstafftype.DataBind();
            ddlstafftype.Items.Insert(0, "Select Staff Type");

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

        protected void ddlstep_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("AllowanceScaleFlat.aspx");
            }


            string slrygrp = ddlsalarygroup.SelectedItem.Text;
            string stfftype = ddlstafftype.SelectedItem.Text;
            int grade = int.Parse(ddlGradeLevel.SelectedItem.Text);
            int step = int.Parse(ddlstep.SelectedItem.Text);

            var getpay = (from t in Db.tblSalaryScale.Where(t => t.SalaryGroup == slrygrp && t.StaffType == stfftype && t.GradeLevel == grade && t.Step == step && t.CompanyID ==comid)
                          select new SalaryScaleList
                          {

                              BasicPay = t.BasicPay,
                              AnnualBasicPay = t.AnnualBasicPay,

                          }).ToArray();

            string  basic = getpay[0].BasicPay;
            string annbasic = getpay[0].AnnualBasicPay;

            // txtbasicpay.Value = basic;
            // txtannual.Value = annbasic;

            txtbasicpay.Value = basic.Replace(",", "");
            txtannual.Value = annbasic.Replace(",", "");



        }
    }
}