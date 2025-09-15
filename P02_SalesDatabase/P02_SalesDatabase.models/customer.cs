using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_SalesDatabase.P02_SalesDatabase.models
{
    public class customer
    {
        [Key]
        public int customer_Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Unicode(true)]
        public string Name { get; set; }

        [Required]
        [MaxLength(80)]
        [Unicode(false)]
        public string email { get; set; }
        public string Credit_Card_Number { get; set; }

        public int sales { get; set; }
    }
}
