using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPIProject.Models
{
    public class Cart
    {
        public int CartID { get; set; }
        public int BillID { get; set; }
        public int UserID { get; set; }
        public int ProdID { get; set; }
        public int Qty { get; set; }
        public int Price { get; set; }
        //public string Name { get; set; }
    }
}