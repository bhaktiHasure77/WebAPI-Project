using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPIProject.Models
{
    public class Bill
    {
        public int BillID { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
       
    }
}