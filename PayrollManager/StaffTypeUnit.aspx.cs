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
    public partial class StaffTypeUnit : System.Web.UI.Page
    {

        Models.PayrollEntities Db = new Models.PayrollEntities();
        int comid;
        protected void Page_Load(object sender, EventArgs e)
        {
            comid = int.Parse(Session["Companyid"].ToString());

            if (!IsPostBack)
            {
               
                LoadStaffType();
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

                Response.Redirect("StaffTypeUnit.aspx");
            }




            int stafftypeclassesid = 0;
            if (!string.IsNullOrEmpty(stafftypeclassid.Value))
            {
                stafftypeclassesid = int.Parse(stafftypeclassid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }

            string sttype = ddlstafftype.SelectedItem.Text;

            var getfacid = (from g in Db.tblStaffTypes.Where(x => x.StaffTypeName == sttype && x.CompanyID ==  comid)
                            select new StaffTypelist
                            {
                                StaffTypeID = g.StaffTypeID,

                            }).ToArray();


            int facid = getfacid[0].StaffTypeID;




            var stafftypeclassquery = Db.tblStaffTypeClass.Where(x => x.StaffTypeClassID == stafftypeclassesid && x.CompanyID == Instid).FirstOrDefault();

            try
            {
                if (stafftypeclassquery == null)
                {
                  
                    var NewStaffClass = new tblStaffTypeClass();
                    NewStaffClass.StaffTypeClass = txtstaffclass.Value;
                    NewStaffClass.StaffType = ddlstafftype.SelectedItem.Text;
                    NewStaffClass.CompanyID = comid;
                    NewStaffClass.StaffTypeID = facid;
                    Db.tblStaffTypeClass.Add(NewStaffClass);
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    LoadStaffType();
                    txtstaffclass.Value = "";
                    companyid.Value = "0";
                    stafftypeclassid.Value = "0";


                }
                else
                {
                    stafftypeclassquery.StaffTypeClass = txtstaffclass.Value;
                    stafftypeclassquery.StaffType = ddlstafftype.SelectedItem.Text;
                    stafftypeclassquery.CompanyID = Instid;
                    stafftypeclassquery.StaffTypeID = facid;
                    Db.Entry(stafftypeclassquery).State = System.Data.Entity.EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");

                    LoadStaffType();
                    txtstaffclass.Value = "";
                    companyid.Value = "0";
                    stafftypeclassid.Value = "0";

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

        private void LoadStaffType()
        {

            var category = (from t in Db.tblStaffTypes.Where(t=>t.CompanyID == comid)
                            select new { t.StaffTypeName, t.StaffTypeID }).ToList();



            ddlstafftype.DataTextField = "StaffTypeName";
            ddlstafftype.DataValueField = "StaffTypeID";
            ddlstafftype.DataSource = category;
            ddlstafftype.DataBind();
            ddlstafftype.Items.Insert(0, "Select Staff Type");





        }
    }
}