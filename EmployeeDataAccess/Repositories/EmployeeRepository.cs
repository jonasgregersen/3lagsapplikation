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

    public List<Employee> GetAllEmployees()
    {
        return _context.Employees.ToList();
    }

    public void CreateEmployee(string name, int yearsEmployed)
    {
        var employee = new Employee(name, yearsEmployed);
        _context.Employees.Add(employee);
        _context.SaveChanges();
    }

    public void EditEmployee(int id, string name, int yearsEmployed)
    {
        var employee = GetEmployeeById(id);
        employee.Name = name;
        employee.YearsEmployed = yearsEmployed;
        _context.Employees.Update(employee);
        _context.SaveChanges();
    }
}