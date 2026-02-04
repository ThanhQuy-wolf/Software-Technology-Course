using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CourseRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public List<Course> GetAll()
            => _context.Courses.OrderBy(c => c.CourseID).ToList();

        public Course GetById(int id)
            => _context.Courses.FirstOrDefault(c => c.CourseID == id);

        public void Add(Course c)
        {
            _context.Courses.Add(c);
            _context.SaveChanges();
        }

        public void Update(Course c)
        {
            var existing = GetById(c.CourseID);
            if (existing == null) return;

            existing.CourseName = c.CourseName;
            existing.Credits = c.Credits;
            existing.DepartmentID = c.DepartmentID;
            existing.InstructorID = c.InstructorID;

            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var c = GetById(id);
            if (c == null) return;

            _context.Courses.Remove(c);
            _context.SaveChanges();
        }
    }
}
