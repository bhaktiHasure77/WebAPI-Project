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
    public class BillDetailsController : ApiController
    {
        string str = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

        [HttpGet]
        public List<BillDetails> GetBill(int id)
        {
            List<BillDetails> billD = new List<BillDetails>();
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = @"Select * from BillDetails Where BillID=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    BillDetails bd = new BillDetails();

                    bd.BillDetailsID = Convert.ToInt32(rdr["BillDetailsID"]);
                    bd.ProdID = Convert.ToInt32(rdr["ProdID"]);
                    bd.BillID = Convert.ToInt32(rdr["BillID"]);
                    bd.BillQNTY = Convert.ToInt32(rdr["BillQTY"]);
                    bd.BillAmt = Convert.ToInt32(rdr["BillAmt"]);

                    billD.Add(bd);
                }
            }
            return billD;
        }
        [HttpPost]
        public string InsertBillDetails(List<Cart> items)
        {
            string res = " ";
            using (SqlConnection con = new SqlConnection(str))
            {
                con.Open();
                foreach(var v in items)
                {
                    string query = @"INSERT INTO BillDetails 
                            ( BillID,ProdID, BillQty, BillAmt) 
                            VALUES (@bid, @pid, @qty, @amt)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    
                    cmd.Parameters.AddWithValue("@bid", v.BillID);
                    cmd.Parameters.AddWithValue("@pid", v.ProdID);
                    cmd.Parameters.AddWithValue("@qty", v.Qty);
                    cmd.Parameters.AddWithValue("@amt", v.Price);

                    cmd.ExecuteNonQuery();

                }
                res = "Bill Generated";
                
            }

            return res;
        }

        
        [HttpDelete]
        public string DeleteBill(int id)
        {
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = "Delete From UserDetails Where BillID=@bid";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@bid", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return "Bill Deleted Succesfully!!";
        }

    }
}
