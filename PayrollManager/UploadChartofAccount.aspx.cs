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
    public partial class UploadChartofAccount : System.Web.UI.Page
    {

        int comid;
        PayrollEntities Db = new PayrollEntities();
        OleDbConnection Econ;
        SqlConnection con;

        string constr, Query, sqlconn;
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
              


              

                var category = (from t in Db.tblChartofAccountTemp.Where(d => d.COMPANYID == comid)
                                select new
                                {
                                    t.ID,
                                    t.ACCOUNTCATEGORY,
                                    t.ACCOUNTHEADINGNO,
                                    t.ACCOUNTHEADINGNAME,
                                    t.ACCOUNTNO,
                                    t.ACCOUNTNAME,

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

                Response.Redirect("UploadChartofAccount.aspx");
            }






            try
            {

                Db.Database.ExecuteSqlCommand("Delete from tblChartofAccountTemp where COMPANYID = " + comid + "");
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
                    dtExcelData.Columns.AddRange(new DataColumn[7] { new DataColumn("ID", typeof(int)),
                new DataColumn("ACCOUNTCATEGORY", typeof(string)),
                new DataColumn("ACCOUNTHEADINGNO", typeof(float)),
                 new DataColumn("ACCOUNTHEADINGNAME", typeof(string)),
                      new DataColumn("ACCOUNTNO", typeof(float)),
                        new DataColumn("ACCOUNTNAME", typeof(string)),
                         new DataColumn("COMPANYID", typeof(int)),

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
                            sqlBulkCopy.DestinationTableName = "dbo.tblChartofAccountTemp";

                            //[OPTIONAL]: Map the Excel columns with that of the database table
                            sqlBulkCopy.ColumnMappings.Add("ID", "ID");
                            sqlBulkCopy.ColumnMappings.Add("ACCOUNTCATEGORY", "ACCOUNTCATEGORY");
                            sqlBulkCopy.ColumnMappings.Add("ACCOUNTHEADINGNO", "ACCOUNTHEADINGNO");
                            sqlBulkCopy.ColumnMappings.Add("ACCOUNTHEADINGNAME", "ACCOUNTHEADINGNAME");
                            sqlBulkCopy.ColumnMappings.Add("ACCOUNTNO", "ACCOUNTNO");
                            sqlBulkCopy.ColumnMappings.Add("ACCOUNTNAME", "ACCOUNTNAME");
                            sqlBulkCopy.ColumnMappings.Add("COMPANYID", "COMPANYID");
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
                ShowMessage(ex.Message +" :"+ " Failed Upload, Check files for correction and Re-Upload");
            }




        }




private void ShowMessage(string Message)
{

    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertmessage", "alert('" + Message + "')", true);

}
protected void btnsave_Click(object sender, EventArgs e)
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("UploadChartofAccount.aspx");
            }

            try
            {

                string sql = "INSERT INTO tblChartofAccountRealTable(ID, ACCOUNTCATEGORY, ACCOUNTHEADINGNO, ACCOUNTHEADINGNAME, " +
                "       ACCOUNTNO, ACCOUNTNAME, COMPANYID) " +
               " select ID, ACCOUNTCATEGORY, ACCOUNTHEADINGNO, ACCOUNTHEADINGNAME, ACCOUNTNO, ACCOUNTNAME, " +
               "    COMPANYID from tblChartofAccountTemp  where COMPANYID =  " + comid + " "+

           " EXCEPT " +

                " select ID, ACCOUNTCATEGORY, ACCOUNTHEADINGNO, ACCOUNTHEADINGNAME, ACCOUNTNO, ACCOUNTNAME, " +
               "    COMPANYID from tblChartofAccountRealTable  where COMPANYID =  " + comid + " ";




                string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                SqlConnection con = new SqlConnection(consString);
                SqlCommand cmd = new SqlCommand(sql, con);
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

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            LoadGridview1();
        }
    }
}