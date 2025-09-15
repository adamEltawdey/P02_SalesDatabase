using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_SalesDatabase.P02_SalesDatabase.models
{
    public class store
    {
        [Key]
        public int Store_Id { get; set; }

        [Required]
        [MaxLength(80)]
        [Unicode(true)]
        public string Name { get; set; }
        public int sales { get; set; }
    }
}
