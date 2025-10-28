using EmployeeDataAccess.Context;
using EmployeeDataAccess.Model;

namespace EmployeeDataAccess.Repositories;

public class EmployeeRepository
{
    private EmployeeContext _context = new EmployeeContext();

    public Employee GetEmployeeById(int id)
    {
        return _context.Employees.FirstOrDefault(e => e.Id == id);
    }
}