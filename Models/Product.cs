using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPIProject.Models
{
    public class Product
    {
        public int ProdID { get; set; }
        public string ProdName { get; set; }
        public int Price { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public int QNTY { get; set; }
        public int CategoryID { get; set; }
    }
}