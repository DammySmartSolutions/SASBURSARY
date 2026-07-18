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
    public partial class EmployeeTab : System.Web.UI.Page
    {
        string taball;
        int comid;
        Models.PayrollEntities Db = new Models.PayrollEntities();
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
                    LoadStateofOrigin();
                    LoadFaculty();
                    LoadStaffType();
                    LoadStaffStatus();
                    LoadRelationship();
                    LoadBankNames();
                    //   LoadDesignation();
                    //   LoadSalaryGroup();
                    LoadGradelevel();
                    LoadStep();
                    LoadJobStatus();
                    LoadPFANames();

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
               

            ClientScript.RegisterStartupScript(this.GetType(), "selectedTab", "$('#tabs').tabs({selected: " + tab_index.Value + "});", true);
           
            
        

        }

        private void LoadPFANames()
        {
            var category = (from t in Db.tblPensionFundAdministrator.Where(x => x.CompanyID == comid)
                            select new { t.PFA, t.PFAID }).ToList();

            ddlpfa.DataTextField = "PFA";
            ddlpfa.DataValueField = "PFAID";
            ddlpfa.DataSource = category;
            ddlpfa.DataBind();
            ddlpfa.Items.Insert(0, "Select PFA");
        }

        private void LoadJobStatus()
        {

            var category = (from t in Db.tblJobStatus.Where(x=>x.CompanyID == comid)
                            select new { t.JobStatus, t.JobstatusID }).ToList();

            ddlJobStatus.DataTextField = "JobStatus";
            ddlJobStatus.DataValueField = "JobstatusID";
            ddlJobStatus.DataSource = category;
            ddlJobStatus.DataBind();
            ddlJobStatus.Items.Insert(0, "Select Job Status");
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }








        private void LoadStep()
        {
            var category = (from t in Db.tblGradeStep
                            select new { t.Step }).ToList();

            ddlstep.DataTextField = "Step";
            ddlstep.DataValueField = "Step";
            ddlstep.DataSource = category;
            ddlstep.DataBind();
            ddlstep.Items.Insert(0, "Select Step");
        }

        private void LoadGradelevel()
        {
            var category = (from t in Db.tblGradeStep
                            select new { t.GradeLevel }).ToList();

            ddlgrade.DataTextField = "GradeLevel";
            ddlgrade.DataValueField = "GradeLevel";
            ddlgrade.DataSource = category;
            ddlgrade.DataBind();
            ddlgrade.Items.Insert(0, "Select Grade Level");
        }

        private void LoadSalaryGroup(string stafftype)
        {
            var category = (from t in Db.tblSalaryGroup.Where(t=>t.StaffType == stafftype && t.CompanyID ==comid)
                            select new { t.SalaryGroup, t.SalaryGroupID }).ToList();

            ddlsalary.DataTextField = "SalaryGroup";
            ddlsalary.DataValueField = "SalaryGroupID";
            ddlsalary.DataSource = category;
            ddlsalary.DataBind();
            ddlsalary.Items.Insert(0, "Select Salary Group");


        }

        private void LoadDesignation(string stafftype, string stafftypeclass)
        {
            var category = (from t in Db.tblStaffDesignation.Where(t => t.StaffTypes == stafftype && t.CompanyID == comid && t.StaffTypesClass== stafftypeclass)
                            select new { t.StaffDeg, t.StaffDesnID }).ToList();

            ddldesg.DataTextField = "StaffDeg";
            ddldesg.DataValueField = "StaffDesnID";
            ddldesg.DataSource = category;
            ddldesg.DataBind();
            ddldesg.Items.Insert(0, "Select Staff Designation");

        }

        private void LoadBankNames()
        {
            var category = (from t in Db.tblBankName
                            select new { t.BankName }).ToList();

            ddlbankname.DataTextField = "BankName";
            ddlbankname.DataValueField = "BankName";
            ddlbankname.DataSource = category;
            ddlbankname.DataBind();
            ddlbankname.Items.Insert(0, "Select Bank Name");
        }

        private void LoadRelationship()
        {
            var category = (from t in Db.tblRelationship
                            select new { t.Relationship }).ToList();

            ddlrelationship.DataTextField = "Relationship";
            ddlrelationship.DataValueField = "Relationship";
            ddlrelationship.DataSource = category;
            ddlrelationship.DataBind();
            ddlrelationship.Items.Insert(0, "Select Relationship");

        }

        private void LoadStaffStatus()
        {
            var category = (from t in Db.tblEmployeeClass.Where(t=>t.CompanyID == comid)
                            select new { t.EmpClass, t.EmpClassID }).ToList();



            ddlstaffstatus.DataTextField = "EmpClass";
            ddlstaffstatus.DataValueField = "EmpClassID";
            ddlstaffstatus.DataSource = category;
            ddlstaffstatus.DataBind();
            ddlstaffstatus.Items.Insert(0, "Select Staff Status");

        }

        private void LoadStaffType()
        {
            var category = (from t in Db.tblStaffTypes.Where(t=> t.CompanyID ==comid)
                            select new { t.StaffTypeName, t.StaffTypeID }).ToList();



            ddlstafftype.DataTextField = "StaffTypeName";
            ddlstafftype.DataValueField = "StaffTypeID";
            ddlstafftype.DataSource = category;
            ddlstafftype.DataBind();
            ddlstafftype.Items.Insert(0, "Select Staff Type");

        }

        private void LoadStateofOrigin()
        {

            var category = (from t in Db.tblStateofOrigin
                            select new { t.State}).ToList();



            ddlstateoforigin.DataTextField = "State";
            ddlstateoforigin.DataValueField = "State";
            ddlstateoforigin.DataSource = category;
            ddlstateoforigin.DataBind();
            ddlstateoforigin.Items.Insert(0, "Select State");

        }

        private void LoadFaculty()
        {
            var category = (from t in Db.tblFaculty.Where(t=> t.CompanyId==comid)
                            select new { t.FacultyName, t.FacultyID }).ToList();



            ddlfaculty.DataTextField = "FacultyName";
            ddlfaculty.DataValueField = "FacultyID";
            ddlfaculty.DataSource = category;
            ddlfaculty.DataBind();
            ddlfaculty.Items.Insert(0, "Select Faculty");

        }

        protected void ddlstateoforigin_SelectedIndexChanged(object sender, EventArgs e)
        {
            string state = ddlstateoforigin.SelectedItem.Text;

            LoadLocalGovt(state);
            taball = "0";
            selected_tab.Value = taball;

        }

        private void LoadLocalGovt(string state)
        {

            
            var category = (from t in Db.tblLocalGovt.Where(x=>x.State == state)
                            select new { t.LocalGovt}).ToList();



            ddllocalgovt.DataTextField = "LocalGovt";
            ddllocalgovt.DataValueField = "LocalGovt";
            ddllocalgovt.DataSource = category;
            ddllocalgovt.DataBind();
            ddllocalgovt.Items.Insert(0, "Select Local Govt");

        }

        protected void ddlfaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            string faculty = ddlfaculty.SelectedItem.Text;

            LoadDepartment(faculty);
            taball = "0";
            selected_tab.Value = taball;

        }

        private void LoadDepartment(string faculty)
        {

            var category = (from t in Db.tblDept.Where(x => x.FacultyName == faculty && x.CompanyID ==comid)
                            select new { t.DeptName, t.DeptID }).ToList();



            ddlDept.DataTextField = "DeptName";
            ddlDept.DataValueField = "DeptID";
            ddlDept.DataSource = category;
            ddlDept.DataBind();
            ddlDept.Items.Insert(0, "Select Dept");

        }

        protected void ddlDept_SelectedIndexChanged(object sender, EventArgs e)
        {
            string dept = ddlDept.SelectedItem.Text;

            LoadUnit(dept);
            taball = "0";
            selected_tab.Value = taball;

        }

        private void LoadUnit(string dept)
        {

            var category = (from t in Db.tblUnits.Where(x => x.DeptName == dept && x.CompanyID ==comid)
                            select new { t.UnitName, t.UnitID }).ToList();



            ddlunit.DataTextField = "UnitName";
            ddlunit.DataValueField = "UnitID";
            ddlunit.DataSource = category;
            ddlunit.DataBind();
            ddlunit.Items.Insert(0, "Select Unit");


        }

        protected void ddlstafftype_SelectedIndexChanged(object sender, EventArgs e)
        {

            string stafftype = ddlstafftype.SelectedItem.Text;

            LoadStafftypeClass(stafftype);
            //LoadDesignation(stafftype);
            //LoadSalaryGroup(stafftype);
            taball = "0";
            selected_tab.Value = taball;
        }

        private void LoadStafftypeClass(string stafftype)
        {
            var category = (from t in Db.tblStaffTypeClass.Where(x => x.StaffType == stafftype  && x.CompanyID == comid)
                            select new { t.StaffTypeClass, t.StaffTypeClassID }).ToList();



            ddlstafftypeclass.DataTextField = "StaffTypeClass";
            ddlstafftypeclass.DataValueField = "StaffTypeClassID";
            ddlstafftypeclass.DataSource = category;
            ddlstafftypeclass.DataBind();
            ddlstafftypeclass.Items.Insert(0, "Select Staff Type Class");



        }

        protected void btnSaveEmployee_Click(object sender, EventArgs e)
        {


            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("EmployeeTab.aspx");
            }








            string staffno = "0";
            if (!string.IsNullOrEmpty(Staffid.Value))
            {
                staffno = (Staffid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }


            int Burid = 0;
            if (!string.IsNullOrEmpty(Bursaryid.Value))
            {
                Burid = int.Parse(Bursaryid.Value);
            }

          string Curr=  DateTime.Today.ToString("dd-MM-yyyy");
            string[] getdate = Curr.Split('-');
            int today = int.Parse(getdate[2]);
          string dob =  txtdateofbirth.Value;
            string[] tdob = dob.Split('-');
            int cdob = int.Parse(tdob[0]);
            int corrage = today - cdob;


            if (cdob == today  || cdob > today)
            {
                ShowMessage("Date of Birth Incorrect");
                taball = "0";
                selected_tab.Value = taball;
                return;
            }


            var employees = Db.tblEmployees.Where(x => x.StaffID == staffno && x.CompanyID == Instid && x.BursaryID == Burid).FirstOrDefault();

            string fullname = txtfirstname.Value + " " + txtmiddlename.Value + " " + txtlastname.Value;

            try
            {

                if (employees == null)
                {
                    var getbursaid = Db.tblBursaryNumber.Where(x=>x.StaffType== ddlstafftype.SelectedItem.Text && x.StaffTypeClass== ddlstafftypeclass.SelectedItem.Text).ToArray();
                    int bursaid = getbursaid[0].BursaryNo;
                    int newbursaid = bursaid + 1;
                    
                  var subnewbursaid = Db.tblBursaryNumber.Where(x => x.BursaryNo == bursaid && x.StaffType == ddlstafftype.SelectedItem.Text && x.StaffTypeClass == ddlstafftypeclass.SelectedItem.Text).FirstOrDefault();
                    subnewbursaid.BursaryNo = newbursaid;
                    Db.Entry(subnewbursaid).State = EntityState.Modified;
                    Db.SaveChanges();


                    var Newemploy = new tblEmployees();
                    Newemploy.Title = ddltitle.SelectedItem.Text;
                    Newemploy.StaffID = txtstaffid.Value;
                    Newemploy.EmpFname = txtfirstname.Value;
                    Newemploy.EmpMname = txtmiddlename.Value;
                    Newemploy.EmpLname = txtlastname.Value;
                    Newemploy.EmpFullName = fullname;
                    Newemploy.DateOfBirth = DateTime.Parse(txtdateofbirth.Value);
                    // Newemploy.Age = int.Parse (txtage.Value);
                    Newemploy.Age = corrage;
                    Newemploy.PhoneNumber = long.Parse (txtphonenumber.Value);
                    Newemploy.EmailAddress = txtemail.Value;
                    Newemploy.ContactAddress = txtcontact.Value;
                    Newemploy.Gender = ddlgender.SelectedItem.Text;
                    Newemploy.MaritalStatus = ddlmaritalstatus.SelectedItem.Text;
                    Newemploy.StateofOrigin = ddlstateoforigin.SelectedItem.Text;
                    Newemploy.LocalGovt = ddllocalgovt.SelectedItem.Text;
                    Newemploy.Faculty = ddlfaculty.SelectedItem.Text;
                    Newemploy.Dept = ddlDept.SelectedItem.Text;
                    Newemploy.Unit = ddlunit.SelectedItem.Text;
                    Newemploy.StaffType = ddlstafftype.SelectedItem.Text;
                    Newemploy.StaffTypeClass = ddlstafftypeclass.SelectedItem.Text;
                    Newemploy.StaffStatus = ddlstaffstatus.SelectedItem.Text;
                    Newemploy.CompanyID = comid;
                    Newemploy.BursaryID = newbursaid;

                    string appointdate = txtappointmentdate.Value;
                    string [] appdate = appointdate.Split('-');
                    string appointeddate = appdate[0];
                    string appmonth = appdate[1];
                    int apdate = int.Parse(appointeddate);
                    int monthapp = int.Parse(appmonth);


                    string promodate = txtpromoteddate.Value;
                    string[] prodate = promodate.Split('-');
                    string promoteddate = prodate[0];
                    string monthdate = prodate[1];
                    int prdate = int.Parse(promoteddate);
                    int monthpro = int.Parse(monthdate);


                  

                    if (apdate > prdate)
                    {
                        ShowMessage("Appointed Date cannot be greater than Promoted Date");
                        taball = "0";
                        selected_tab.Value = taball;
                        return;

                    }

                    else if (apdate == prdate && monthapp > monthpro)
                    {

                        ShowMessage("Appointed Date cannot be greater than Promoted Date");
                        taball = "0";
                        selected_tab.Value = taball;
                        return;
                    }


                    else
                    {
                        Newemploy.AppointmentDate = DateTime.Parse(txtappointmentdate.Value);
                        Newemploy.LastPromotionDate = DateTime.Parse(txtpromoteddate.Value);

                    }


                    Newemploy.Designation = ddldesg.SelectedItem.Text;
                    Newemploy.SalaryGroup = ddlsalary.SelectedItem.Text;
                    Newemploy.GradeLevel = int.Parse(ddlgrade.SelectedItem.Text);
                    Newemploy.Step = int.Parse (ddlstep.SelectedItem.Text);
                    Newemploy.JobStatus = ddlJobStatus.SelectedItem.Text;
                    Newemploy.Duration = int.Parse(txtjobduration.Value);

                    DateTime appeddate = DateTime.Parse(txtappointmentdate.Value);
                    DateTime termidate = DateTime.Parse(txtterminationdate.Value);

                    int res = DateTime.Compare(appeddate, termidate);

                    if (res == 0 || res > 0 )
                    {
                        ShowMessage("Appointed Date cannot be equal to or greater than Termination Date");
                        taball = "0";
                        selected_tab.Value = taball;
                        return;


                    }

                    else
                    {
                        Newemploy.TerminationDate = DateTime.Parse(txtterminationdate.Value);

                    }
                    string pendmonth ="";
                    string temimonth = "";
                    int newyr;
                    int newyear;

                    string terminationdate = txtterminationdate.Value;
                    string[] termdate = terminationdate.Split('-');
                    string termyear= termdate[0];
                    string termmonth = termdate[1];
                    string termday = termdate[2];

                    int termimonth = int.Parse(termmonth);
                    int newtermimonth = termimonth + 1;

                    if (newtermimonth > 12)
                    {
                        newtermimonth = newtermimonth - 12;

                         newyr = int.Parse(termyear);
                         newyear = newyr + 1;
                    }

                    else
                    {
                        newyear = int.Parse(termyear);
                    }

                    string insertmonth = Convert.ToString(newtermimonth);

                    if (termmonth == "01")
                    { pendmonth = "January"; }
                    else if (termmonth == "02")
                    { pendmonth = "February"; }

                    else if (termmonth == "03")
                    { pendmonth = "March"; }

                    else if (termmonth == "04")
                    { pendmonth = "April"; }

                    else if (termmonth == "05")
                    { pendmonth = "May"; }

                    else if (termmonth == "06")
                    { pendmonth = "June"; }

                    else if (termmonth == "07")
                    { pendmonth = "July"; }

                    else if (termmonth == "08")
                    { pendmonth = "August"; }

                    else if (termmonth == "09")
                    { pendmonth = "September"; }

                    else if (termmonth == "10")
                    { pendmonth = "October"; }

                    else if (termmonth == "11")
                    { pendmonth = "November"; }

                    else if (termmonth == "12")
                    { pendmonth = "December"; }

                    else { }

                    Newemploy.PendingMonth = pendmonth;
                    Newemploy.PendingYear = termyear;

                   
                   

                    if (insertmonth == "1")
                    { temimonth = "January"; }
                    else if (insertmonth == "2")
                    { temimonth = "February"; }

                    else if (insertmonth == "3")
                    { temimonth = "March"; }

                    else if (insertmonth == "4")
                    { temimonth = "April"; }

                    else if (insertmonth == "5")
                    { temimonth = "May"; }

                    else if (insertmonth == "6")
                    { temimonth = "June"; }

                    else if (insertmonth == "7")
                    { temimonth = "July"; }

                    else if (insertmonth == "8")
                    { temimonth = "August"; }

                    else if (insertmonth == "9")
                    { temimonth = "September"; }

                    else if (insertmonth == "10")
                    { temimonth = "October"; }

                    else if (insertmonth == "11")
                    { temimonth = "November"; }

                    else if (insertmonth == "12")
                    { temimonth = "December"; }

                    else { }

                    Newemploy.TerminationMonth = temimonth;
                    Newemploy.TerminationYear = Convert.ToString(newyear);

                    Db.tblEmployees.Add(Newemploy);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                  
                    staffcodeid.Value =  Convert.ToString(newbursaid);
                    ddltitle.SelectedIndex = 0;
                    txtacadstaffcode.Value= Convert.ToString(newbursaid);
                    txtbankstaffcode.Value = Convert.ToString(newbursaid);
                    txtpensionstaffcode.Value = Convert.ToString(newbursaid);
                    txtnextofkinstaffcode.Value = Convert.ToString(newbursaid);

                    txtacadstaffid.Value = txtstaffid.Value;
                    txtbankstaffid.Value = txtstaffid.Value;
                    txtnextofkinstaffid.Value = txtstaffid.Value;
                    txtpensionstaffid.Value = txtstaffid.Value;

                    txtstaffid.Value = "";
                    txtfirstname.Value = "";
                    txtmiddlename.Value = "";
                    txtlastname.Value = "";
                    txtdateofbirth.Value = null;
                    txtage.Value = "";
                    txtphonenumber.Value = "";
                    txtemail.Value = "";
                    txtcontact.Value = "";
                    ddlgender.SelectedIndex = 0;
                    ddlmaritalstatus.SelectedIndex = 0;
                    LoadStateofOrigin();
                    LoadFaculty();
                    LoadStaffType();
                    LoadStaffStatus();
                    LoadGradelevel();
                    LoadStep();
                    LoadRelationship();
                    txtappointmentdate.Value = null;
                    txtpromoteddate.Value = null;
                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    taball = "0";
                    selected_tab.Value = taball;
                    txtterminationdate.Value = null;
                    LoadJobStatus();
                    txtjobduration.Value = "";




                }
                else
                {
                    

                    employees.Title = ddltitle.SelectedItem.Text;
                    employees.StaffID = txtstaffid.Value;
                    employees.EmpFname = txtfirstname.Value;
                    employees.EmpMname = txtmiddlename.Value;
                    employees.EmpLname = txtlastname.Value;
                    employees.EmpFullName = fullname;
                    employees.DateOfBirth = DateTime.Parse(txtdateofbirth.Value);
                  //  employees.Age = int.Parse(txtage.Value);
                    employees.Age = corrage;
                    employees.PhoneNumber = long.Parse(txtphonenumber.Value);
                    employees.EmailAddress = txtemail.Value;
                    employees.ContactAddress = txtcontact.Value;
                    employees.Gender = ddlgender.SelectedItem.Text;
                    employees.MaritalStatus = ddlmaritalstatus.SelectedItem.Text;
                    employees.StateofOrigin = ddlstateoforigin.SelectedItem.Text;
                    employees.LocalGovt = editlocalgovt.Value;
                    employees.Faculty = ddlfaculty.SelectedItem.Text;
                    employees.Dept = editdept.Value;
                    employees.Unit = editunit.Value;
                    employees.StaffType = ddlstafftype.SelectedItem.Text;
                    employees.StaffTypeClass = editstafftypeclass.Value;
                    employees.StaffStatus = ddlstaffstatus.SelectedItem.Text;
                    employees.CompanyID = Instid;
                    employees.BursaryID = Burid;

                    string appointdate = txtappointmentdate.Value;
                    string[] appdate = appointdate.Split('-');
                    string appointeddate = appdate[0];
                    string appmonth = appdate[1];
                    int apdate = int.Parse(appointeddate);
                    int monthapp = int.Parse(appmonth);


                    string promodate = txtpromoteddate.Value;
                    string[] prodate = promodate.Split('-');
                    string promoteddate = prodate[0];
                    string monthdate = prodate[1];
                    int prdate = int.Parse(promoteddate);
                    int monthpro = int.Parse(monthdate);

                    if (apdate > prdate)
                    {
                        ShowMessage("Appointed Date cannot be greater than Promoted Date");
                        taball = "0";
                        selected_tab.Value = taball;
                        return;

                    }

                    else if (apdate == prdate && monthapp > monthpro)
                    {

                        ShowMessage("Appointed Date cannot be greater than Promoted Date");
                        taball = "0";
                        selected_tab.Value = taball;
                        return;
                    }


                    else
                    {
                        employees.AppointmentDate = DateTime.Parse(txtappointmentdate.Value);
                        employees.LastPromotionDate = DateTime.Parse(txtpromoteddate.Value);

                    }

                    employees.Designation = editdesg.Value;
                    employees.SalaryGroup =editsalary.Value;
                    employees.GradeLevel = int.Parse(ddlgrade.SelectedItem.Text);
                    employees.Step = int.Parse(ddlstep.SelectedItem.Text);
                    employees.JobStatus = ddlJobStatus.SelectedItem.Text;

                    employees.Duration = int.Parse(txtjobduration.Value);

                    DateTime appeddate = DateTime.Parse(txtappointmentdate.Value);
                    DateTime termidate = DateTime.Parse(txtterminationdate.Value);

                    int res = DateTime.Compare(appeddate, termidate);

                    if (res == 0 || res > 0)
                    {
                        ShowMessage("Appointed Date cannot be equal to or greater than Termination Date");
                        taball = "0";
                        selected_tab.Value = taball;
                        return;


                    }

                    else
                    {
                        employees.TerminationDate = DateTime.Parse(txtterminationdate.Value);

                    }


                    string pendmonth = "";
                    string temimonth = "";
                    int newyr;
                    int newyear;

                    string terminationdate = txtterminationdate.Value;
                    string[] termdate = terminationdate.Split('-');
                    string termyear = termdate[0];
                    string termmonth = termdate[1];
                    string termday = termdate[2];

                    int termimonth = int.Parse(termmonth);
                    int newtermimonth = termimonth + 1;

                    string insertmonth = Convert.ToString(newtermimonth);


                    if (newtermimonth > 12)
                    {
                        newtermimonth = newtermimonth - 12;

                        newyr = int.Parse(termyear);
                        newyear = newyr + 1;
                    }

                    else
                    {
                        newyear = int.Parse(termyear);
                    }



                    if (termmonth == "01")
                    { pendmonth = "January"; }
                    else if (termmonth == "02")
                    { pendmonth = "February"; }

                    else if (termmonth == "03")
                    { pendmonth = "March"; }

                    else if (termmonth == "04")
                    { pendmonth = "April"; }

                    else if (termmonth == "05")
                    { pendmonth = "May"; }

                    else if (termmonth == "06")
                    { pendmonth = "June"; }

                    else if (termmonth == "07")
                    { pendmonth = "July"; }

                    else if (termmonth == "08")
                    { pendmonth = "August"; }

                    else if (termmonth == "09")
                    { pendmonth = "September"; }

                    else if (termmonth == "10")
                    { pendmonth = "October"; }

                    else if (termmonth == "11")
                    { pendmonth = "November"; }

                    else if (termmonth == "12")
                    { pendmonth = "December"; }

                    else { }

                    employees.PendingMonth = pendmonth;
                    employees.PendingYear = termyear;


                    if (insertmonth == "1")
                    { temimonth = "January"; }
                    else if (insertmonth == "2")
                    { temimonth = "February"; }

                    else if (insertmonth == "3")
                    { temimonth = "March"; }

                    else if (insertmonth == "4")
                    { temimonth = "April"; }

                    else if (insertmonth == "5")
                    { temimonth = "May"; }

                    else if (insertmonth == "6")
                    { temimonth = "June"; }

                    else if (insertmonth == "7")
                    { temimonth = "July"; }

                    else if (insertmonth == "8")
                    { temimonth = "August"; }

                    else if (insertmonth == "9")
                    { temimonth = "September"; }

                    else if (insertmonth == "10")
                    { temimonth = "October"; }

                    else if (insertmonth == "11")
                    { temimonth = "November"; }

                    else if (insertmonth == "12")
                    { temimonth = "December"; }

                    else { }

                    employees.TerminationMonth = temimonth;
                    employees.TerminationYear = Convert.ToString(newyear); 



                 


                    Db.Entry(employees).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    ddltitle.SelectedIndex = 0;

                    txtacadstaffcode.Value = Convert.ToString(Burid);
                    txtbankstaffcode.Value = Convert.ToString(Burid);
                    txtpensionstaffcode.Value = Convert.ToString(Burid);
                    txtnextofkinstaffcode.Value = Convert.ToString(Burid);

                    txtacadstaffid.Value = txtstaffid.Value;
                    txtbankstaffid.Value = txtstaffid.Value;
                    txtnextofkinstaffid.Value = txtstaffid.Value;
                    txtpensionstaffid.Value = txtstaffid.Value;

                    txtstaffid.Value = "";
                    txtfirstname.Value = "";
                    txtmiddlename.Value = "";
                    txtlastname.Value = "";
                    txtdateofbirth.Value = null;
                    txtage.Value = "";
                    txtphonenumber.Value = "";
                    txtemail.Value = "";
                    txtcontact.Value = "";
                    ddlgender.SelectedIndex = 0;
                    ddlmaritalstatus.SelectedIndex = 0;
                    LoadStateofOrigin();
                    LoadFaculty();
                    LoadStaffType();
                    LoadStaffStatus();
                    LoadRelationship();
                    LoadGradelevel();
                    LoadStep();
                    txtappointmentdate.Value = null;
                    txtpromoteddate.Value = null;
                    editdept.Value = "";
                    editlocalgovt.Value = "";
                    editstafftypeclass.Value = "";
                    editunit.Value = "";
                    editdesg.Value = "";
                    editsalary.Value = "";
                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    taball = "0";
                    selected_tab.Value = taball;
                    txtterminationdate.Value = null;
                    LoadJobStatus();
                    txtjobduration.Value = "";


                }

                taball = "0";
                selected_tab.Value = taball;
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }
           
        }

        private void ShowMessage(string Message)
        {

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);
          //  Response.Redirect(Request.Url.AbsoluteUri);

        }




        protected void btnSaveAcademics_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("EmployeeTab.aspx");
            }




            string staffno = "0";
            int acadid;

            if (staffacadbackid.Value!="")
            {
                acadid = int.Parse(staffacadbackid.Value);
            }
            else
            {
                acadid = 0;

            }


            if (!string.IsNullOrEmpty(Staffid.Value))
            {
                staffno = (Staffid.Value);
                
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }


            int Burid = 0;
            if (!string.IsNullOrEmpty(Bursaryid.Value))
            {
                Burid = int.Parse(Bursaryid.Value);
            }


            ////var getbursaryid = (from t in Db.tblEmployees.Where(t => t.CompanyID == comid && t.StaffID == txtacadstaffid.Value)
            ////                    select new EmployeeData
            ////                    {
            ////                      BursaryID  = t.BursaryID,
            ////                    }).ToArray();

            ////int staffcode = (getbursaryid[0].BursaryID);

           
            var employeesacad = Db.tblAcademicBackgrounds.Where(x => x.StaffID == staffno && x.AcademicID== acadid && x.CompanyID == Instid && x.BursaryID == Burid).FirstOrDefault();

            try
            {
                if (employeesacad == null)
                {
                    var Newemployacad = new tblAcademicBackgrounds();
                    Newemployacad.BursaryID = int.Parse(txtacadstaffcode.Value);
                    Newemployacad.StaffID = txtacadstaffid.Value;
                    Newemployacad.InstitutionName = txtschoolname.Value;

                    string appointdate = txtadmitteddate.Value;
                    string[] appdate = appointdate.Split('-');
                    string appointeddate = appdate[0];
                    string admittedmonth = appdate[1];
                    int apdate = int.Parse(appointeddate);
                    int admmonth = int.Parse(admittedmonth);



                    string promodate = txtgraduateddate.Value;
                    string[] prodate = promodate.Split('-');
                    string promoteddate = prodate[0];
                    string graduatemonth = prodate[1];
                    int prdate = int.Parse(promoteddate);
                    int gramonth = int.Parse(graduatemonth);

                    if (apdate > prdate)
                    {
                        ShowMessage("Admitted Date cannot be greater than Graduated Date");
                        taball = "1";
                        selected_tab.Value = taball;
                        return;
                    }

                    else if (apdate == prdate && admmonth > gramonth)
                    {
                        ShowMessage("Admitted Date cannot be greater than Graduated Date");
                        taball = "1";
                        selected_tab.Value = taball;
                        return;
                    }


                    else
                    {
                        Newemployacad.AdmittedDate = DateTime.Parse(txtadmitteddate.Value);
                        Newemployacad.GraduatedDate = DateTime.Parse(txtgraduateddate.Value);
                    }
                                       
                    Newemployacad.Qualification = txtqualification.Value;
                    Newemployacad.CompanyID = comid;
                    Db.tblAcademicBackgrounds.Add(Newemployacad);
                    Db.SaveChanges();
                    ShowMessage("Successful");


                    txtacadstaffcode.Value = "";
                    txtacadstaffid.Value = "";
                    txtschoolname.Value = "";
                    txtadmitteddate.Value = null;
                    txtgraduateddate.Value = null;
                    txtqualification.Value = "";
                    staffacadbackid.Value = "";
                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    // LoadRelationship();
                    taball = "1";
                    selected_tab.Value = taball;






                }
                else
                {

                    employeesacad.StaffID = txtacadstaffid.Value;
                    employeesacad.InstitutionName = txtschoolname.Value;

                    string appointdate = txtadmitteddate.Value;
                    string[] appdate = appointdate.Split('-');
                    string appointeddate = appdate[0];
                    string admittedmonth = appdate[1];
                    int apdate = int.Parse(appointeddate);
                    int admmonth = int.Parse(admittedmonth);



                    string promodate = txtgraduateddate.Value;
                    string[] prodate = promodate.Split('-');
                    string promoteddate = prodate[0];
                    string graduatemonth = prodate[1];
                    int prdate = int.Parse(promoteddate);
                    int gramonth = int.Parse(graduatemonth);

                    if (apdate > prdate)
                    {
                        ShowMessage("Admitted Date cannot be greater than Graduated Date");
                        taball = "1";
                        selected_tab.Value = taball;
                        return;
                    }

                    else if (apdate == prdate && admmonth > gramonth)
                    {
                        ShowMessage("Admitted Date cannot be greater than Graduated Date");
                        taball = "1";
                        selected_tab.Value = taball;
                        return;
                    }


                    else
                    {
                        employeesacad.AdmittedDate = DateTime.Parse(txtadmitteddate.Value);
                        employeesacad.GraduatedDate = DateTime.Parse(txtgraduateddate.Value);
                    }





                    employeesacad.Qualification = txtqualification.Value;
                    employeesacad.BursaryID = int.Parse(txtacadstaffcode.Value); 
                    employeesacad.CompanyID = Instid;

                    Db.Entry(employeesacad).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtacadstaffcode.Value = "";
                    txtacadstaffid.Value = "";
                    txtschoolname.Value = "";
                    txtadmitteddate.Value = null;
                    txtgraduateddate.Value = null;
                    txtqualification.Value = "";
                    staffacadbackid.Value = "";
                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    // LoadRelationship();
                    taball = "1";
                    selected_tab.Value = taball;




                }
                taball = "1";
                selected_tab.Value = taball;


            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }
         

        }


        protected void btnSaveBank_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("EmployeeTab.aspx");
            }






            string staffno = "0";

            int bankid;

            if (staffbankid.Value != "")
            {
                bankid = int.Parse(staffbankid.Value);
            }
            else
            {
                bankid = 0;

            }

                              

            if (!string.IsNullOrEmpty(Staffid.Value))
            {
                staffno = (Staffid.Value);
                
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }


            int Burid = 0;
            if (!string.IsNullOrEmpty(Bursaryid.Value))
            {
                Burid = int.Parse(Bursaryid.Value);
                            
            }
           


            var employeesbank = Db.tblBankDetails.Where(x => x.StaffID == staffno && x.BankID == bankid && x.CompanyID ==Instid && x.BursaryID == Burid).FirstOrDefault();

            try
            {
                if (employeesbank == null)
                {
                    var Newemploybank = new tblBankDetails();
                    Newemploybank.BursaryID = int.Parse(txtbankstaffcode.Value);
                    Newemploybank.StaffID = txtbankstaffid.Value;
                    Newemploybank.BankName = ddlbankname.SelectedItem.Text;
                    Newemploybank.AccountName = txtaccountname.Value;
                    Newemploybank.AccountNo = long.Parse(txtaccountno.Value);
                    if (txtsortcode.Value != "")
                    {
                        Newemploybank.SortCode = long.Parse(txtsortcode.Value);

                    }

                    else
                    {
                        Newemploybank.SortCode = 0;
                    }
                   

                    Newemploybank.CompanyID = comid;
                    Db.tblBankDetails.Add(Newemploybank);
                    Db.SaveChanges();
                    ShowMessage("Successful");


                    txtbankstaffcode.Value = "";
                    txtbankstaffid.Value = "";
                    txtaccountname.Value = "";
                    txtaccountno.Value = "";
                    txtsortcode.Value = "";
                    staffbankid.Value = "";
                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    LoadBankNames();
                    taball = "2";
                    selected_tab.Value = taball;






                }
                else
                {


                    employeesbank.StaffID = txtbankstaffid.Value;
                    employeesbank.BankName = ddlbankname.SelectedItem.Text;
                    employeesbank.AccountName = txtaccountname.Value;
                    employeesbank.AccountNo = long.Parse(txtaccountno.Value);

                    if (txtsortcode.Value != "")
                    {
                        employeesbank.SortCode = long.Parse(txtsortcode.Value);

                    }

                    else
                    {
                        employeesbank.SortCode = 0;
                    }
                    employeesbank.BursaryID = int.Parse(txtbankstaffcode.Value); 

                    employeesbank.CompanyID = Instid;


                    Db.Entry(employeesbank).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtbankstaffcode.Value = "";
                    txtbankstaffid.Value = "";
                    txtaccountname.Value = "";
                    txtaccountno.Value = "";
                    txtsortcode.Value = "";
                    staffbankid.Value = "";
                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    LoadBankNames();

                    taball = "2";
                    selected_tab.Value = taball;



                }

                taball = "2";
                selected_tab.Value = taball;
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }



        }

        protected void btnSaveNextofKin_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("EmployeeTab.aspx");
            }



            string staffno = "0";

            int nextofkinid;

            if (staffnextid.Value != "")
            {
                nextofkinid = int.Parse(staffnextid.Value);
            }
            else
            {
                nextofkinid = 0;

            }



            if (!string.IsNullOrEmpty(Staffid.Value))
            {
                staffno = (Staffid.Value);

            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }


            int Burid = 0;
            if (!string.IsNullOrEmpty(Bursaryid.Value))
            {
                Burid = int.Parse(Bursaryid.Value);
            }


            
            var employeesnextofkin = Db.tblNextofKins.Where(x => x.StaffID == staffno && x.NextofKinID == nextofkinid && x.CompanyID ==Instid && x.BursaryID ==Burid).FirstOrDefault();

            try
            {
                if (employeesnextofkin == null)
                {
                    var NewemployNext = new tblNextofKins();
                    NewemployNext.StaffID = txtnextofkinstaffid.Value;
                    NewemployNext.NextofKinName = txtnextofkinname.Value;
                    NewemployNext.PhoneNumber = long.Parse(txtnextofkinphone.Value);
                    NewemployNext.Relationship = ddlrelationship.SelectedItem.Text;
                    NewemployNext.Address = txtnextofkinaddress.Value;
                    NewemployNext.BursaryID = int.Parse(txtnextofkinstaffcode.Value);
                    NewemployNext.CompanyID = comid;
                    Db.tblNextofKins.Add(NewemployNext);
                    Db.SaveChanges();
                    ShowMessage("Successful");


                    txtnextofkinstaffcode.Value = "";
                    txtnextofkinstaffid.Value = "";
                    txtnextofkinname.Value = "";
                    txtnextofkinphone.Value = "";
                    txtnextofkinaddress.Value = "";
                    staffnextid.Value = "";
                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    LoadRelationship();


                    taball = "4";
                    selected_tab.Value = taball;




                }
                else
                {

                    
                    employeesnextofkin.StaffID = txtnextofkinstaffid.Value;
                    employeesnextofkin.NextofKinName = txtnextofkinname.Value;
                    employeesnextofkin.PhoneNumber = long.Parse(txtnextofkinphone.Value);
                    employeesnextofkin.Relationship = ddlrelationship.SelectedItem.Text;
                    employeesnextofkin.Address = txtnextofkinaddress.Value;
                    employeesnextofkin.BursaryID = int.Parse(txtnextofkinstaffcode.Value); 
                    employeesnextofkin.CompanyID = Instid;
                    Db.Entry(employeesnextofkin).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtnextofkinstaffcode.Value = "";
                    txtnextofkinstaffid.Value = "";
                    txtnextofkinname.Value = "";
                    txtnextofkinphone.Value = "";
                    txtnextofkinaddress.Value = "";
                    staffnextid.Value = "";
                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    LoadRelationship();

                    taball = "4";
                    selected_tab.Value = taball;



                }
                taball = "4";
                selected_tab.Value = taball;


            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }






        }

        protected void btnSavePension_Click(object sender, EventArgs e)
        {


            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("EmployeeTab.aspx");
            }



            string staffno = "0";

            int pensionid;

            if (staffpensionid.Value != "")
            {
                pensionid = int.Parse(staffpensionid.Value);
            }
            else
            {
                pensionid = 0;

            }



            if (!string.IsNullOrEmpty(Staffid.Value))
            {
                staffno = (Staffid.Value);

            }


            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }


            int Burid = 0;
            if (!string.IsNullOrEmpty(Bursaryid.Value))
            {
                Burid = int.Parse(Bursaryid.Value);
            }


           


            var employeesnextofkin = Db.tblPensionDetails.Where(x => x.StaffID == staffno && x.PensionID == pensionid && x.CompanyID ==comid && x.BursaryID==Burid).FirstOrDefault();

            try
            {
                if (employeesnextofkin == null)
                {
                    var NewemployNext = new tblPensionDetails();
                    
                    NewemployNext.StaffID = txtpensionstaffid.Value;
                    NewemployNext.PFA = ddlpfa.SelectedItem.Text;
                    NewemployNext.PinNumber  = long.Parse(txtpin.Value);
                    NewemployNext.BursaryID = int.Parse(txtpensionstaffcode.Value);
                    NewemployNext.CompanyID = comid;


                    Db.tblPensionDetails.Add(NewemployNext);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtpensionstaffcode.Value = "";
                    companyid.Value = "0";
                    Bursaryid.Value = "0";
                    txtpensionstaffid.Value = "";
                    LoadPFANames();
                    txtpin.Value = "";
                    staffpensionid.Value = "0";
                    Staffid.Value = "";

                    taball = "3";
                    selected_tab.Value = taball;




                }
                else
                {


                    employeesnextofkin.StaffID = txtpensionstaffid.Value;
                    employeesnextofkin.PFA = ddlpfa.SelectedItem.Text;
                    employeesnextofkin.PinNumber = long.Parse(txtpin.Value);
                    employeesnextofkin.CompanyID = Instid;
                    employeesnextofkin.BursaryID = int.Parse(txtpensionstaffcode.Value); 


                    Db.Entry(employeesnextofkin).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    txtpensionstaffcode.Value = "";
                    txtpensionstaffid.Value = "";
                    LoadPFANames();
                    txtpin.Value = "";
                    staffpensionid.Value = "0";
                    Staffid.Value = "";
                    companyid.Value = "0";
                    Bursaryid.Value = "0";

                    taball = "3";
                    selected_tab.Value = taball;

                }
                taball = "3";
                selected_tab.Value = taball;
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);

            }


        }

        protected void ddlstafftypeclass_SelectedIndexChanged(object sender, EventArgs e)
        {
            string stafftype = ddlstafftype.SelectedItem.Text;
            string stafftypeclass = ddlstafftypeclass.SelectedItem.Text;

            LoadDesignation(stafftype, stafftypeclass);
            LoadSalaryGroup(stafftype);

            taball = "0";
            selected_tab.Value = taball;
        }

        protected void ddlJobStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            string jobstat = ddlJobStatus.SelectedItem.Text;

            var getvalues = (from t in Db.tblJobStatus.Where(x => x.CompanyID == comid && x.JobStatus == jobstat)
                             select new JobStatusList
                             {
                                 Duration = t.Duration,
                               

                             }).ToArray();

            txtjobduration.Value = Convert.ToString(getvalues[0].Duration);
            

            taball = "0";
            selected_tab.Value = taball;
        }
    }
}