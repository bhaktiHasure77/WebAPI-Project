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
    public class UserController : ApiController
    {
        string str = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;
        [HttpGet]
        public List<User> GetUsers()
        {
            List<User> users = new List<User>();
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = @"Select u.UserID,u.UserName,u.UserEmail,u.UserPassword,u.TypeID ,ut.TypeName from UserDetails u INNER JOIN UserType ut ON u.TypeID= ut.TypeID";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    User ud = new User();

                    ud.UserID = Convert.ToInt32(rdr["UserID"]);
                    ud.Name = rdr["UserName"].ToString();
                    ud.Email = rdr["UserEmail"].ToString();
                    ud.Password = rdr["UserPassword"].ToString();
                    ud.TypeID = Convert.ToInt32(rdr["TypeID"]);
                    ud.TypeName = rdr["TypeName"].ToString();
                    users.Add(ud);
                }
            }
            return users;
        }
        [HttpPost]
        public string InsertUser(User ud)
        {
            string res = " ";
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = @"Insert Into UserDetails(UserName, UserEmail, UserPassword, TypeId) values(@name,@email,@pwd,@tid)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", ud.Name);
                cmd.Parameters.AddWithValue("@email", ud.Email);
                cmd.Parameters.AddWithValue("@pwd", ud.Password);
                cmd.Parameters.AddWithValue("@tid", ud.TypeID);
                con.Open();
                int row = cmd.ExecuteNonQuery();
                if (row > 0)
                {
                    res = "User Added!!";
                }
                else
                {
                    res = "Error Inserting User!!";
                }

            }

            return res;
        }
        [HttpPut]
        public string UpdateUser(User ud)
        {
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = @"Update UserDetails Set UserName=@name,
                                UserEmail=@email,UserPassword=@pwd Where UserID=@uid";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@uid", ud.UserID);
                cmd.Parameters.AddWithValue("@name", ud.Name);
                cmd.Parameters.AddWithValue("@email", ud.Email);
                cmd.Parameters.AddWithValue("@pwd", ud.Password);
                con.Open();
                cmd.ExecuteNonQuery();


            }
            return "User Updated Successfully!!";
        }
        [HttpDelete]
        public string DeleteUser(int id)
        {
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = "Delete From UserDetails Where UserID=@uid";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@uid", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return "User Deleted Succesfully!!";
        }
    }
}
