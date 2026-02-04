using BAL.Exceptions;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class StudentService
    {
        private readonly StudentRepository _repo = new StudentRepository();

        public List<Student> GetAll() => _repo.GetAll();

        public void Add(Student s)
        {
            Validate(s);
            _repo.Add(s);
        }

        public void Update(Student s)
        {
            if (s.StudentID <= 0) throw new BusinessException("Invalid StudentID.");
            Validate(s);
            _repo.Update(s);
        }

        public void Delete(int id)
        {
            if (id <= 0) throw new BusinessException("Invalid StudentID.");
            _repo.Delete(id);
        }

        private void Validate(Student s)
        {
            if (string.IsNullOrWhiteSpace(s.StudentName))
                throw new BusinessException("StudentName is required.");

            if (string.IsNullOrWhiteSpace(s.City))
                throw new BusinessException("City is required.");

            if (s.GPA < 0 || s.GPA > 4)
                throw new BusinessException("GPA must be between 0 and 4.");
        }
    }
}

namespace BAL.Exceptions
{
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }
}
