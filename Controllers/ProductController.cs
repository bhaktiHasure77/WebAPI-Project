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
    public class ProductController : ApiController
    {


        string str = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;
        [HttpGet]
        public List<Product> GetProduct()
        {
            List<Product> prod = new List<Product>();
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = @"Select p.*,p.ProdQty,c.categoryId from Product p INNER JOIN Category c ON p.categoryId= c.categoryId";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    Product p = new Product();

                    p.ProdID = Convert.ToInt32(rdr["ProdID"]);
                    p.ProdName = rdr["ProdName"].ToString();
                    p.Price = Convert.ToInt32(rdr["ProdPrice"]);
                    p.Image = rdr["ProdImg"].ToString();
                    p.Description = rdr["ProdDsc"].ToString();
                    p.QNTY = Convert.ToInt32(rdr["ProdQty"]);
                    p.CategoryID = Convert.ToInt32(rdr["categoryId"]);

                    prod.Add(p);
                }
            }
            return prod;
        }
        [HttpPost]
        public string InsertProduct(Product p)
        {
            string res = " ";
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = @"Insert Into Product(ProdName, ProdPrice, ProdImg,ProdDsc,ProdQty,categoryId) values(@name,@price,@img,@dsc,@qty,@cid)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", p.ProdName);
                cmd.Parameters.AddWithValue("@price", p.Price);
                cmd.Parameters.AddWithValue("@img", p.Image);
                cmd.Parameters.AddWithValue("@dsc", p.Description);
                cmd.Parameters.AddWithValue("@qty", p.QNTY);
                cmd.Parameters.AddWithValue("@cid", p.CategoryID);


                con.Open();
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    res = "Product Added!!";
                }
                else
                {
                    res = "Error Inserting Product!!";
                }

            }

            return res;
        }
        [HttpPut]
        public string UpdateProduct(Product p)
        {
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = @"Update Product Set Prodname=@name,
                                ProdPrice=@price,ProdImg=@img, ProdDsc=@dsc,ProdQty=@qty,categoryId=@cid Where ProdID=@pid";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@pid", p.ProdID);
                cmd.Parameters.AddWithValue("@name", p.ProdName);
                cmd.Parameters.AddWithValue("@price", p.Price);
                cmd.Parameters.AddWithValue("@img", p.Image);
                cmd.Parameters.AddWithValue("@dsc", p.Description);
                cmd.Parameters.AddWithValue("@qty", p.QNTY);
                cmd.Parameters.AddWithValue("@cid", p.CategoryID);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return "User Updated Successfully!!";
        }
        [HttpDelete]
        public string DeleteProduct(int id)
        {
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = "Delete From Product Where ProdID=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return "Product Deleted Succesfully!!";
        }
    }
}

