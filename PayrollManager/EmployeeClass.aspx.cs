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
    public partial class EmployeeClass : System.Web.UI.Page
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

                Response.Redirect("EmployeeClass.aspx");
            }





            int EmplClassID = 0;
            if (!string.IsNullOrEmpty(employeeclassid.Value))
            {
                EmplClassID = int.Parse(employeeclassid.Value);
            }

            int Instid = 0;
            if (!string.IsNullOrEmpty(companyid.Value))
            {
                Instid = int.Parse(companyid.Value);
            }



            var EmpClassQuery = Db.tblEmployeeClass.Where(x => x.EmpClassID == EmplClassID && x.CompanyID== Instid).FirstOrDefault();
            try
            {
                if (EmpClassQuery == null)
                {
                    comid = int.Parse(Session["Companyid"].ToString());
                    var NewEmpClass = new tblEmployeeClass();
                    NewEmpClass.EmpClass = txtempclass.Value;
                    NewEmpClass.CompanyID = comid;
                    Db.tblEmployeeClass.Add(NewEmpClass);
                     Db.SaveChanges();
                    ShowMessage("Successful");
                    txtempclass.Value = "";
                    employeeclassid.Value = "0";
                    companyid.Value = "0";

                }
                else
                {
                    EmpClassQuery.EmpClass = txtempclass.Value;
                    EmpClassQuery.CompanyID = Instid;
                    Db.Entry(EmpClassQuery).State = EntityState.Modified;
                    Db.SaveChanges();
                    ShowMessage("Successful");
                    txtempclass.Value = "";
                    employeeclassid.Value = "0";
                    companyid.Value = "0";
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