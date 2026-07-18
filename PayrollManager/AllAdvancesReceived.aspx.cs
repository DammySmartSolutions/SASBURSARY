using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PayrollManager.Models;
using System.Data.Entity;
using Stimulsoft.Report;
using Stimulsoft.Report.Web;
using System.Configuration;



namespace PayrollManager
{
    public partial class AllAdvancesReceived : System.Web.UI.Page
    {
        int comid;
        PayrollEntities Db = new PayrollEntities();
      //  private string Connectionstring;
      //  private string ReportName;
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
              

                var category = (from t in Db.tblCashAdvanceClearAudit.Where(d => d.CompanyID == comid)
                                select new
                                {
                                    t.TransactionDate,
                                    t.RefNumber,
                                    t.StaffName,
                                    t.Purpose,
                                    t.AmtCollected,
                                    t.AmtReturned,


                                }).ToList();


                GridView1.DataSource = category;
                GridView1.DataBind();


            }
            catch (Exception e)
            {
                throw;
            }




        }

        protected void btnsearch_Click(object sender, EventArgs e)
        {

            DateTime startdate = DateTime.Now.Date;
            DateTime enddate = DateTime.Now.Date;
            string newstartdate ="";
            string newenddate = "";


            if (string.IsNullOrEmpty(txtdatefrom.Value))
            {
                goto B;
            }

            else
            {
                 startdate = DateTime.Parse(txtdatefrom.Value);
                newstartdate = startdate.ToString("yyyy-MM-dd");
                startdate = DateTime.Parse(newstartdate);
            }

            if (string.IsNullOrEmpty(txtdateto.Value))
            {
                goto B;
            }

            else
            {
                 enddate = DateTime.Parse(txtdateto.Value).Date;
                newenddate = enddate.ToString("yyyy-MM-dd");
                enddate = DateTime.Parse(newenddate);
            }

          

            //     string newstartdate = (startdate.ToString("yyyy-MM-dd"));
            //    string newenddate = (enddate.ToString("yyyy-MM-dd"));

            B:

            string name = txtstaffname.Value;

            try
            {

                if ((!string.IsNullOrEmpty(txtdatefrom.Value))  && (!string.IsNullOrEmpty(txtdateto.Value)) && (!string.IsNullOrEmpty(txtstaffname.Value)))
                {

                    var category = (from t in Db.tblCashAdvanceClearAudit.Where(d => d.CompanyID == comid && d.TransactionDate>= startdate && d.TransactionDate<= enddate && d.StaffName== name)
                                    select new
                                    {
                                        t.TransactionDate,
                                        t.RefNumber,
                                        t.StaffName,
                                        t.Purpose,
                                        t.AmtCollected,
                                        t.AmtReturned,


                                    }).ToList();


                    GridView1.DataSource = category;
                    GridView1.DataBind();
                }
                    
                else if ((!string.IsNullOrEmpty(txtdatefrom.Value)) && (!string.IsNullOrEmpty(txtdateto.Value)) && (string.IsNullOrEmpty(txtstaffname.Value)))
                {
                    var category = (from t in Db.tblCashAdvanceClearAudit.Where(d => d.CompanyID == comid && d.TransactionDate >= startdate && d.TransactionDate <= enddate)
                                    select new
                                    {
                                        t.TransactionDate,
                                        t.RefNumber,
                                        t.StaffName,
                                        t.Purpose,
                                        t.AmtCollected,
                                        t.AmtReturned,


                                    }).ToList();


                    GridView1.DataSource = category;
                    GridView1.DataBind();


                }

                else if ((string.IsNullOrEmpty(txtdatefrom.Value)) && (string.IsNullOrEmpty(txtdateto.Value)) && (!string.IsNullOrEmpty(txtstaffname.Value)))
                {


                    var category = (from t in Db.tblCashAdvanceClearAudit.Where(d => d.CompanyID == comid && d.StaffName == name)
                                    select new
                                    {
                                        t.TransactionDate,
                                        t.RefNumber,
                                        t.StaffName,
                                        t.Purpose,
                                        t.AmtCollected,
                                        t.AmtReturned,


                                    }).ToList();


                    GridView1.DataSource = category;
                    GridView1.DataBind();


                }

                else { }

            }
            catch (Exception ex)
            {
                throw;
            }




        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            DateTime date = DateTime.Parse(GridView1.SelectedRow.Cells[0].Text);
            string refno = (GridView1.SelectedRow.Cells[1].Text);
            string name = (GridView1.SelectedRow.Cells[2].Text);
            string narration = (GridView1.SelectedRow.Cells[3].Text);
            decimal amtcollect = Decimal.Parse(GridView1.SelectedRow.Cells[4].Text);
            decimal amtreturned = Decimal.Parse(GridView1.SelectedRow.Cells[5].Text);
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
    }
}