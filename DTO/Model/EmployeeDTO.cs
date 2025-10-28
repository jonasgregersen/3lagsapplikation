using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DTO.Model;
using EmployeeDataAccess.Model;

public class EmployeeDTO
{
    [Editable(false)]
    [ReadOnly(true)]
    public int Id { get; set; }
    public string Name { get; set; }
    
    public int YearsEmployed { get; set; }


    public static class EmployeeMapper
    {
        public static EmployeeDTO ToDTO(EmployeeDataAccess.Model.Employee e)
        {
            if (e == null) return null;

            return new EmployeeDTO
            {
                Id = e.Id,
                Name = e.Name,
                YearsEmployed = e.YearsEmployed
            };
        }
        public static Employee ToEmployee(EmployeeDataAccess.Model.Employee e)
        {
            if (e == null) return null;

            return new Employee
            {
                Id = e.Id,
                Name = e.Name,
                YearsEmployed = e.YearsEmployed
            };
        }
    }
}