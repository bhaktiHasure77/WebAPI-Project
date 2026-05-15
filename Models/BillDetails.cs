using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPIProject.Models
{
    public class BillDetails
    {
        public int BillDetailsID { get; set; }
        public int BillID { get; set; }
        public int ProdID { get; set; }
        public int BillQNTY { get; set; }
        public int BillAmt { get; set; }
        public string UserName { get; set; }
    }
}