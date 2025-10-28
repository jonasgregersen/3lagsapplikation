using EmployeeDataAccess.Context;
using DTO;
using DTO.Model;
using EmployeeDataAccess.Repositories;

namespace BusinessLogic
{
    public class EmployeeBLL
    {
        private EmployeeRepository _repository = new EmployeeRepository();

        public EmployeeDTO GetEmployee(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Ugyldigt medarbejder ID");

            var employee = _repository.GetEmployeeById(id);

            if (employee == null)
                throw new Exception("Medarbejder ikke fundet");

            return EmployeeDTO.EmployeeMapper.ToDTO(employee);
        }
    }
}