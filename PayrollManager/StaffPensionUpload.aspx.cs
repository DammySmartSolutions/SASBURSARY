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
    public partial class StaffPensionUpload : System.Web.UI.Page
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
                    LoadGridview1();

                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());



                }


            }


        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }



        private void LoadGridview1()
        {
            try
            {





                var category = (from t in Db.tblPensionAmountTemp.Where(d => d.CompanyID == comid)
                                select new
                                {


                                    t.AnnualPensionAmt,
                                    t.EmpPensionValue,
                                    t.EmpPercent,
                                    t.GradeLevel,
                                    t.IndividualPenAmt,
                                    t.SalaryGroup,
                                    t.StaffCode,
                                    t.StaffID,
                                    t.StaffType,
                                    t.Step,
                                    t.TotalPenAmt,
                                   

                                }).ToList();


                GridView1.DataSource = category;
                GridView1.DataBind();


            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message);
            }
        }

        protected void btnupload_Click(object sender, EventArgs e)
        {
            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("StaffPensionUpload.aspx");
            }






            try
            {

                Db.Database.ExecuteSqlCommand("Delete from tblPensionAmountTemp where CompanyID = " + comid + "");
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
                dtExcelData.Columns.AddRange(new DataColumn[12]
                {
                       new DataColumn("StaffCode", typeof(int)),
                        new DataColumn("StaffID", typeof(string)),
                       new DataColumn("SalaryGroup", typeof(string)),
                       
                     new DataColumn("StaffType", typeof(string)),
                        
                        new DataColumn("GradeLevel", typeof(int)),
                         new DataColumn("Step", typeof(int)),
                           new DataColumn("EmployerPercent", typeof(decimal)),
                              new DataColumn("StaffPensionAmount", typeof(string)),
                        new DataColumn("EmployerPensionAmount", typeof(string)),
                        new DataColumn("MonthlyPensionAmount", typeof(string)),
                          new DataColumn("AnnualPensionAmount", typeof(string)),
                           new DataColumn("CompanyID", typeof(int)),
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
                        sqlBulkCopy.DestinationTableName = "dbo.tblPensionAmountTemp";

                        //[OPTIONAL]: Map the Excel columns with that of the database table


                        sqlBulkCopy.ColumnMappings.Add("StaffCode", "StaffCode");
                        sqlBulkCopy.ColumnMappings.Add("StaffID", "StaffID");
                      

                        sqlBulkCopy.ColumnMappings.Add("SalaryGroup", "SalaryGroup");
                        sqlBulkCopy.ColumnMappings.Add("StaffType", "StaffType");

                        sqlBulkCopy.ColumnMappings.Add("GradeLevel", "GradeLevel");
                        sqlBulkCopy.ColumnMappings.Add("Step", "Step");

                        sqlBulkCopy.ColumnMappings.Add("EmployerPercent", "EmpPercent");
                        sqlBulkCopy.ColumnMappings.Add("StaffPensionAmount", "IndividualPenAmt");
                        sqlBulkCopy.ColumnMappings.Add("EmployerPensionAmount", "EmpPensionValue");
                        sqlBulkCopy.ColumnMappings.Add("MonthlyPensionAmount", "TotalPenAmt");
                        sqlBulkCopy.ColumnMappings.Add("AnnualPensionAmount", "AnnualPensionAmt");
                        sqlBulkCopy.ColumnMappings.Add("CompanyID", "CompanyID");

                        con.Open();
                        sqlBulkCopy.WriteToServer(dtExcelData);
                        con.Close();
                    }

                }




                ShowMessage("Uploaded Successfully!");
                LoadGridview1();
                btnupload.Enabled = false;

                btnupload.Style.Add("background-color", "red");
                btnupload.ForeColor = System.Drawing.Color.White;


            }




            catch (Exception ex)
            {
                ShowMessage(ex.Message + " :" + " Failed Upload, Check files for correction and Re-Upload");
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

                Response.Redirect("StaffPensionUpload.aspx");
            }


            try

            {
                string insert;

                insert = "INSERT INTO tblPensionAmount(CompanyID, StaffID,SalaryGroup,StaffType,GradeLevel,Step,EmpPercent,IndividualPenAmt, "+
                            "  TotalPenAmt,AnnualPensionAmt,StaffCode,EmpPensionValue) "+
                        "Select CompanyID, StaffID, SalaryGroup, StaffType, GradeLevel, Step, EmpPercent, IndividualPenAmt, "+
                        "       TotalPenAmt, AnnualPensionAmt, StaffCode, EmpPensionValue "+
                        "  FROM tblPensionAmountTemp "+
                         " where CompanyID = " + comid + " "+

                         " EXCEPT "+

                         " Select CompanyID, StaffID,SalaryGroup,StaffType,GradeLevel,Step,EmpPercent,IndividualPenAmt, "+
                         "     TotalPenAmt,AnnualPensionAmt,StaffCode,EmpPensionValue "+
                        "  FROM tblPensionAmount "+
                         " where CompanyID =  " + comid + "";



                string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                SqlConnection con = new SqlConnection(consString);
                SqlCommand cmd = new SqlCommand(insert, con);
                con.Open();
                cmd.CommandTimeout = 0;
                cmd.ExecuteNonQuery();
                con.Close();




                ShowMessage("Save Successfully!");
                btnupload.Enabled = true;
                btnupload.Style.Add("background-color", "#337ab7");
                btnupload.ForeColor = System.Drawing.Color.White;




            }

            catch (Exception ex)
            {

                ShowMessage(ex.Message + " :" + " Record not Saved");
            }




        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            LoadGridview1();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        private void ShowMessage(string Message)
        {

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

        }
    }
}