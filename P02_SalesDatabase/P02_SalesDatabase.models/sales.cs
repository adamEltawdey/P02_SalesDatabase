using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_SalesDatabase.P02_SalesDatabase.models
{
    public class sales
    {
        [Key]
        public int Sale_Id { get; set; }
        public DateTime Date { get; set; } 
        public int Product_Id { get; set; }
        public int Customer_Id { get; set; }
        public int Store_Id { get; set; }

    }
}
