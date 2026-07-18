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
    public partial class StaffDesignation : System.Web.UI.Page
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

                    LoadStaffTypes();
                    //  LoadStaffTypesClass(null);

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


        protected void ddlstafftype_SelectedIndexChanged(object sender, EventArgs e)
        {
            string stafftype = ddlstafftype.SelectedItem.Text;

            LoadStaffTypesClass(stafftype);
        }

        private void LoadStaffTypesClass(string stafftypes)
        {
            var category = (from t in Db.tblStaffTypeClass.Where(x => x.CompanyID == comid && x.StaffType == stafftypes)
                            select new { t.StaffTypeClass, t.StaffTypeClassID }).ToList();



            ddlstafftypeclass.DataTextField = "StaffTypeClass";
            ddlstafftypeclass.DataValueField = "StaffTypeClassID";
            ddlstafftypeclass.DataSource = category;
            ddlstafftypeclass.DataBind();
           //// ddlstafftypeclass.Items.Insert(0, "Select Staff Type Class");
        }


        private void Save()
        {

            if (Session["CheckRefresh"].ToString() == ViewState["CheckRefresh"].ToString())
            {
                Session["CheckRefresh"] = Server.UrlDecode(System.DateTime.Now.ToString());

            }

            else
            {
               
                Response.Redirect("StaffDesignation.aspx");
            }





            int staffdegid = 0;
            if (!string.IsNullOrEmpty(staffdesgid.Value))
            {
                staffdegid = int.Parse(staffdesgid.Value);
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



            var staffdesn = Db.tblStaffDesignation.Where(x => x.StaffDesnID == staffdegid && x.CompanyID == Instid).FirstOrDefault();

            try
            {
                if (staffdesn == null)
                {
                    var Newstaffdesgn = new tblStaffDesignation();
                    Newstaffdesgn.StaffTypes = ddlstafftype.SelectedItem.Text;
                    Newstaffdesgn.StaffTypesClass = ddlstafftypeclass.SelectedItem.Text;
                    Newstaffdesgn.StaffDeg = txtstaffdesg.Value;
                    Newstaffdesgn.CompanyID = comid;
                    Newstaffdesgn.StaffTypesID = facid;
                    Db.tblStaffDesignation.Add(Newstaffdesgn);
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtstaffdesg.Value = "";
                    staffdesgid.Value = "0";
                    companyid.Value = "0";
                    LoadStaffTypes();
                    LoadStaffTypesClass(null);




                }
                else
                {
                    staffdesn.StaffTypes = ddlstafftype.SelectedItem.Text;
                    staffdesn.StaffTypesClass = stafftypeclassvalue.Value;
                    staffdesn.StaffDeg = txtstaffdesg.Value;
                    staffdesn.CompanyID = Instid;
                    staffdesn.StaffTypesID = facid;
                    Db.Entry(staffdesn).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtstaffdesg.Value = "";
                    staffdesgid.Value = "0";
                    companyid.Value = "0";
                    LoadStaffTypes();
                    LoadStaffTypesClass(null);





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