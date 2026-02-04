using BAL.Exceptions;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class CourseService
    {
        private readonly CourseRepository _repo = new CourseRepository();

        public List<Course> GetAll() => _repo.GetAll();

        public void Add(Course c)
        {
            Validate(c);
            _repo.Add(c);
        }

        public void Update(Course c)
        {
            if (c.CourseID <= 0) throw new BusinessException("Invalid CourseID.");
            Validate(c);
            _repo.Update(c);
        }

        public void Delete(int id)
        {
            if (id <= 0) throw new BusinessException("Invalid CourseID.");
            _repo.Delete(id);
        }

        private void Validate(Course c)
        {
            if (string.IsNullOrWhiteSpace(c.CourseName))
                throw new BusinessException("CourseName is required.");

            if (c.Credits <= 0)
                throw new BusinessException("Credits must be a positive integer.");

            if (c.DepartmentID <= 0)
                throw new BusinessException("DepartmentID is required.");

            if (c.InstructorID <= 0)
                throw new BusinessException("InstructorID is required.");
        }
    }
}
