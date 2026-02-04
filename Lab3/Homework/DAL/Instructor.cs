using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    [Table("tblInstructors")]
    public class Instructor
    {
        [Key]
        public int InstructorID { get; set; }

        [Required, StringLength(100)]
        public string InstructorName { get; set; }

        public int DepartmentID { get; set; }
    }
}
