using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class InstructorRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public List<Instructor> GetAll()
            => _context.Instructors.OrderBy(i => i.InstructorID).ToList();

        public Instructor GetById(int id)
            => _context.Instructors.FirstOrDefault(i => i.InstructorID == id);

        public void Add(Instructor i)
        {
            _context.Instructors.Add(i);
            _context.SaveChanges();
        }

        public void Update(Instructor i)
        {
            var existing = GetById(i.InstructorID);
            if (existing == null) return;

            existing.InstructorName = i.InstructorName;
            existing.DepartmentID = i.DepartmentID;

            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var i = GetById(id);
            if (i == null) return;

            _context.Instructors.Remove(i);
            _context.SaveChanges();
        }
    }
}
