using PayrollManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Entity;

namespace PayrollManager
{
    public partial class SalaryGroup : System.Web.UI.Page
    {
        Models.PayrollEntities Db = new Models.PayrollEntities();
        int comid;
        protected void Page_Load(object sender, EventArgs e)
        {
            comid = int.Parse(Session["Companyid"].ToString());
            if (!IsPostBack)
            {

                LoadStaffTypes();
                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());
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
           
                Response.Redirect("SalaryGroup.aspx");
            }





            int salarygrpid = 0;
            if (!string.IsNullOrEmpty(salarygroupid.Value))
            {
                salarygrpid = int.Parse(salarygroupid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }

            string sttype = ddlstafftype.SelectedItem.Text;

            var getfacid = (from g in Db.tblStaffTypes.Where(x => x.StaffTypeName == sttype && x.CompanyID == comid)
                            select new StaffTypelist
                            {
                                StaffTypeID = g.StaffTypeID,

                            }).ToArray();


            int facid = getfacid[0].StaffTypeID;




            var salarygp = Db.tblSalaryGroup.Where(x => x.SalaryGroupID == salarygrpid && x.CompanyID == Instid).FirstOrDefault();

            try
            {
                if (salarygp == null)
                {
                    var Newstaffdesgn = new tblSalaryGroup();
                    Newstaffdesgn.StaffType = ddlstafftype.SelectedItem.Text;
                    Newstaffdesgn.SalaryGroup = txtsalarygroup.Value;
                    Newstaffdesgn.CompanyID = comid;
                    Newstaffdesgn.StaffTypeID  = facid;

                    Db.tblSalaryGroup.Add(Newstaffdesgn);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtsalarygroup.Value = "";
                    salarygroupid.Value = "0";
                    companyid.Value = "0";
                    LoadStaffTypes();




                }
                else
                {
                    salarygp.StaffType = ddlstafftype.SelectedItem.Text;
                    salarygp.SalaryGroup = txtsalarygroup.Value;
                    salarygp.CompanyID = Instid;
                    salarygp.StaffTypeID = facid;

                    Db.Entry(salarygp).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtsalarygroup.Value = "";
                    salarygroupid.Value = "0";
                    companyid.Value = "0";
                    LoadStaffTypes();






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

        private void LoadStaffTypes()
        {

            var category = (from t in Db.tblStaffTypes.Where(x => x.CompanyID == comid)
                            select new { t.StaffTypeName, t.StaffTypeID }).ToList();

            

            ddlstafftype.DataTextField = "StaffTypeName";
            ddlstafftype.DataValueField = "StaffTypeID";
            ddlstafftype.DataSource = category;
            ddlstafftype.DataBind();
            ddlstafftype.Items.Insert(0, "Select Staff Type");



        }
    }
}