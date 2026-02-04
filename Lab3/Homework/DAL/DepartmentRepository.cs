using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DepartmentRepository
    {
        private readonly AppDbContext _context = new AppDbContext();

        public List<Department> GetAll()
            => _context.Departments.OrderBy(d => d.DepartmentID).ToList();

        public Department GetById(int id)
            => _context.Departments.FirstOrDefault(d => d.DepartmentID == id);

        public void Add(Department d)
        {
            _context.Departments.Add(d);
            _context.SaveChanges();
        }

        public void Update(Department d)
        {
            var existing = GetById(d.DepartmentID);
            if (existing == null) return;

            existing.DepartmentName = d.DepartmentName;
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var d = GetById(id);
            if (d == null) return;

            _context.Departments.Remove(d);
            _context.SaveChanges();
        }
    }
}
