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
    public partial class StaffType : System.Web.UI.Page
    {
        Models.PayrollEntities Db = new Models.PayrollEntities();
        int comid;
        protected void Page_Load(object sender, EventArgs e)
        {
            comid = int.Parse(Session["Companyid"].ToString());
            if (!IsPostBack)
            {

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

                Response.Redirect("StaffType.aspx");
            }




            int StaffTypeId = 0;
            if (!string.IsNullOrEmpty(stafftypeid.Value))
            {
                StaffTypeId = int.Parse(stafftypeid.Value);
            }


            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }

            var stafftype = Db.tblStaffTypes.Where(x => x.StaffTypeID == StaffTypeId && x.CompanyID== Instid).FirstOrDefault();
            try
            {
                if (stafftype == null)
                {
                    int comid = int.Parse(Session["Companyid"].ToString());
                    var Newstafftype = new tblStaffTypes();
                    Newstafftype.StaffTypeName = txtstafftype.Value;
                    Newstafftype.CompanyID = comid;
                    Db.tblStaffTypes.Add(Newstafftype);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtstafftype.Value = "";
                    stafftypeid.Value = "0";
                    companyid.Value = "";
                }
                else
                {
                    stafftype.StaffTypeName = txtstafftype.Value;
                    stafftype.CompanyID = Instid;
                    Db.Entry(stafftype).State = EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtstafftype.Value = "";
                    stafftypeid.Value = "0";
                    companyid.Value = "";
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