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
    public class HomePageController : ApiController
    {
        string str = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;
        [HttpGet]
        public List<Product> GetNewArrival()
        {
            List<Product> newArrival = new List<Product>();

            using (SqlConnection con = new SqlConnection(str))
            {
                string query = "SELECT * FROM Product WHERE ProdID IN (SELECT MIN(ProdID) FROM Product GROUP BY categoryId ) Order By categoryId";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    Product p = new Product()
                    {
                        ProdID = Convert.ToInt32(rdr["ProdID"]),
                        ProdName = rdr["ProdName"].ToString(),
                        Price = Convert.ToInt32(rdr["ProdPrice"]),
                        Image = rdr["ProdImg"].ToString(),
                        Description = rdr["ProdDsc"].ToString(),
                        QNTY = Convert.ToInt32(rdr["ProdQty"]),
                        CategoryID = Convert.ToInt32(rdr["categoryId"])
                    };
                    newArrival.Add(p);
                }
               
            }
            return newArrival;
        }
        
    }

}
