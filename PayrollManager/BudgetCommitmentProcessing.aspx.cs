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
    public partial class BudgetCommitmentProcessing : System.Web.UI.Page
    {

        int comid;
        PayrollEntities Db = new PayrollEntities();
        string taball;  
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
             
                    LoadFacultyCommit();
                    LoadRefno();
                    LoadFaculty();
                    LoadDebitedAccount();

                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

                }


                if (taball != null)
                {
                    selected_tab.Value = taball;

                }

                else
                {
                    selected_tab.Value = "0";

                }
            }





        }

        private void LoadDebitedAccount()
        {
            var BankName = (from s in Db.tblCompanyBankDetails.Where(x=> x.CompanyID == comid)
                            select new { s.BankID, s.FullAccountDetail }).ToList();


            ddlaccount.DataTextField = "FullAccountDetail";
            ddlaccount.DataValueField = "BankID";
            ddlaccount.DataSource = BankName;
            ddlaccount.DataBind();
            ddlaccount.Items.Insert(0, "Select Account to be Debited");
        }

        private void LoadRefno()
        {

            var BankName = (from s in Db.tblGeneralExpenditurePaymentVoucher.Where(x=> x.CompanyID == comid)
                            select new { s.GECPVNO }).ToList();


            ddlrefno.DataTextField = "GECPVNO";
            ddlrefno.DataValueField = "GECPVNO";
            ddlrefno.DataSource = BankName;
            ddlrefno.DataBind();
            ddlrefno.Items.Insert(0, "Select Ref.No");

        }

        private void LoadFacultyCommit()
        {

            var BankName = (from s in Db.tblFaculty.Where(x=>x.CompanyId == comid)
                            select new { s.FacultyID, s.FacultyName }).ToList();


            ddlfacultycommit.DataTextField = "FacultyName";
            ddlfacultycommit.DataValueField = "FacultyID";
            ddlfacultycommit.DataSource = BankName;
            ddlfacultycommit.DataBind();
            ddlfacultycommit.Items.Insert(0, "Select Faculty");
        }


        private void LoadFaculty()
        {

            var BankName = (from s in Db.tblFaculty.Where (x=>x.CompanyId ==comid)
                            select new { s.FacultyID, s.FacultyName }).ToList();


            ddlfaculty.DataTextField = "FacultyName";
            ddlfaculty.DataValueField = "FacultyID";
            ddlfaculty.DataSource = BankName;
            ddlfaculty.DataBind();
          //  ddlfaculty.Items.Insert(0, "Select Faculty");

       


            var BankNames = (from s in Db.tblDept.Where(x =>  x.CompanyID == comid)
                            select new { s.DeptID, s.DeptName }).ToList();


            ddldept.DataTextField = "DeptName";
            ddldept.DataValueField = "DeptID";
            ddldept.DataSource = BankNames;
            ddldept.DataBind();
           // ddldept.Items.Insert(0, "Select Department");

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }



        protected void chkreject_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void btnreject_ServerClick(object sender, EventArgs e)
        {

        }

        protected void ddlfacultycommit_SelectedIndexChanged(object sender, EventArgs e)
        {

            string facultyname = ddlfacultycommit.SelectedItem.Text;


            var BankName = (from s in Db.tblDept.Where(x => x.FacultyName == facultyname && x.CompanyID == comid)
                            select new { s.DeptID, s.DeptName }).ToList();


            ddlDeptcommit.DataTextField = "DeptName";
            ddlDeptcommit.DataValueField = "DeptID";
            ddlDeptcommit.DataSource = BankName;
            ddlDeptcommit.DataBind();
            ddlDeptcommit.Items.Insert(0, "Select Department");


            taball = "1";
            selected_tab.Value = taball;


        }

        protected void ddlfaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            string faculty = ddlfaculty.SelectedItem.Text;


            var BankName = (from s in Db.tblDept.Where(x => x.FacultyName == faculty && x.CompanyID == comid)
                            select new { s.DeptID, s.DeptName }).ToList();


            ddldept.DataTextField = "DeptName";
            ddldept.DataValueField = "DeptID";
            ddldept.DataSource = BankName;
            ddldept.DataBind();
            ddldept.Items.Insert(0, "Select Department");


            taball = "0";
            selected_tab.Value = taball;

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

        }

        protected void ddlrefno_SelectedIndexChanged(object sender, EventArgs e)
        {

            string refno = ddlrefno.SelectedItem.Text;
            var getfaculty = (from s in Db.tblGeneralExpenditurePaymentVoucher.Where(s => s.GECPVNO == refno && s.CompanyID == comid)
                              select new GeneralExpenditurePaymentVoucherList

                              {
                                  Faculty = s.Faculty,
                                  Dept = s.Dept,
                                  Beneficiary = s.Beneficiary,
                                  TotalAmount = s.TotalAmount,

                              }).ToArray();

            string faculty = getfaculty[0].Faculty;
            string dept = getfaculty[0].Dept;

            ddlfaculty.ClearSelection();
            ddldept.ClearSelection();

            ddlfaculty.Items.FindByText(faculty).Selected = true;
            ddldept.Items.FindByText(dept).Selected = true;

          //  ddlfaculty.Text = getfaculty[0].Faculty;
         //   ddldept.Text = getfaculty[0].Dept;
            txtestimate.Value = Convert.ToString(getfaculty[0].TotalAmount);
            txtbenefiary.Value = getfaculty[0].Beneficiary;

            string desc;
            desc = " ";
            var checks = Db.tblGeneralExpCommit.Where(s => s.GECPVNO == refno && s.CompanyID == comid);

            int noofvalue = checks.Count();

            for (int i = 0; i < noofvalue; i++)
            {


                var getfacultydesc = (from s in Db.tblGeneralExpCommit.Where(s => s.GECPVNO == refno && s.CompanyID == comid)
                                      select new GECPVITEMLIST

                                      {
                                          Description = s.Description,


                                      }).ToArray();

                string allamount = getfacultydesc[i].Description;

                desc = desc + " " + allamount;

             }
            txtdescription.Value = desc;

        }

    protected void ddlaccount_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}