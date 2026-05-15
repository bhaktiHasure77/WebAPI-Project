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
    public class CategoryController : ApiController
    {
        string str = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;
        [HttpGet]
        public List<Category> GetCategory()
        {
            List<Category> cat = new List<Category>();
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = @"Select * from Category";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    Category c = new Category();

                    c.CID = Convert.ToInt32(rdr["categoryId"]);
                    c.CName = rdr["categoryName"].ToString();
                    cat.Add(c);
                }
            }
            return cat;
        }
       
    }
}
