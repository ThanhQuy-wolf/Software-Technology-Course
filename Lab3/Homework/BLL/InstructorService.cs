using BAL.Exceptions;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class InstructorService
    {
        private readonly InstructorRepository _repo = new InstructorRepository();

        public List<Instructor> GetAll() => _repo.GetAll();

        public void Add(Instructor i)
        {
            Validate(i);
            _repo.Add(i);
        }

        public void Update(Instructor i)
        {
            if (i.InstructorID <= 0) throw new BusinessException("Invalid InstructorID.");
            Validate(i);
            _repo.Update(i);
        }

        public void Delete(int id)
        {
            if (id <= 0) throw new BusinessException("Invalid InstructorID.");
            _repo.Delete(id);
        }

        private void Validate(Instructor i)
        {
            if (string.IsNullOrWhiteSpace(i.InstructorName))
                throw new BusinessException("InstructorName is required.");

            if (i.DepartmentID <= 0)
                throw new BusinessException("DepartmentID is required.");
        }
    }
}
