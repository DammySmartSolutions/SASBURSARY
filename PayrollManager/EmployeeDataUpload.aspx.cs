using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Configuration;
using PayrollManager.Models;
using System.Data.Entity;

namespace PayrollManager
{
    public partial class EmployeeDataUpload : System.Web.UI.Page
    {
        int comid;
        PayrollEntities Db = new PayrollEntities();
        OleDbConnection Econ;
        SqlConnection con;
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

                    LoadUploadTemplate();

                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());



                }


            }
        }

        private void LoadUploadTemplate()
        {

            var category = (from t in Db.tblDataUploadforEmployee
                            select new
                            {
                                t.DataUpload,
                                t.ID,
                            


                            }).ToList();

            ddltemplate.DataTextField = "DataUpload";
            ddltemplate.DataValueField = "ID";
            ddltemplate.DataSource = category;
            ddltemplate.DataBind();
            ddltemplate.Items.Insert(0, "Select Template");


        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }



        private void LoadEmployeeGridview()
        {
            try
            {

                
                var category = (from t in Db.tblEmployeeTemp.Where(d => d.CompanyID == comid)
                                select new
                                {
                                    t.Age,
                                    t.AppointmentDate,
                                    t.BursaryID,
                                    t.CompanyID,
                                    t.ContactAddress,
                                    t.DateOfBirth,
                                    t.Dept,
                                    t.Designation,
                                    t.Duration,
                                    t.EmailAddress,
                                    t.EmpFname,
                                    t.EmpFullName,
                                    t.EmpLname,
                                    t.EmpMname,
                                    t.Faculty,
                                    t.Gender,
                                    t.GradeLevel,
                                    t.JobStatus,
                                    t.LastPromotionDate,
                                    t.LocalGovt,
                                    t.MaritalStatus,
                                    t.PendingMonth,
                                    t.PendingYear,
                                    t.PhoneNumber,
                                    t.SalaryGroup,
                                    t.StaffID,
                                    t.StaffStatus,
                                    t.StaffType,
                                    t.StaffTypeClass,
                                    t.StateofOrigin,
                                    t.Step,
                                    t.TerminationDate,
                                    t.TerminationMonth,
                                    t.TerminationYear,
                                    t.Title,
                                    t.Unit,

                                }).ToList();


                GrdEmpdata.DataSource = category;
                GrdEmpdata.DataBind();


            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }


        }

        private void LoadEmployeeAcademicGridview()
        {
            try
            {


                var category = (from t in Db.tblAcademicBackgroundTemp.Where(d => d.CompanyID == comid)
                                select new
                                {
                                  
                                    t.BursaryID,
                                    t.CompanyID,
                                    t.AdmittedDate,
                                    t.GraduatedDate,
                                    t.InstitutionName,
                                    t.Qualification,
                                    t.StaffID,
                                                                   

                                }).ToList();


                GrdAcad.DataSource = category;
                GrdAcad.DataBind();


            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }


        }


        private void LoadEmployeeBankGridview()
        {
            try
            {


                var category = (from t in Db.tblBankDetailsTemp.Where(d => d.CompanyID == comid)
                                select new
                                {

                                    t.BursaryID,
                                    t.CompanyID,
                                    t.AccountName,
                                    t.AccountNo,
                                    t.BankName,
                                    t.SortCode,
                                    t.StaffID,
                           


                                }).ToList();


                GrdBank.DataSource = category;
                GrdBank.DataBind();


            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }


        }


        private void LoadEmployeePensionGridview()
        {
            try
            {


                var category = (from t in Db.tblPensionDetailsTemp.Where(d => d.CompanyID == comid)
                                select new
                                {

                                    t.BursaryID,
                                    t.CompanyID,
                                    t.PFA,
                                    t.PinNumber,
                                    t.StaffID,



                                }).ToList();


                GrdPension.DataSource = category;
                GrdPension.DataBind();


            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }


        }



        private void LoadEmployeeNextofKinGridview()
        {
            try
            {


                var category = (from t in Db.tblNextofKinTemp.Where(d => d.CompanyID == comid)
                                select new
                                {

                                    t.BursaryID,
                                    t.CompanyID,
                                    t.Address,
                                    t.NextofKinName,
                                    t.StaffID,
                                    t.PhoneNumber,
                                    t.Relationship,
                           
                                }).ToList();


                GrdNextofKin.DataSource = category;
                GrdNextofKin.DataBind();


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




        protected void btnupload_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("EmployeeDataUpload.aspx");
            }






            try
            {

                if (ddltemplate.SelectedItem.Text == "Employee Data")
                {
                    Db.Database.ExecuteSqlCommand("Delete from tblEmployeeTemp where CompanyID = " + comid + "");
                    Db.SaveChanges();

                    string strFileName;
                    string strFilePath;
                    string strFolder;
                    string fileExt;
                    string excelPath;

                    strFolder = Server.MapPath("./Files/");
                    strFileName = FileUpload1.PostedFile.FileName;
                    strFileName = Path.GetFileName(strFileName);

                    if (FileUpload1.Value != "")
                    {
                        if (!Directory.Exists(strFolder))
                        {
                            Directory.CreateDirectory(strFolder);
                        }

                        strFilePath = strFolder + strFileName;


                    }
                    else
                    {


                        ShowMessage("Choose CSV File to Upload!!!");
                        return;

                    }



                    fileExt = Path.GetExtension(FileUpload1.PostedFile.FileName);

                    if (fileExt == ".csv")

                    {
                        excelPath = Server.MapPath("~/Files/") + strFileName;

                        FileUpload1.PostedFile.SaveAs(excelPath);

                    }

                    else

                    {
                        ShowMessage("Please upload valid .csv extension file!!!");
                        return;

                    }



                    DataTable dtExcelData = new DataTable();

                    //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
                    dtExcelData.Columns.AddRange(new DataColumn[36]
                    { new DataColumn("StaffID", typeof(string)),
                      new DataColumn("CompanyID", typeof(int)),
                      new DataColumn("BursaryID", typeof(int)),
                      new DataColumn("Title", typeof(string)),
                       new DataColumn("First Name", typeof(string)),
                        new DataColumn("Middle Name", typeof(string)),
                          new DataColumn("Last Name", typeof(string)),


                          new DataColumn("Full Name", typeof(string)),
                      new DataColumn("Date Of Birth", typeof(DateTime)),
                      new DataColumn("Gender", typeof(string)),
                      new DataColumn("Marital Status", typeof(string)),
                       new DataColumn("Age", typeof(int)),
                        new DataColumn("Contact", typeof(string)),
                          new DataColumn("Phone", typeof(float)),



                          new DataColumn("Email", typeof(string)),
                      new DataColumn("State", typeof(string)),
                      new DataColumn("Local Govt", typeof(string)),
                      new DataColumn("Staff Type", typeof(string)),
                       new DataColumn("Staff Class", typeof(string)),
                        new DataColumn("Status", typeof(string)),
                          new DataColumn("Faculty", typeof(string)),

                             new DataColumn("Dept", typeof(string)),
                      new DataColumn("Unit", typeof(string)),
                      new DataColumn("Appointment Date", typeof(DateTime)),
                      new DataColumn("Promotion Date", typeof(DateTime)),
                       new DataColumn("Designation", typeof(string)),
                        new DataColumn("Salary Group", typeof(string)),
                          new DataColumn("GL", typeof(int)),



                             new DataColumn("Step", typeof(int)),
                      new DataColumn("Job Status", typeof(string)),
                      new DataColumn("Duration", typeof(int)),
                      new DataColumn("Termination Date", typeof(DateTime)),
                       new DataColumn("Termination Month", typeof(string)),
                        new DataColumn("Termination Year", typeof(string)),
                          new DataColumn("Pending Month", typeof(string)),
                            new DataColumn("Pending Year", typeof(string)),

                    });


                    string csvData = File.ReadAllText(excelPath);

                    string NewcsvData = csvData.Remove(0, csvData.IndexOf(Environment.NewLine) + Environment.NewLine.Length);

                    //  string[] read = csvData.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    // iterate over each row and Split it to New line.  



                    //foreach (string Row in csvData.Split('\r'))
                    //{


                    foreach (string items in NewcsvData.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))

                    {

                        // Check for is null or empty row record  

                        if (!string.IsNullOrEmpty(items))

                        {

                            // added rows  

                            dtExcelData.Rows.Add();

                            int i = 0;

                            foreach (string FileRec in items.Split(','))

                            {

                                dtExcelData.Rows[dtExcelData.Rows.Count - 1][i] = FileRec;
                                i++;

                            }

                        }

                    }



                    string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {
                            //Set the database table name
                            sqlBulkCopy.DestinationTableName = "dbo.tblEmployeeTemp";

                            //[OPTIONAL]: Map the Excel columns with that of the database table


                            sqlBulkCopy.ColumnMappings.Add("StaffID", "StaffID");
                            sqlBulkCopy.ColumnMappings.Add("CompanyID", "CompanyID");
                            sqlBulkCopy.ColumnMappings.Add("BursaryID", "BursaryID");
                            sqlBulkCopy.ColumnMappings.Add("Title", "Title");
                            sqlBulkCopy.ColumnMappings.Add("First Name", "EmpFname");
                            sqlBulkCopy.ColumnMappings.Add("Middle Name", "EmpMname");
                            sqlBulkCopy.ColumnMappings.Add("Last Name", "EmpLname");


                            sqlBulkCopy.ColumnMappings.Add("Full Name", "EmpFullName");
                            sqlBulkCopy.ColumnMappings.Add("Date Of Birth", "DateOfBirth");
                            sqlBulkCopy.ColumnMappings.Add("Gender", "Gender");
                            sqlBulkCopy.ColumnMappings.Add("Marital Status", "MaritalStatus");
                            sqlBulkCopy.ColumnMappings.Add("Age", "Age");
                            sqlBulkCopy.ColumnMappings.Add("Contact", "ContactAddress");
                            sqlBulkCopy.ColumnMappings.Add("Phone", "PhoneNumber");



                            sqlBulkCopy.ColumnMappings.Add("Email", "EmailAddress");
                            sqlBulkCopy.ColumnMappings.Add("State", "StateofOrigin");
                            sqlBulkCopy.ColumnMappings.Add("Local Govt", "LocalGovt");
                            sqlBulkCopy.ColumnMappings.Add("Staff Type", "StaffType");
                            sqlBulkCopy.ColumnMappings.Add("Staff Class", "StaffTypeClass");
                            sqlBulkCopy.ColumnMappings.Add("Status", "StaffStatus");
                            sqlBulkCopy.ColumnMappings.Add("Faculty", "Faculty");

                            sqlBulkCopy.ColumnMappings.Add("Dept", "Dept");
                            sqlBulkCopy.ColumnMappings.Add("Unit", "Unit");
                            sqlBulkCopy.ColumnMappings.Add("Appointment Date", "AppointmentDate");
                            sqlBulkCopy.ColumnMappings.Add("Promotion Date", "LastPromotionDate");
                            sqlBulkCopy.ColumnMappings.Add("Designation", "Designation");
                            sqlBulkCopy.ColumnMappings.Add("Salary Group", "SalaryGroup");
                            sqlBulkCopy.ColumnMappings.Add("GL", "GradeLevel");



                            sqlBulkCopy.ColumnMappings.Add("Step", "Step");
                            sqlBulkCopy.ColumnMappings.Add("Job Status", "JobStatus");
                            sqlBulkCopy.ColumnMappings.Add("Duration", "Duration");
                            sqlBulkCopy.ColumnMappings.Add("Termination Date", "TerminationDate");
                            sqlBulkCopy.ColumnMappings.Add("Termination Month", "TerminationMonth");
                            sqlBulkCopy.ColumnMappings.Add("Termination Year", "TerminationYear");
                            sqlBulkCopy.ColumnMappings.Add("Pending Month", "PendingMonth");
                            sqlBulkCopy.ColumnMappings.Add("Pending Year", "PendingYear");

                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                        }

                    }
                



                ShowMessage("Uploaded Successfully!");
                //  LoadUploadTemplate();
                LoadEmployeeGridview();
                DivGrdAcad.Visible = false;
                DivGrdBank.Visible = false;
                DivGrdPension.Visible = false;
                DivGrdNextofKin.Visible = false;
                DivGrdEmpdata.Visible = true;


            }
                




                else if (ddltemplate.SelectedItem.Text == "Academics Background")
                {
                    Db.Database.ExecuteSqlCommand("Delete from tblAcademicBackgroundTemp where CompanyID = " + comid + "");
                    Db.SaveChanges();

                    string strFileName;
                    string strFilePath;
                    string strFolder;
                    string fileExt;
                    string excelPath;

                    strFolder = Server.MapPath("./Files/");
                    strFileName = FileUpload1.PostedFile.FileName;
                    strFileName = Path.GetFileName(strFileName);

                    if (FileUpload1.Value != "")
                    {
                        if (!Directory.Exists(strFolder))
                        {
                            Directory.CreateDirectory(strFolder);
                        }

                        strFilePath = strFolder + strFileName;


                    }
                    else
                    {


                        ShowMessage("Choose CSV File to Upload!!!");
                        return;

                    }



                    fileExt = Path.GetExtension(FileUpload1.PostedFile.FileName);

                    if (fileExt == ".csv")

                    {
                        excelPath = Server.MapPath("~/Files/") + strFileName;

                        FileUpload1.PostedFile.SaveAs(excelPath);

                    }

                    else

                    {
                        ShowMessage("Please upload valid .csv extension file!!!");
                        return;

                    }


                    DataTable dtExcelData = new DataTable();

                        //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
                        dtExcelData.Columns.AddRange(new DataColumn[7]
                        { new DataColumn("StaffID", typeof(string)),
                           new DataColumn("BursaryID", typeof(int)),
                      new DataColumn("CompanyID", typeof(int)),
                   
                      new DataColumn("Institution", typeof(string)),
                       new DataColumn("Qualification", typeof(string)),
                        new DataColumn("Admitted Date", typeof(DateTime)),
                          new DataColumn("Graduated Date", typeof(DateTime)),


                        
                        });


                    string csvData = File.ReadAllText(excelPath);

                    string NewcsvData = csvData.Remove(0, csvData.IndexOf(Environment.NewLine) + Environment.NewLine.Length);

                    //  string[] read = csvData.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    // iterate over each row and Split it to New line.  



                    //foreach (string Row in csvData.Split('\r'))
                    //{


                    foreach (string items in NewcsvData.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))

                    {

                        // Check for is null or empty row record  

                        if (!string.IsNullOrEmpty(items))

                        {

                            // added rows  

                            dtExcelData.Rows.Add();

                            int i = 0;

                            foreach (string FileRec in items.Split(','))

                            {

                                dtExcelData.Rows[dtExcelData.Rows.Count - 1][i] = FileRec;
                                i++;

                            }

                        }

                    }



                    string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                        using (SqlConnection con = new SqlConnection(consString))
                        {
                            using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                            {
                                //Set the database table name
                                sqlBulkCopy.DestinationTableName = "dbo.tblAcademicBackgroundTemp";

                                //[OPTIONAL]: Map the Excel columns with that of the database table


                                sqlBulkCopy.ColumnMappings.Add("StaffID", "StaffID");
                                sqlBulkCopy.ColumnMappings.Add("BursaryID", "BursaryID");
                                sqlBulkCopy.ColumnMappings.Add("CompanyID", "CompanyID");
                               
                                sqlBulkCopy.ColumnMappings.Add("Institution", "InstitutionName");
                                sqlBulkCopy.ColumnMappings.Add("Qualification", "Qualification");
                                sqlBulkCopy.ColumnMappings.Add("Admitted Date", "AdmittedDate");
                                sqlBulkCopy.ColumnMappings.Add("Graduated Date", "GraduatedDate");



                                con.Open();
                                sqlBulkCopy.WriteToServer(dtExcelData);
                                con.Close();
                            }

                        }
                    



                    ShowMessage("Uploaded Successfully!");
                    LoadEmployeeAcademicGridview();
                  


                    DivGrdAcad.Visible = true;
                    DivGrdBank.Visible = false;
                    DivGrdPension.Visible = false;
                    DivGrdNextofKin.Visible = false;
                    DivGrdEmpdata.Visible = false;
                }




                else if (ddltemplate.SelectedItem.Text == "Bank Detail")
                {
                    Db.Database.ExecuteSqlCommand("Delete from tblBankDetailsTemp where CompanyID = " + comid + "");
                    Db.SaveChanges();

                    string strFileName;
                    string strFilePath;
                    string strFolder;
                    string fileExt;
                    string excelPath;

                    strFolder = Server.MapPath("./Files/");
                    strFileName = FileUpload1.PostedFile.FileName;
                    strFileName = Path.GetFileName(strFileName);

                    if (FileUpload1.Value != "")
                    {
                        if (!Directory.Exists(strFolder))
                        {
                            Directory.CreateDirectory(strFolder);
                        }

                        strFilePath = strFolder + strFileName;


                    }
                    else
                    {


                        ShowMessage("Choose CSV File to Upload!!!");
                        return;

                    }



                    fileExt = Path.GetExtension(FileUpload1.PostedFile.FileName);

                    if (fileExt == ".csv")

                    {
                        excelPath = Server.MapPath("~/Files/") + strFileName;

                        FileUpload1.PostedFile.SaveAs(excelPath);

                    }

                    else

                    {
                        ShowMessage("Please upload valid .csv extension file!!!");
                        return;

                    }



                    DataTable dtExcelData = new DataTable();

                        //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
                        dtExcelData.Columns.AddRange(new DataColumn[7]
                        { new DataColumn("StaffID", typeof(string)),
                           new DataColumn("BursaryID", typeof(int)),
                      new DataColumn("CompanyID", typeof(int)),

                      new DataColumn("Bank", typeof(string)),
                       new DataColumn("Account Name", typeof(string)),
                        new DataColumn("Account No", typeof(float)),
                          new DataColumn("Sort Code", typeof(float)),



                        });

                    string csvData = File.ReadAllText(excelPath);

                    string NewcsvData = csvData.Remove(0, csvData.IndexOf(Environment.NewLine) + Environment.NewLine.Length);

                    //  string[] read = csvData.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    // iterate over each row and Split it to New line.  



                    //foreach (string Row in csvData.Split('\r'))
                    //{


                    foreach (string items in NewcsvData.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))

                    {

                        // Check for is null or empty row record  

                        if (!string.IsNullOrEmpty(items))

                        {

                            // added rows  

                            dtExcelData.Rows.Add();

                            int i = 0;

                            foreach (string FileRec in items.Split(','))

                            {

                                dtExcelData.Rows[dtExcelData.Rows.Count - 1][i] = FileRec;
                                i++;

                            }

                        }

                    }







                    string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                        using (SqlConnection con = new SqlConnection(consString))
                        {
                            using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                            {
                                //Set the database table name
                                sqlBulkCopy.DestinationTableName = "dbo.tblBankDetailsTemp";

                                //[OPTIONAL]: Map the Excel columns with that of the database table


                                sqlBulkCopy.ColumnMappings.Add("StaffID", "StaffID");
                                sqlBulkCopy.ColumnMappings.Add("BursaryID", "BursaryID");
                                sqlBulkCopy.ColumnMappings.Add("CompanyID", "CompanyID");

                                sqlBulkCopy.ColumnMappings.Add("Bank", "BankName");
                                sqlBulkCopy.ColumnMappings.Add("Account Name", "AccountName");
                                sqlBulkCopy.ColumnMappings.Add("Account No", "AccountNo");
                                sqlBulkCopy.ColumnMappings.Add("Sort Code", "SortCode");



                                con.Open();
                                sqlBulkCopy.WriteToServer(dtExcelData);
                                con.Close();
                            }

                        }
                    



                    ShowMessage("Uploaded Successfully!");
                    LoadEmployeeBankGridview();
                 

                    DivGrdAcad.Visible = false;
                    DivGrdBank.Visible = true;
                    DivGrdPension.Visible = false;
                    DivGrdNextofKin.Visible = false;
                    DivGrdEmpdata.Visible = false;
                }


                else if (ddltemplate.SelectedItem.Text == "Pension Detail")
                {
                    Db.Database.ExecuteSqlCommand("Delete from tblPensionDetailsTemp where CompanyID = " + comid + "");
                    Db.SaveChanges();

                    string strFileName;
                    string strFilePath;
                    string strFolder;
                    string fileExt;
                    string excelPath;

                    strFolder = Server.MapPath("./Files/");
                    strFileName = FileUpload1.PostedFile.FileName;
                    strFileName = Path.GetFileName(strFileName);

                    if (FileUpload1.Value != "")
                    {
                        if (!Directory.Exists(strFolder))
                        {
                            Directory.CreateDirectory(strFolder);
                        }

                        strFilePath = strFolder + strFileName;


                    }
                    else
                    {


                        ShowMessage("Choose CSV File to Upload!!!");
                        return;

                    }



                    fileExt = Path.GetExtension(FileUpload1.PostedFile.FileName);

                    if (fileExt == ".csv")

                    {
                        excelPath = Server.MapPath("~/Files/") + strFileName;

                        FileUpload1.PostedFile.SaveAs(excelPath);

                    }

                    else

                    {
                        ShowMessage("Please upload valid .csv extension file!!!");
                        return;

                    }



                    DataTable dtExcelData = new DataTable();

                        //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
                        dtExcelData.Columns.AddRange(new DataColumn[5]
                        { new DataColumn("StaffID", typeof(string)),
                           new DataColumn("BursaryID", typeof(int)),
                      new DataColumn("CompanyID", typeof(int)),

                      new DataColumn("PFA", typeof(string)),
                       
                          new DataColumn("Pin Number", typeof(float)),



                        });


                    string csvData = File.ReadAllText(excelPath);

                    string NewcsvData = csvData.Remove(0, csvData.IndexOf(Environment.NewLine) + Environment.NewLine.Length);

                    //  string[] read = csvData.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    // iterate over each row and Split it to New line.  



                    //foreach (string Row in csvData.Split('\r'))
                    //{


                    foreach (string items in NewcsvData.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))

                    {

                        // Check for is null or empty row record  

                        if (!string.IsNullOrEmpty(items))

                        {

                            // added rows  

                            dtExcelData.Rows.Add();

                            int i = 0;

                            foreach (string FileRec in items.Split(','))

                            {

                                dtExcelData.Rows[dtExcelData.Rows.Count - 1][i] = FileRec;
                                i++;

                            }

                        }

                    }


                    string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                        using (SqlConnection con = new SqlConnection(consString))
                        {
                            using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                            {
                                //Set the database table name
                                sqlBulkCopy.DestinationTableName = "dbo.tblPensionDetailsTemp";

                                //[OPTIONAL]: Map the Excel columns with that of the database table


                                sqlBulkCopy.ColumnMappings.Add("StaffID", "StaffID");
                                sqlBulkCopy.ColumnMappings.Add("BursaryID", "BursaryID");
                                sqlBulkCopy.ColumnMappings.Add("CompanyID", "CompanyID");

                                sqlBulkCopy.ColumnMappings.Add("PFA", "PFA");
                                sqlBulkCopy.ColumnMappings.Add("Pin Number", "PinNumber");
                               



                                con.Open();
                                sqlBulkCopy.WriteToServer(dtExcelData);
                                con.Close();
                            }

                        }
                    



                    ShowMessage("Uploaded Successfully!");
                    LoadEmployeePensionGridview();
                  

                    DivGrdAcad.Visible = false;
                    DivGrdBank.Visible = false;
                    DivGrdPension.Visible = true;
                    DivGrdNextofKin.Visible = false;
                    DivGrdEmpdata.Visible = false;
                }




                else if (ddltemplate.SelectedItem.Text == "Next of Kin")
                {
                    Db.Database.ExecuteSqlCommand("Delete from tblNextofKinTemp where CompanyID = " + comid + "");
                    Db.SaveChanges();

                    string strFileName;
                    string strFilePath;
                    string strFolder;
                    string fileExt;
                    string excelPath;

                    strFolder = Server.MapPath("./Files/");
                    strFileName = FileUpload1.PostedFile.FileName;
                    strFileName = Path.GetFileName(strFileName);

                    if (FileUpload1.Value != "")
                    {
                        if (!Directory.Exists(strFolder))
                        {
                            Directory.CreateDirectory(strFolder);
                        }

                        strFilePath = strFolder + strFileName;


                    }
                    else
                    {


                        ShowMessage("Choose CSV File to Upload!!!");
                        return;

                    }



                    fileExt = Path.GetExtension(FileUpload1.PostedFile.FileName);

                    if (fileExt == ".csv")

                    {
                        excelPath = Server.MapPath("~/Files/") + strFileName;

                        FileUpload1.PostedFile.SaveAs(excelPath);

                    }

                    else

                    {
                        ShowMessage("Please upload valid .csv extension file!!!");
                        return;

                    }



                    DataTable dtExcelData = new DataTable();

                        //[OPTIONAL]: It is recommended as otherwise the data will be considered as String by default.
                        dtExcelData.Columns.AddRange(new DataColumn[7]
                        { new DataColumn("StaffID", typeof(string)),
                           new DataColumn("BursaryID", typeof(int)),
                      new DataColumn("CompanyID", typeof(int)),

                             new DataColumn("NextofKin", typeof(string)),

                          new DataColumn("Address", typeof(string)),
                              new DataColumn("Phone", typeof(float)),
                                  new DataColumn("Relationship", typeof(string)),


                        });


                    string csvData = File.ReadAllText(excelPath);

                    string NewcsvData = csvData.Remove(0, csvData.IndexOf(Environment.NewLine) + Environment.NewLine.Length);

                    //  string[] read = csvData.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    // iterate over each row and Split it to New line.  



                    //foreach (string Row in csvData.Split('\r'))
                    //{


                    foreach (string items in NewcsvData.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))

                    {

                        // Check for is null or empty row record  

                        if (!string.IsNullOrEmpty(items))

                        {

                            // added rows  

                            dtExcelData.Rows.Add();

                            int i = 0;

                            foreach (string FileRec in items.Split(','))

                            {

                                dtExcelData.Rows[dtExcelData.Rows.Count - 1][i] = FileRec;
                                i++;

                            }

                        }

                    }




                    string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                        using (SqlConnection con = new SqlConnection(consString))
                        {
                            using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                            {
                                //Set the database table name
                                sqlBulkCopy.DestinationTableName = "dbo.tblNextofKinTemp";

                                //[OPTIONAL]: Map the Excel columns with that of the database table


                                sqlBulkCopy.ColumnMappings.Add("StaffID", "StaffID");
                                sqlBulkCopy.ColumnMappings.Add("BursaryID", "BursaryID");
                                sqlBulkCopy.ColumnMappings.Add("CompanyID", "CompanyID");

                                sqlBulkCopy.ColumnMappings.Add("NextofKin", "NextofKinName");
                                sqlBulkCopy.ColumnMappings.Add("Address", "Address");


                                sqlBulkCopy.ColumnMappings.Add("Phone", "PhoneNumber");
                                sqlBulkCopy.ColumnMappings.Add("Relationship", "Relationship");


                                con.Open();
                                sqlBulkCopy.WriteToServer(dtExcelData);
                                con.Close();
                            }

                        }
                    



                    ShowMessage("Uploaded Successfully!");
                    LoadEmployeeNextofKinGridview();
             

                    DivGrdAcad.Visible = false;
                    DivGrdBank.Visible = false;
                    DivGrdPension.Visible = false;
                    DivGrdNextofKin.Visible = true;
                    DivGrdEmpdata.Visible = false;
                }


                else
                {
                    ddltemplate.Focus();
                    ShowMessage("Select the Items to be Uploaded in the dropdown");
                    return;

                }




                btnupload.Enabled = false;

                btnupload.Style.Add("background-color", "red");
                btnupload.ForeColor = System.Drawing.Color.White;


            }




            catch (Exception ex)
            {
                ShowMessage(ex.Message + " :" + " Failed Upload, Check  files for correction and Re-Upload");
            }



        }

        protected void btnsave_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("EmployeeDataUpload.aspx");
            }

            try

            {

                if (ddltemplate.SelectedItem.Text == "Employee Data")
                { 

                    string insert;

                insert = "INSERT INTO tblEmployees(   "+

"StaffID,CompanyID,BursaryID,Title,EmpFname,EmpMname,EmpLname,EmpFullName,DateOfBirth,Gender,MaritalStatus,Age,ContactAddress,  " +
"PhoneNumber,EmailAddress,StateofOrigin,LocalGovt,StaffType,StaffTypeClass,StaffStatus,Faculty,Dept,Unit,AppointmentDate,  " +
"LastPromotionDate,Designation,SalaryGroup,GradeLevel,Step,JobStatus,Duration,TerminationDate,TerminationMonth,TerminationYear,  " +
"PendingMonth,PendingYear)  " +

"select StaffID, CompanyID, BursaryID, Title, EmpFname, EmpMname, EmpLname, EmpFullName, DateOfBirth, Gender, MaritalStatus, Age, ContactAddress,  "+
"PhoneNumber, EmailAddress, StateofOrigin, LocalGovt, StaffType, StaffTypeClass, StaffStatus, Faculty, Dept, Unit, AppointmentDate, "+
"LastPromotionDate, Designation, SalaryGroup, GradeLevel, Step, JobStatus, Duration, TerminationDate, TerminationMonth, TerminationYear, "+
"PendingMonth, PendingYear from tblEmployeeTemp where CompanyID =  " + comid + " "+

       " EXCEPT " +

"select StaffID, CompanyID, BursaryID, Title, EmpFname, EmpMname, EmpLname, EmpFullName, DateOfBirth, Gender, MaritalStatus, Age, ContactAddress,  " +
"PhoneNumber, EmailAddress, StateofOrigin, LocalGovt, StaffType, StaffTypeClass, StaffStatus, Faculty, Dept, Unit, AppointmentDate, " +
"LastPromotionDate, Designation, SalaryGroup, GradeLevel, Step, JobStatus, Duration, TerminationDate, TerminationMonth, TerminationYear, " +
"PendingMonth, PendingYear from tblEmployees where CompanyID =  " + comid + "";


                   


                string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                SqlConnection con = new SqlConnection(consString);
                SqlCommand cmd = new SqlCommand(insert, con);
                con.Open();
                cmd.CommandTimeout = 0;
                cmd.ExecuteNonQuery();
                con.Close();




                ShowMessage("Save Successfully!");
                    LoadUploadTemplate();

                }


              else  if (ddltemplate.SelectedItem.Text == "Academics Background")
                {

                    string insert;
                    insert = "INSERT INTO  tblAcademicBackgrounds(StaffID, BursaryID, CompanyID, InstitutionName, Qualification, AdmittedDate, GraduatedDate) " +
                            "SELECT StaffID, BursaryID, CompanyID, InstitutionName, Qualification, AdmittedDate, GraduatedDate " +
                      "  FROM tblAcademicBackgroundTemp WHERE CompanyID =   " + comid + "" +

                          " EXCEPT " +

                     "SELECT StaffID, BursaryID, CompanyID, InstitutionName, Qualification, AdmittedDate, GraduatedDate " +
                      "  FROM tblAcademicBackgrounds WHERE CompanyID =   " + comid + "";


                    string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                    SqlConnection con = new SqlConnection(consString);
                    SqlCommand cmd = new SqlCommand(insert, con);
                    con.Open();
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    con.Close();




                    ShowMessage("Save Successfully!");
                    LoadUploadTemplate();

                }

                else if (ddltemplate.SelectedItem.Text == "Bank Detail")
                {

                    string insert;
                    insert = "INSERT INTO  tblBankDetails ( StaffID,BursaryID,CompanyID,BankName,AccountName,AccountNo,SortCode)" +
                    "SELECT StaffID, BursaryID, CompanyID, BankName, AccountName, AccountNo, SortCode FROM tblBankDetailsTemp " +
                  "  WHERE CompanyID =    " + comid + "" +


                    " EXCEPT " +

                      "SELECT StaffID, BursaryID, CompanyID, BankName, AccountName, AccountNo, SortCode FROM tblBankDetails " +
                  "WHERE CompanyID =    " + comid + "";



                    string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                    SqlConnection con = new SqlConnection(consString);
                    SqlCommand cmd = new SqlCommand(insert, con);
                    con.Open();
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    con.Close();




                    ShowMessage("Save Successfully!");
                    LoadUploadTemplate();

                }



                else if (ddltemplate.SelectedItem.Text == "Pension Detail")
                {

                    string insert;
                    insert = "INSERT INTO tblPensionDetails (StaffID, BursaryID, CompanyID,PFA,PinNumber) "+
                    "SELECT StaffID, BursaryID, CompanyID, PFA, PinNumber FROM tblPensionDetailsTemp "+
                    "WHERE CompanyID =     " + comid + ""+

                    " EXCEPT " +

                    "SELECT StaffID, BursaryID, CompanyID, PFA, PinNumber FROM tblPensionDetails " +
                    "WHERE CompanyID =     " + comid + "";



                    string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                    SqlConnection con = new SqlConnection(consString);
                    SqlCommand cmd = new SqlCommand(insert, con);
                    con.Open();
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    con.Close();




                    ShowMessage("Save Successfully!");
                    LoadUploadTemplate();

                }

                else if (ddltemplate.SelectedItem.Text == "Next of Kin")
                {

                    string insert;
                    insert = "INSERT INTO tblNextofKins(StaffID, BursaryID, CompanyID, NextofKinName, Address, PhoneNumber, Relationship)"+
                                "SELECT StaffID, BursaryID, CompanyID, NextofKinName, Address, PhoneNumber, Relationship FROM tblNextofKinTemp "+
                            "WHERE CompanyID =    " + comid + ""+


                    " EXCEPT " +

                      "SELECT StaffID, BursaryID, CompanyID, NextofKinName, Address, PhoneNumber, Relationship FROM tblNextofKins " +
                            "WHERE CompanyID =    " + comid + "";


                    string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                    SqlConnection con = new SqlConnection(consString);
                    SqlCommand cmd = new SqlCommand(insert, con);
                    con.Open();
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    con.Close();




                    ShowMessage("Save Successfully!");
                    LoadUploadTemplate();

                }

                else
                {
                    ddltemplate.Focus();
                    ShowMessage("Select the Items Template to be Saved in the dropdown");
                    return;

                }





                btnupload.Enabled = true;
                btnupload.Style.Add("background-color", "#337ab7");
                btnupload.ForeColor = System.Drawing.Color.White;





            }

            catch (Exception ex)
            {

                ShowMessage(ex.Message + " :" + " Record not Saved");
            }






        }

        protected void GrdEmpdata_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GrdEmpdata_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GrdEmpdata_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void GrdEmpdata_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {

            GrdEmpdata.PageIndex = e.NewPageIndex;
            LoadEmployeeGridview();

        }

        protected void GrdAcad_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GrdAcad_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GrdAcad_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void GrdAcad_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrdAcad.PageIndex = e.NewPageIndex;
            LoadEmployeeAcademicGridview();

        }

        protected void GrdBank_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GrdBank_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GrdBank_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void GrdBank_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrdBank.PageIndex = e.NewPageIndex;
            LoadEmployeeBankGridview();
        }

        protected void GrdPension_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GrdPension_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GrdPension_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void GrdPension_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrdPension.PageIndex = e.NewPageIndex;
            LoadEmployeePensionGridview();

        }

        protected void GrdNextofKin_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GrdNextofKin_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GrdNextofKin_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void GrdNextofKin_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GrdNextofKin.PageIndex = e.NewPageIndex;
            LoadEmployeeNextofKinGridview();
        }
    }
}