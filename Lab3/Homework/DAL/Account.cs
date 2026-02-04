using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    [Table("tblAccount")]
    public class Account
    {
        [Key]
        [Column("UserName")]
        public string Username { get; set; }
        [Column("PassWord")]
        public string Password { get; set; }
    }
}
