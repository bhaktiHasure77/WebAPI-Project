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
    public class BillController : ApiController
    {
        string str = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;
        [HttpGet]
        public List<Bill> GetBill()
        {
            List<Bill> bill = new List<Bill>();
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = @"Select b.BillID,b.UserID,u.UserName from Bill b INNER JOIN UserDetails u ON b.UserID= u.UserID";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    Bill b = new Bill();

                    b.BillID = Convert.ToInt32(rdr["BillID"]);
                    b.UserID = Convert.ToInt32(rdr["UserID"]);
                    b.UserName = rdr["UserName"].ToString();


                    bill.Add(b);
                }
            }
            return bill;
        }
        [HttpPost]
        public int InsertBill(Bill b)
        {
            int billId=0;
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = @"Insert Into Bill(UserID) values(@uid)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@uid", b.UserID);
                con.Open();
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    string query2 = "Select MAX(BillID) From Bill";
                    cmd = new SqlCommand(query2, con);
                    
                    billId=Convert.ToInt32(cmd.ExecuteScalar().ToString());
                    
                }

            }
            return billId;
        }

    

        [HttpDelete]
        public string DeleteBill(int id)
        {
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = "Delete From Bill Where BillID=@bid";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@bid", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return "Bill Deleted Succesfully!!";
        }
    }
}
