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
    public partial class UploadStudentPayment : System.Web.UI.Page
    {
        int comid;
        PayrollEntities Db = new PayrollEntities();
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
                    LoadPaymentTemplate();
                    LoadAccountingPoint();
                    LoadAccountingUnit();
                  //  ddlaccountingpoint.Enabled = false;
                   // ddlaccountingunit.Enabled = false;

                    Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());



                }


            }
        }

        private void LoadAccountingUnit()
        {
            var acct = (from s in Db.tblAccountingUnit.Where(s=>s.CompanyID == comid)
                        select new { s.AccountingUnit, s.AccountingUnitID }).ToList();


            ddlaccountingunit.DataTextField = "AccountingUnit";
            ddlaccountingunit.DataValueField = "AccountingUnitID";
            ddlaccountingunit.DataSource = acct;
            ddlaccountingunit.DataBind();
            ddlaccountingunit.Items.Insert(0, "Select Accounting Unit");

        }

        private void LoadAccountingPoint()
        {
            var acct = (from s in Db.tblAccountingPoint.Where(s => s.CompanyID == comid)
                        select new { s.AccountingPoint, s.AccountingPointID }).ToList();


            ddlaccountingpoint.DataTextField = "AccountingPoint";
            ddlaccountingpoint.DataValueField = "AccountingPointID";
            ddlaccountingpoint.DataSource = acct;
            ddlaccountingpoint.DataBind();
            ddlaccountingpoint.Items.Insert(0, "Select Accounting Point");
        }

        private void LoadPaymentTemplate()
        {
            var acct = (from s in Db.tblUploadTemplate.Where(s => s.CompanyID == comid)
                        select new { s.UploadTemplateID, s.Template }).ToList();


            ddltemplate.DataTextField = "Template";
            ddltemplate.DataValueField = "UploadTemplateID";
            ddltemplate.DataSource = acct;
            ddltemplate.DataBind();
            ddltemplate.Items.Insert(0, "Select Upload Template");

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            ViewState["CheckRefresh"] = Session["CheckRefresh"];
        }




        private void LoadGridview1()
        {
            try
            {


                string constr = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * from tblStudentUploadTemp where CompanyID = " + comid + ""))
                    {
                        using (SqlDataAdapter sda = new SqlDataAdapter())
                        {
                            cmd.Connection = con;
                            sda.SelectCommand = cmd;
                            using (DataTable dt = new DataTable())
                            {
                                sda.Fill(dt);
                                GridView1.DataSource = dt;
                                GridView1.DataBind();
                            }
                        }

                    }
                }

                //        var category = (from t in Db.tblStudentUploadTemp
                //                select new
                //                {
                //                                t.ID, 
                //                                t.TransID, 
                //                                t.TransDate,  
                //                                t.Institution,
                //                                t.CustomerName,   
                //                                t.TerminalID,  
                //                                t.MaskedCardPan,  
                //                                t.Amount,  
                //                                t.TranxStatus, 
                //                                t.PaymentMode, 
                //                                t.Channel,
                //                                t.PaymentItem, 
                //                                t.PaymentNameDesc, 
                //                                t.ApprovalCodeRecno,   
                //                                t.BankName,   
                //                                t.OtherInfo,  
                //                                t.Narration,  
                //                                t.MatricNumber,   
                //                                t.StudentLevel,   
                //                                t.Dept,   
                //                                t.Session,
                //                         }).ToList();


                //GridView1.DataSource = category;
                //GridView1.DataBind();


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




        protected void btnsave_Click(object sender, EventArgs e)
        {
            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {

                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {

                Response.Redirect("UploadStudentPayment.aspx");
            }

            try

            {
                string insert;

                insert = "INSERT INTO tblStudentUploadPaymentReal(ID, TransID, TransDate, Institution, CustomerName, TerminalID, MaskedCardPan, " +
           "  Amount, TranxStatus, PaymentMode, Channel, PaymentItem, PaymentNameDesc, ApprovalCodeRecno, BankName, OtherInfo, " +
            " Narration, MatricNumber, StudentLevel, Dept, Session, CompanyID, AccountingPoint, AccountingUnit) " +

          "  select ID, TransID, TransDate, Institution, CustomerName, TerminalID, MaskedCardPan, " +
          "   Amount, TranxStatus, PaymentMode, Channel, PaymentItem, PaymentNameDesc, ApprovalCodeRecno, BankName, OtherInfo, " +
          "   Narration, MatricNumber, StudentLevel, Dept, Session, CompanyID, AccountingPoint = '" + ddlaccountingpoint.SelectedItem.Text + "', " +
            " AccountingUnit = '" + ddlaccountingunit.SelectedItem.Text + "'  from tblStudentUploadTemp where CompanyID = " + comid + "";

          //      " EXCEPT " +


          //"  select ID, TransID, TransDate, Institution, CustomerName, TerminalID, MaskedCardPan, " +
          //"   Amount, TranxStatus, PaymentMode, Channel, PaymentItem, PaymentNameDesc, ApprovalCodeRecno, BankName, OtherInfo, " +
          //"   Narration, MatricNumber, StudentLevel, Dept, Session, CompanyID, AccountingPoint = '" + ddlaccountingpoint.SelectedItem.Text + "', " +
          //  " AccountingUnit = '" + ddlaccountingunit.SelectedItem.Text + "' from tblStudentUploadPaymentReal  where CompanyID = " + comid + "";



           //Db.Database.ExecuteSqlCommand(insert);
           //Db.SaveChanges();

           //ShowMessage("Save Successfully!");
           //btnupload.Enabled = true;


           string consString = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
                SqlConnection con = new SqlConnection(consString);
                SqlCommand cmd = new SqlCommand(insert, con);
                con.Open();
                cmd.CommandTimeout = 0;
               // con.ConnectionTimeout = 0;
                cmd.ExecuteNonQuery();
                con.Close();




                ShowMessage("Save Successfully!");
                btnupload.Enabled = true;
                btnupload.Style.Add("background-color", "#337ab7");
                btnupload.ForeColor = System.Drawing.Color.White;

                LoadPaymentTemplate();
                LoadAccountingPoint();
                LoadAccountingUnit();




            }         

            catch(Exception ex)
            {

                ShowMessage(ex.Message + " :" + " Record not Saved");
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

                Response.Redirect("UploadStudentPayment.aspx");
            }






            try
            {

                Db.Database.ExecuteSqlCommand("Delete from tblStudentUploadTemp where CompanyID = " + comid + "");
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
                    dtExcelData.Columns.AddRange(new DataColumn[22] { new DataColumn("S/N", typeof(int)),
                new DataColumn("TransId", typeof(string)),
                new DataColumn("TransactionDate", typeof(string)),
                 new DataColumn("Institution", typeof(string)),
                new DataColumn("CustomerName", typeof(string)),
                new DataColumn("TerminalId", typeof(string)),
                  new DataColumn("MaskedCardPan", typeof(string)),
                   new DataColumn("Amount", typeof(decimal)),
                     new DataColumn("Tranx Status", typeof(string)),
                     new DataColumn("Payment Mode", typeof(string)),
                      new DataColumn("Channel", typeof(string)),
                       new DataColumn("Payment Item/Customer Reference", typeof(string)),
                        new DataColumn("Payment Name / Description", typeof(string)),
                          new DataColumn("Approval Code/Receipt No", typeof(string)),
                            new DataColumn("BankName", typeof(string)),
                              new DataColumn("Other Information", typeof(string)),
                                 new DataColumn("Narration", typeof(string)),
                             new DataColumn("MATRIC NUMBER", typeof(string)),
                              new DataColumn("LEVEL", typeof(string)),
                                    new DataColumn("DEPARTMENT", typeof(string)),
                                         new DataColumn("SESSION", typeof(string)),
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
                            sqlBulkCopy.DestinationTableName = "dbo.tblStudentUploadTemp";

                            //[OPTIONAL]: Map the Excel columns with that of the database table
                            sqlBulkCopy.ColumnMappings.Add("S/N", "ID");
                            sqlBulkCopy.ColumnMappings.Add("TransId", "TransID");
                            sqlBulkCopy.ColumnMappings.Add("TransactionDate", "TransDate");
                            sqlBulkCopy.ColumnMappings.Add("Institution", "Institution");
                            sqlBulkCopy.ColumnMappings.Add("CustomerName", "CustomerName");
                            sqlBulkCopy.ColumnMappings.Add("TerminalId", "TerminalID");
                            sqlBulkCopy.ColumnMappings.Add("MaskedCardPan", "MaskedCardPan");

                            sqlBulkCopy.ColumnMappings.Add("Amount", "Amount");
                            sqlBulkCopy.ColumnMappings.Add("Tranx Status", "TranxStatus");
                            sqlBulkCopy.ColumnMappings.Add("Payment Mode", "PaymentMode");
                            sqlBulkCopy.ColumnMappings.Add("Channel", "Channel");
                            sqlBulkCopy.ColumnMappings.Add("Payment Item/Customer Reference", "PaymentItem");
                            sqlBulkCopy.ColumnMappings.Add("Payment Name / Description", "PaymentNameDesc");
                            sqlBulkCopy.ColumnMappings.Add("Approval Code/Receipt No", "ApprovalCodeRecno");

                            sqlBulkCopy.ColumnMappings.Add("BankName", "BankName");
                            sqlBulkCopy.ColumnMappings.Add("Other Information", "OtherInfo");
                            sqlBulkCopy.ColumnMappings.Add("Narration", "Narration");
                            sqlBulkCopy.ColumnMappings.Add("MATRIC NUMBER", "MatricNumber");
                            sqlBulkCopy.ColumnMappings.Add("LEVEL", "StudentLevel");
                            sqlBulkCopy.ColumnMappings.Add("DEPARTMENT", "Dept");
                            sqlBulkCopy.ColumnMappings.Add("SESSION", "Session");
                        sqlBulkCopy.ColumnMappings.Add("CompanyID", "CompanyID");

                        con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                        }

                    }
                



                ShowMessage("Uploaded Successfully!");
                LoadGridview1();
                btnupload.Enabled = false;
              //  ddlaccountingpoint.Enabled = true;
              //  ddlaccountingunit.Enabled = true;

               

                btnupload.Style.Add("background-color", "red");
                btnupload.ForeColor = System.Drawing.Color.White;


            }




            catch (Exception ex)
            {
                ShowMessage(ex.Message + " :" + " Failed Upload, Check  files for correction and Re-Upload");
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