using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    [Table("tblStudents")]
    public class Student
    {
        [Key]
        public int StudentID { get; set; }

        [Required, StringLength(100)]
        public string StudentName { get; set; }

        [Column(TypeName = "date")]
        public DateTime DateOfBirth { get; set; }

        [Required, StringLength(50)]
        public string City { get; set; }

        public int Age { get; set; }
        public int YearOfEnroll { get; set; }

        [StringLength(50)]
        public string Major { get; set; }

        public decimal GPA { get; set; }
    }
}
