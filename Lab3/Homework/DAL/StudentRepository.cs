using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class StudentRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public List<Student> GetAll()
            => _context.Students.OrderBy(s => s.StudentID).ToList();

        public Student GetById(int id)
            => _context.Students.FirstOrDefault(s => s.StudentID == id);

        public void Add(Student s)
        {
            _context.Students.Add(s);
            _context.SaveChanges();
        }

        public void Update(Student s)
        {
            var existing = GetById(s.StudentID);
            if (existing == null) return;

            existing.StudentName = s.StudentName;
            existing.DateOfBirth = s.DateOfBirth;
            existing.City = s.City;
            existing.Age = s.Age;
            existing.YearOfEnroll = s.YearOfEnroll;
            existing.Major = s.Major;
            existing.GPA = s.GPA;

            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var s = GetById(id);
            if (s == null) return;

            _context.Students.Remove(s);
            _context.SaveChanges();
        }
    }
}
