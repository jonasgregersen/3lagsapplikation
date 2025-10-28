using EmployeeDataAccess.Context;
using DTO;
using DTO.Model;
using EmployeeDataAccess.Model;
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

        public List<Employee> GetAllEmployees()
        {
            var employees = _repository.GetAllEmployees();
            if (!employees.Any())
            {
                throw new Exception("Ingen medarbejdere fundet");
            }

            return employees.Select(e => EmployeeDTO.EmployeeMapper.ToEmployee(e)).ToList();
        }

        public void CreateEmployee(string name, int yearsEmployed)
        {
            _repository.CreateEmployee(name, yearsEmployed);
        }

        public void EditEmployee(int id, string name, int yearsEmployed)
        {
            _repository.EditEmployee(id, name, yearsEmployed);
        }
    }
}