using BAL.Exceptions;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class DepartmentService
    {
        private readonly DepartmentRepository _repo = new DepartmentRepository();

        public List<Department> GetAll() => _repo.GetAll();

        public void Add(Department d)
        {
            Validate(d);
            _repo.Add(d);
        }

        public void Update(Department d)
        {
            if (d.DepartmentID <= 0) throw new BusinessException("Invalid DepartmentID.");
            Validate(d);
            _repo.Update(d);
        }

        public void Delete(int id)
        {
            if (id <= 0) throw new BusinessException("Invalid DepartmentID.");
            _repo.Delete(id);
        }

        private void Validate(Department d)
        {
            if (string.IsNullOrWhiteSpace(d.DepartmentName))
                throw new BusinessException("DepartmentName is required.");
        }
    }
}
