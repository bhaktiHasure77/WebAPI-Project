using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebAPIProject.Models;

namespace WebAPIProject.Controllers
{
    public class TypeController : ApiController
    {
        string str = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;
        [HttpGet]
        public List<UserType> GetUserType()
        {
            List<UserType> cat = new List<UserType>();
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = @"Select * from UserType";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    UserType u = new UserType();

                    u.TypeID = Convert.ToInt32(rdr["TypeID"]);
                    u.TypeName = rdr["TypeName"].ToString();
                    cat.Add(u);
                }
            }
            return cat;
        }
    }
}
