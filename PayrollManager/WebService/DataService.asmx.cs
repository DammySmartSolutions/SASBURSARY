using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Configuration;
using System.Data;
using PayrollManager.Models;
using Newtonsoft.Json;
using System.Web.Script.Services;
using System.Data.Entity;




namespace PayrollManager.WebService
{
    /// <summary>
    /// Summary description for DataService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
  [System.Web.Script.Services.ScriptService]
    public class DataService : System.Web.Services.WebService
    {
        Models.PayrollEntities Db = new Models.PayrollEntities();
        

        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        [WebMethod]

        public string LoadFaculty()
        {
            try
            {
                if (Db.Database.Connection.State == System.Data.ConnectionState.Closed)
                {


                    Db.Database.Connection.Open();
                }

                var query = (from c in Db.tblFaculty

                             select new tblFaculty
                             {
                                 FacultyID = c.FacultyID,
                                 FacultyName = c.FacultyName
                             });

                var json = JsonConvert.SerializeObject(query.ToList());

                return json;
            }
            catch (Exception e)
            {
                return e.Message;
            }

        }


        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        [WebMethod]
     

        public string SaveFaculty(string Vfaculty, int Vid)
        {


            if (Vid == 0)
            {
                // to Insert a table
                tblFaculty Newfaculty = new tblFaculty();
                Newfaculty.FacultyID = Vid;
                Newfaculty.FacultyName = Vfaculty;
                Db.tblFaculty.Add(Newfaculty);
                Db.SaveChanges();
            }
            else
            {
                // to Update a table


                tblFaculty Updatefaculty = Db.tblFaculty.FirstOrDefault(x => x.FacultyID == Vid);

                Updatefaculty.FacultyName = Vfaculty;
                Db.Entry(Updatefaculty).State = EntityState.Modified;
                Db.SaveChanges();

            }
            return "Success";

        }


        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        [WebMethod]
       
        public string DeleteFaculty(int vid)
        {

            // to Delete a record from  a table

            tblFaculty deletefaculty = Db.tblFaculty.FirstOrDefault(x => x.FacultyID == vid);

            Db.Entry(deletefaculty).State = EntityState.Deleted;
            Db.SaveChanges();
            return "Deleted";
        }

    }
}
